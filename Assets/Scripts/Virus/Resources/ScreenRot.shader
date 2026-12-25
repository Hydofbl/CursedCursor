// Whole-picture tearing for short moments: being hit, a new permission, a boss phase, a room change.
Shader "Cursed Cursor/Screen Rot"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off Blend Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            float _ScreenRot;
            float _RotTick;
            float4 _ScreenRotSafe;
            float Hash(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            half4 Frag(Varyings i) : SV_Target
            {
                float2 uv = i.texcoord;
                if (_ScreenRot <= .001) return SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);
                float tick = floor(_RotTick);
                // The rows around the pointer stay whole, so the player never loses it.
                float safe = smoothstep(.06, .12, abs(uv.y - _ScreenRotSafe.y));
                float band = floor(uv.y * 26.0);
                float torn = step(1.0 - _ScreenRot * .55, Hash(float2(band, tick))) * safe;
                float shift = (Hash(float2(band, tick + 3.0)) - .5) * .16 * _ScreenRot * torn;
                float2 block = floor(uv * float2(32, 18));
                float stuck = step(1.0 - _ScreenRot * .12, Hash(block + tick * 1.7)) * safe;
                uv.x += shift;
                uv = lerp(uv, (block + .5) / float2(32, 18), stuck * .85);
                float split = .006 * _ScreenRot * torn;
                half4 c = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv);
                c.r = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv + float2(split, 0)).r;
                c.b = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv - float2(split, 0)).b;
                return c;
            }
            ENDHLSL
        }
    }
}
