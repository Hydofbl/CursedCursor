using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Cuts one drawing of a window along a straight line. The other half is a copy of the window with the line turned around.
public sealed class HalfCut : BaseMeshEffect
{
    private static readonly List<UIVertex> Whole = new(), Left = new();
    private Vector2 _point, _normal;

    // point and normal in the space of the window. What lies on the side of the normal stays.
    internal static void Cut(RectTransform window, Vector2 point, Vector2 normal)
    {
        foreach (var graphic in window.GetComponentsInChildren<Graphic>())
        {
            if (graphic is TMP_SubMeshUI) continue;
            var part = graphic.transform;
            Vector2 at = part.InverseTransformPoint(window.TransformPoint(point));
            Vector2 way = ((Vector2)part.InverseTransformDirection(window.TransformDirection(normal))).normalized;
            if (graphic is TMP_Text text)
            {
                text.OnPreRenderText += info => Hide(info, at, way);
                text.ForceMeshUpdate(true);
                continue;
            }
            var cut = graphic.gameObject.AddComponent<HalfCut>();
            cut._point = at;
            cut._normal = way;
            graphic.SetVerticesDirty();
        }
    }

    // Letters stay whole: each one belongs to the half its middle lies in.
    private static void Hide(TMP_TextInfo info, Vector2 at, Vector2 way)
    {
        for (int i = 0; i < info.characterCount; i++)
        {
            var letter = info.characterInfo[i];
            if (!letter.isVisible || Vector2.Dot((Vector2)(letter.bottomLeft + letter.topRight) * .5f - at, way) >= 0f) continue;
            var corners = info.meshInfo[letter.materialReferenceIndex].vertices;
            for (int k = 0; k < 4 && letter.vertexIndex + k < corners.Length; k++) corners[letter.vertexIndex + k] = Vector3.zero;
        }
    }

    public override void ModifyMesh(VertexHelper mesh)
    {
        if (!IsActive() || _normal == Vector2.zero) return;
        Whole.Clear();
        Left.Clear();
        mesh.GetUIVertexStream(Whole);
        for (int i = 0; i + 2 < Whole.Count; i += 3) Triangle(Whole[i], Whole[i + 1], Whole[i + 2]);
        mesh.Clear();
        mesh.AddUIVertexTriangleStream(Left);
    }

    private readonly UIVertex[] _shape = new UIVertex[4];

    private void Triangle(UIVertex a, UIVertex b, UIVertex c)
    {
        int count = 0;
        void Edge(UIVertex from, UIVertex to)
        {
            float d = Side(from.position), e = Side(to.position);
            if (d >= 0f) _shape[count++] = from;
            if (d >= 0f == e >= 0f) return;
            float k = d / (d - e);
            var cut = from;
            cut.position = Vector3.Lerp(from.position, to.position, k);
            cut.uv0 = Vector4.Lerp(from.uv0, to.uv0, k);
            cut.color = Color32.Lerp(from.color, to.color, k);
            _shape[count++] = cut;
        }
        Edge(a, b);
        Edge(b, c);
        Edge(c, a);
        for (int i = 2; i < count; i++)
        {
            Left.Add(_shape[0]);
            Left.Add(_shape[i - 1]);
            Left.Add(_shape[i]);
        }
    }

    private float Side(Vector3 at) => Vector2.Dot((Vector2)at - _point, _normal);
}

// What a bouncing window leaves behind: many small prints of it in one mesh, without pictures and without copies.
// Only the sheet that is written on is built again. The oldest sheet is wiped when all are full.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class EndTrail : MaskableGraphic
{
    private const int PerSheet = 40;
    private static readonly Color32 Rim = new(16, 68, 179, 255), Light = new(61, 134, 245, 255), Paper = new(236, 233, 216, 255),
        Cross = new(226, 93, 52, 255), Line = new(150, 146, 128, 255), Leaf = new(96, 178, 74, 255);
    private readonly List<Vector4> _prints = new(PerSheet);

    internal static EndTrail[] Sheets(Transform parent, int count)
    {
        var sheets = new EndTrail[count];
        for (int i = 0; i < count; i++)
        {
            var node = new GameObject("Sheet", typeof(RectTransform)) { layer = parent.gameObject.layer };
            node.transform.SetParent(parent, false);
            sheets[i] = node.AddComponent<EndTrail>();
            sheets[i].raycastTarget = false;
        }
        return sheets;
    }

    internal bool Full => _prints.Count >= PerSheet;

    internal void Print(Vector2 at, Vector2 size)
    {
        _prints.Add(new Vector4(at.x, at.y, size.x, size.y));
        SetVerticesDirty();
    }

    internal void Wipe()
    {
        if (_prints.Count == 0) return;
        _prints.Clear();
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        foreach (var p in _prints)
        {
            float w = p.z * .5f, h = p.w * .5f, title = Mathf.Min(46f, h * .4f);
            Quad(mesh, p, -w, -h, w, h, Rim);
            Quad(mesh, p, -w + 4f, h - 13f, w - 4f, h - 4f, Light);
            Quad(mesh, p, -w + 5f, -h + 5f, w - 5f, h - title, Paper);
            Quad(mesh, p, w - 40f, h - 39f, w - 12f, h - 11f, Cross);
            float side = Mathf.Min(h * .8f, w * .5f);
            Quad(mesh, p, -w + 24f, -side * .5f - 12f, -w + 24f + side, side * .5f - 12f, Leaf);
            Quad(mesh, p, -w + 44f + side, 4f, w - 26f, 12f, Line);
            Quad(mesh, p, -w + 44f + side, -20f, w - 60f, -12f, Line);
        }
    }

    private static void Quad(VertexHelper mesh, Vector4 at, float left, float low, float right, float high, Color32 color)
    {
        if (right <= left || high <= low) return;
        int i = mesh.currentVertCount;
        mesh.AddVert(new Vector3(at.x + left, at.y + low), color, Vector4.zero);
        mesh.AddVert(new Vector3(at.x + left, at.y + high), color, Vector4.zero);
        mesh.AddVert(new Vector3(at.x + right, at.y + high), color, Vector4.zero);
        mesh.AddVert(new Vector3(at.x + right, at.y + low), color, Vector4.zero);
        mesh.AddTriangle(i, i + 1, i + 2);
        mesh.AddTriangle(i + 2, i + 3, i);
    }
}
