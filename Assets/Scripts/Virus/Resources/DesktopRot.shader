// The wallpaper, eaten cell by cell. Rows slide in steps like a picture that did not finish loading.
Shader "Cursed Cursor/Desktop Rot"
{
    Properties
    {
        [PerRendererData] _MainTex ("Wallpaper", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Amount ("Eaten part", Range(0,1)) = 0
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex; fixed4 _Color; float _Amount; float _RotTick;
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
            v2f vert(appdata_full v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord.xy; o.color = v.color * _Color; return o; }
            float hash(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            float noise(float2 p)
            {
                float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f);
                return lerp(lerp(hash(i), hash(i + float2(1,0)), f.x), lerp(hash(i + float2(0,1)), hash(i + 1), f.x), f.y);
            }
            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;
                float slow = floor(_RotTick * .25);
                float row = floor(uv.y * 54);
                float torn = step(1 - _Amount * .5, hash(float2(row, floor(slow * .5))));
                uv.x += torn * (hash(float2(row, slow)) - .5) * .12 * _Amount;
                fixed4 c = tex2D(_MainTex, uv);
                c.r = lerp(c.r, tex2D(_MainTex, uv + float2(.008, 0)).r, torn);

                // Worms: soft noise paths, cut into square cells and never moving smoothly.
                float2 cell = floor(i.uv * float2(48, 27));
                float path = noise(cell * .13 + slow * .012) * .75 + noise(cell * .31 + 9) * .25;
                float edge = abs(i.uv.x - .5) * .28 + abs(i.uv.y - .5) * .2;
                float eaten = step(1.02 - _Amount * .78, path + edge);
                float rim = step(1.02 - _Amount * .78 - .035, path + edge) * (1 - eaten);
                float2 fine = floor(i.uv * float2(96, 54));
                float odd = fmod(fine.x + fine.y, 2);
                float3 checker = lerp(float3(.04, 0, .08), float3(.64, .29, .96), odd);
                #ifndef UNITY_COLORSPACE_GAMMA
                checker = GammaToLinearSpace(checker);
                #endif
                c.rgb = lerp(c.rgb, checker, eaten);
                c.rgb = lerp(c.rgb, hash(cell + slow) > .5 ? checker : c.rgb, rim);
                return c * i.color;
            }
            ENDCG
        }
    }
}
