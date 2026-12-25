// The white of a hit: the picture comes apart in three rows for one tick, like a badly sent image.
Shader "Hidden/CursedCursor/Torn"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Tear ("Tear", Float) = .06
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="False" }
        Cull Off Lighting Off ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float _Tear;
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
            v2f vert(appdata_full v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                o.color = v.color;
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                float row = floor(i.uv.y * 5.0);
                i.uv.x += (fmod(row, 2.0) < .5 ? 1.0 : -1.0) * _Tear;
                return fixed4(1, 1, 1, tex2D(_MainTex, i.uv).a * i.color.a);
            }
            ENDCG
        }
    }
}
