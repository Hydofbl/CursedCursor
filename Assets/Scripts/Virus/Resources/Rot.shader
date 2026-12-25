// A drawn surface with its three broken versions. A small per-room grid says how broken each cell is.
Shader "Cursed Cursor/Rot"
{
    Properties
    {
        _MainTex ("Clean", 2D) = "white" {}
        _Two ("Level 2", 2D) = "white" {}
        _Three ("Level 3", 2D) = "white" {}
        _Four ("Level 4", 2D) = "white" {}
        _Grid ("Rot grid", 2D) = "black" {}
        _Room ("Room centre and size", Vector) = (0,0,18,10)
        _ToUv ("World right and up in texture units", Vector) = (0,0,0,0)
        _Sway ("Idle sway in units", Float) = 0
        _Dim ("Brightness of broken cells", Float) = 1
        _Sat ("Colour of broken cells", Float) = 1
        _Fine ("Fine detail of broken cells", Float) = 1
        _TwoSoft ("Level 2, soft", 2D) = "white" {}
        _ThreeSoft ("Level 3, soft", 2D) = "white" {}
        _FourSoft ("Level 4, soft", 2D) = "white" {}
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
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_Two); TEXTURE2D(_Three); TEXTURE2D(_Four);
            TEXTURE2D(_TwoSoft); TEXTURE2D(_ThreeSoft); TEXTURE2D(_FourSoft);
            TEXTURE2D(_Grid); SAMPLER(sampler_point_clamp);
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float4 _Room;
                float4 _ToUv;
                float _Sway;
                float _Dim;
                float _Sat;
                float _Fine;
            CBUFFER_END
            float _RotTick;
            // Set by Juice: ring centre, radius, strength; pointer and its push; quarter beats
            float4 _Ring, _Wake;
            float _BeatStep;
            // Set by GameFeel: centre, half size and strength of the square that keeps its colour
            float4 _Focus;

            struct Attributes { float3 positionOS : POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; float2 world : TEXCOORD1; half4 color : COLOR; };

            Varyings Vert(Attributes v)
            {
                Varyings o;
                float3 world = TransformObjectToWorld(v.positionOS);
                o.positionCS = TransformWorldToHClip(world);
                o.uv = v.uv;
                o.world = world.xy - _Room.xy;
                o.color = v.color * _Color;
                return o;
            }

            float Hash(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }

            half4 Frag(Varyings i) : SV_Target
            {
                // Broken rows slide sideways in whole pixels of a coarse grid, never smoothly.
                float2 cell = floor(i.world * 2.0);
                float2 grid = i.world / _Room.zw + .5;
                if (_Sway > 0)
                {
                    // In the hedges the border follows the leaves, never the squares of the grid.
                    float leaf = dot(SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv).rgb, float3(.3, .6, .1));
                    float2 world = i.world + _Room.xy;
                    float2 bend = float2(sin(world.y * 2.3 + sin(world.x * 1.7) * 1.6), sin(world.x * 2.1 + sin(world.y * 1.9) * 1.6));
                    grid += (bend * .3 + (leaf - .35) * float2(.9, -.7)) / _Room.zw;
                }
                float rot = SAMPLE_TEXTURE2D(_Grid, sampler_point_clamp, grid).r;
                float row = floor(i.world.y * 9.0);
                float jump = step(.86, Hash(float2(row, floor(_RotTick * .5)))) * step(.5, rot);
                // The leaves sway on the beat, bend behind the pointer and lift when a kill's ring passes.
                float2 w = i.world + _Room.xy, p = w - _Wake.xy, q = w - _Ring.xy;
                float reach = length(q) - _Ring.z;
                float2 d = float2(sin(_BeatStep * .3927 + w.x * .8 + w.y * 1.3), 0) * _Sway;
                d += (_Wake.zw * exp(-dot(p, p) * 1.6) + normalize(q + .001) * _Ring.w * exp(-reach * reach * 6.0)) * (_Sway > 0 ? 1.0 : .3);
                float2 uv = i.uv - d.x * _ToUv.xy - d.y * _ToUv.zw;
                uv.x += jump * (Hash(float2(row, 7.0)) - .5) * .05 * rot;

                half4 clean = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);
                half4 two = SAMPLE_TEXTURE2D(_Two, sampler_MainTex, uv);
                half4 three = SAMPLE_TEXTURE2D(_Three, sampler_MainTex, uv);
                half4 four = SAMPLE_TEXTURE2D(_Four, sampler_MainTex, uv);
                half4 c = clean;
                c = rot > .2 ? two : c;
                c = rot > .5 ? three : c;
                c = rot > .8 ? four : c;
                if (rot > .2)
                {
                    if (_Fine < 1.0)
                    {
                        // Large shapes stay, the grain steps back so that heads and bullets come first.
                        half3 soft = rot > .8 ? SAMPLE_TEXTURE2D(_FourSoft, sampler_MainTex, uv).rgb : rot > .5 ? SAMPLE_TEXTURE2D(_ThreeSoft, sampler_MainTex, uv).rgb : SAMPLE_TEXTURE2D(_TwoSoft, sampler_MainTex, uv).rgb;
                        c.rgb = lerp(soft, c.rgb, _Fine);
                    }
                    c.rgb = lerp(dot(c.rgb, half3(.2126, .7152, .0722)).xxx, c.rgb, _Sat) * _Dim;
                }

                // Cells that are changing right now show the missing-file checker.
                // Settled cells sit on 0, .3, .6 and .9.
                float changing = step(.03, abs(rot - round(rot / .3) * .3));
                float fine = fmod(abs(floor(i.world.x * 8.0) + floor(i.world.y * 8.0)), 2.0);
                float flicker = step(.35, Hash(cell + floor(_RotTick)));
                half3 checker = lerp(half3(.04, 0, .08), half3(.37, .07, .92), fine);
                c.rgb = lerp(c.rgb, checker, changing * flicker);
                float2 away = abs((cell + .5) * .5 + _Room.xy - _Focus.xy);
                float grey = dot(c.rgb, half3(.2126, .7152, .0722)) * (_Sway > 0 ? .6 : .8);
                c.rgb = lerp(c.rgb, grey.xxx, (_Sway > 0 ? 1.0 : step(_Focus.z, max(away.x, away.y))) * _Focus.w);
                return c * i.color;
            }
            ENDHLSL
        }
    }
}
