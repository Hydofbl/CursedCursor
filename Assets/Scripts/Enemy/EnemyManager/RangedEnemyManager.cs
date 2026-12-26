using UnityEngine;

// Holds a red cross over its head, then throws that same cross at the cursor
public class RangedEnemyManager : BaseEnemyManager
{
    [Header("Projectile")]
    [SerializeField] private Vector2 chargeOffset = new Vector2(0f, 0.9f);

    [SerializeField] private float strafeSpeed = 2.1f;
    [SerializeField] private float preferredDistance = 4.5f;
    private float _side = 1f;
    protected override float ChaseTime => base.ChaseTime * VirusTuning.I.RestNow;

    internal override EnemyKind Kin => EnemyKind.Thrower;
    private void LateUpdate() => Walk(VirusTuning.I.Second.ThrowerWalk);

    private void FixedUpdate()
    {
        if (IsPassive || !Room || CurrentState != EnemyState.Idle || !CursorManager.CombatActive) return;
        Vector2 gap = (Vector2)CursorManager.Instance.transform.position - Body.position;
        Vector2 toward = gap.normalized;
        Vector2 tangent = Vector2.Perpendicular(toward);
        Vector2 probe = Body.position + tangent * (_side * .3f);
        if ((probe - InBounds(probe)).sqrMagnitude > .01f) _side = -_side;
        Steer(toward * Mathf.Clamp(gap.magnitude - preferredDistance, -1f, 1f) + tangent * (_side * .7f), strafeSpeed);
    }

    private readonly SpriteRenderer[] _held = new SpriteRenderer[2];
    private int _count;
    private float _size;

    private Vector2 Place(int i) => (Vector2)transform.position + chargeOffset + Vector2.right * ((i - (_count - 1) * .5f) * .5f);

    protected override void StartPreAttack()
    {
        // The clipboard permission teaches every thrower a second shot.
        _count = RunProgress.Has(RunProgress.Permission.Clipboard) ? 2 : 1;
        var picture = VirusArt.Get("shot_x");
        _size = picture ? Bullets.Native(picture) * VirusTuning.I.Fight.ShotScale : 1f;
        for (int i = 0; i < _count; i++)
        {
            if (!_held[i])
            {
                // A child, so it is gone together with an enemy that dies before throwing.
                _held[i] = Grain.On(new GameObject("Held").AddComponent<SpriteRenderer>());
                _held[i].transform.SetParent(transform, false);
                _held[i].sortingLayerName = "Foreground";
                _held[i].sortingOrder = 8;
            }
            _held[i].sprite = picture ? picture : VirusArt.Get("bullet");
            _held[i].enabled = true;
            Show(i, 0f);
        }
    }

    private void Show(int i, float size)
    {
        var body = _held[i].transform;
        body.SetPositionAndRotation(Place(i), Quaternion.Euler(0f, 0f, Bullets.Turn));
        body.localScale = Vector3.one * (_size * size / transform.lossyScale.x);
    }

    protected override void UpdatePreAttack(float progress)
    {
        Visual.Warning = progress;
        var cursor = CursorManager.Instance;
        bool cut = progress >= VirusTuning.I.Fight.CrossFrom && cursor.StrokeStart != cursor.StrokeEnd && cursor.StrokeSpeed > 5f;
        for (int i = 0; i < _count; i++)
        {
            Show(i, progress + Mathf.Sin(progress * Mathf.PI) * .2f);
            if (!cut || Bullets.Distance(Place(i), cursor.StrokeStart, cursor.StrokeEnd) > VirusTuning.I.Fight.CrossReach) continue;
            Visual.Warning = 0f;
            GameFeel.Instance.PlayBlocked(Place(i), cursor.MoveDirection);
            StartCoroutine(Fall());
            EndAttack();
            return;
        }
    }

    // Cut before it was thrown: it comes down on its own thrower.
    private System.Collections.IEnumerator Fall()
    {
        var t = VirusTuning.I.Fight;
        int count = _count;
        for (float age = 0f; age < t.CrossFall; age += Time.deltaTime)
        {
            float k = age / t.CrossFall;
            // A small hop first, then its whole weight.
            for (int i = 0; i < count; i++)
            {
                _held[i].transform.localPosition = (Vector3)(chargeOffset / transform.lossyScale.x) * (1f + .9f * k - 1.7f * k * k);
                _held[i].transform.localRotation = Quaternion.Euler(0f, 0f, 200f * k * k);
            }
            yield return null;
        }
        Drop();
        Fx.Shards(transform.position, Fx.Paper, 6, Vector2.down, 4f);
        TakePower(Mathf.Max(1, Mathf.RoundToInt(Stats.MaxHealth * t.CrossShare)), Vector2.down);
    }

    private void Drop()
    {
        foreach (var held in _held) if (held) held.enabled = false;
    }

    protected override void StartAttack()
    {
        Visual.Warning = 0f;
        Drop();
        var by = new Shooter(ShotShape.Cross, transform, "by.bullet", true);
        bool comes = Second && Second.Claim();
        float gone = 0f;
        for (int i = 0; i < _count; i++)
        {
            Vector2 aim = (Vector2)CursorManager.Instance.transform.position - Place(i);
            if (comes)
            {
                var t = VirusTuning.I.Second;
                gone = Mathf.Max(gone, (aim.magnitude + 1.6f) * (1f / Mathf.Max(1f, Stats.CurrentProjectileSpeed) + 1f / Mathf.Max(1f, t.ComeSpeed)) + t.ComeWait);
                Bullets.I.Boomerang(Place(i), (Quaternion.Euler(0f, 0f, (_count - 1) * (i == 0 ? 6f : -6f)) * aim).normalized * Stats.CurrentProjectileSpeed, Stats.CurrentDamage, aim.magnitude + 1.6f, t.ComeWait, t.ComeSpeed, by);
                continue;
            }
            // Two of them open a little, so standing still is not the answer to both.
            Bullets.I.Fan(Place(i), Quaternion.Euler(0f, 0f, (_count - 1) * (i == 0 ? 6f : -6f)) * aim, 1, 0f, Stats.CurrentProjectileSpeed, Stats.CurrentDamage, by);
        }
        // Nobody else in the room starts before it is back.
        if (comes) Second.ReleaseIn(gone);
        if (_count > 1) GameFeel.Instance.Curse(RunProgress.Permission.Clipboard, transform.position);
        Visual.Kick();
        LevelAudio.Instance.PlayProjectileThrow();

        EndAttack();
    }
}
