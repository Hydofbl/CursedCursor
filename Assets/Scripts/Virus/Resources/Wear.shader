// The same wear as on the heads: flatter values, still grain and missing-file patches. For sprites without a white rim.
Shader "Cursed Cursor/Wear"
{
    Properties
    {
        _MainTex ("Sprite", 2D) = "white" {}
        [NoScaleOffset] _WearMask ("Patches: R first, G second, B third stage", 2D) = "black" {}
        _Level ("Level index, 0 is clean", Range(0, 3)) = 0
        _Grain ("Grain. 0, .06, .035, .04 per level", Range(0, .2)) = 0
        _Patch ("Patch stage", Range(0, 3)) = 0
        _Seed ("Moves mask and grain", Float) = 0
        _MaskSize ("Units one mask covers", Float) = 2
        _Cell ("Checker cell in units", Float) = .07
        _Keep ("White and hurting red stay as they are", Range(0, 1)) = 0
        [HideInInspector] _Color ("Tint", Color) = (1,1,1,1)
        [HideInInspector] _RendererColor ("RendererColor", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
        Cull Off
        ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/Shaders/2D/Include/Core2D.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_WearMask); SAMPLER(sampler_linear_repeat);
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float _Level;
                float _Grain;
                float _Patch;
                float _Seed;
                float _MaskSize;
                float _Cell;
                float _Keep;
            CBUFFER_END

            struct Attributes { float3 positionOS : POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float2 local : TEXCOORD1; half4 color : COLOR; };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                SetUpSpriteInstanceProperties();
                // Taken before the flip: the wear belongs to the object and turns with it.
                o.local = v.positionOS.xy;
                o.positionCS = TransformObjectToHClip(UnityFlipSprite(v.positionOS, unity_SpriteProps.xy));
                o.uv = v.uv;
                o.color = v.color * _Color * unity_SpriteColor;
                return o;
            }

            float3 Hash3(float2 p)
            {
                float3 q = frac(p.xyx * float3(.1031, .1030, .0973));
                q += dot(q, q.yxz + 33.33);
                return frac((q.xxy + q.yzz) * q.zyx);
            }

            half4 Frag(Varyings i) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
                // What takes its colour from the tint is worn after the tint.
                c.rgb *= lerp(half3(1, 1, 1), i.color.rgb, _Keep);
                // The heads were measured in sRGB, so the wear is worked out there too.
                #ifndef UNITY_COLORSPACE_GAMMA
                    c.rgb = LinearToSRGB(c.rgb);
                #endif
                // Contrast loss: level 2 = .67x + 30, levels 3 and 4 = .82x + 15 (of 255).
                float two = saturate(_Level), three = saturate(_Level - 1.0);
                half3 clean = c.rgb;
                float white = smoothstep(.9, .96, min(c.r, min(c.g, c.b))) * _Keep;
                float red = step(.7, c.r) * step(max(c.g, c.b), .35) * _Keep;
                c.rgb = c.rgb * lerp(lerp(1.0, .67, two), .82, three) + lerp(lerp(0.0, .118, two), .059, three);
                c.rgb = lerp(c.rgb, clean, max(white, red * .7));
                // Still grain, 1.5 px at 1080p, on seven of ten cells.
                float2 dust = floor(i.local * 72.0 + 4096.0 + _Seed * 17.0);
                float carries = step(Hash3(dust + 91.7).x, .7);
                c.rgb = saturate(c.rgb + (Hash3(dust) * 2.0 - 1.0) * _Grain * carries * (1.0 - white));
                // Missing-file patches. Each stage keeps the patches of the one before.
                float3 mask = SAMPLE_TEXTURE2D(_WearMask, sampler_linear_repeat, i.local / _MaskSize + .5 + _Seed * float2(.37, .61)).rgb;
                float3 on = step(.5, saturate(_Patch - float3(0, 1, 2)));
                float hole = dot(step(.5, mask) * on, 1.0) > 0 ? 1.0 : 0.0;
                float2 cell = floor(i.local / _Cell + 1024.0);
                float odd = fmod(cell.x + cell.y, 2.0);
                c.rgb = lerp(c.rgb, lerp(half3(0, 0, 0), half3(.635, .290, .957), odd), hole);
                #ifndef UNITY_COLORSPACE_GAMMA
                    c.rgb = SRGBToLinear(c.rgb);
                #endif
                return c * half4(lerp(i.color.rgb, half3(1, 1, 1), _Keep), i.color.a);
            }
            ENDHLSL
        }
    }
}
