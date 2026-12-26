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
        _Floor ("1 on the floor, 0 on hedges", Float) = 0
        _Rough ("Floor: how far a torn edge strays, units", Float) = .12
        _Deep ("Floor: brightness and colour of the deepest hole, 1 for a lip around it", Vector) = (1,1,0,0)
        _Icon ("Floor: file at the bottom of a hole", 2D) = "black" {}
        _IconTorn ("Floor: torn file", 2D) = "black" {}
        _HasIcon ("Icon and torn icon are there", Vector) = (0,0,0,0)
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
            TEXTURE2D(_Icon); TEXTURE2D(_IconTorn);
            TEXTURE2D(_Grid); SAMPLER(sampler_point_clamp); SAMPLER(sampler_linear_clamp);
            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                float4 _Room;
                float4 _ToUv;
                float _Sway;
                float _Dim;
                float _Sat;
                float _Fine;
                float _Floor;
                float _Rough;
                float4 _HasIcon;
                float4 _Deep;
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

            // The floor is a cut carpet of grass, the rot is the hole under it.
            // Ink #0A0014, the cut side of the grass #2F5A12 and of the broken floor #5A3F8F, linear.
            static const half3 Ink = half3(.0030, 0, .0070);
            static const half3 Side = half3(.0284, .1022, .0060);
            static const half3 Lip = half3(.1022, .0497, .2747);
            static const float InkWide = .037, SideWide = .13;
            // Seconds, the same numbers as in RoomDecay.
            static const float Crack = .25, Gone = .37, Press = .08, Drop = .4, Clock = .5;

            float Stage(float shade) { return floor(shade / .3 + .5); }

            // The grid cell under a point, its borders torn in steps of a tenth of a unit.
            float4 CellAt(float2 p)
            {
                float2 border = floor(p * 2.0 + .5), bin = floor(p * 10.0), wide = floor(bin / 3.0);
                float2 stray;
                stray.x = Hash(float2(bin.y, border.x + 31.0)) * .4 + Hash(float2(wide.y, border.x + 57.0)) * .6;
                stray.y = Hash(float2(bin.x, border.y + 83.0)) * .4 + Hash(float2(wide.x, border.y + 97.0)) * .6;
                stray = round((stray * 2.0 - 1.0) * 3.0) / 3.0 * _Rough;
                float2 cells = _Room.zw * 2.0;
                // The outer cells belong to the hedges.
                float2 c = clamp(floor((p + stray) * 2.0) + _Room.zw, float2(4.0, 2.0), cells - float2(5.0, 3.0));
                return SAMPLE_TEXTURE2D_LOD(_Grid, sampler_point_clamp, (c + .5) / cells, 0);
            }

            // What a cell shows: a breaking one keeps its old look until it falls.
            float Shown(float4 g)
            {
                float now = Stage(g.r), old = Stage(g.b);
                return now > old && g.g * Clock < Crack ? old : now;
            }

            half3 Surface(float stage, float2 uv, float2 dx, float2 dy)
            {
                half3 c, soft;
                if (stage < .5) c = soft = SAMPLE_TEXTURE2D_GRAD(_MainTex, sampler_MainTex, uv, dx, dy).rgb;
                else if (stage < 1.5) { c = SAMPLE_TEXTURE2D_GRAD(_Two, sampler_MainTex, uv, dx, dy).rgb; soft = SAMPLE_TEXTURE2D_GRAD(_TwoSoft, sampler_MainTex, uv, dx, dy).rgb; }
                else if (stage < 2.5) { c = SAMPLE_TEXTURE2D_GRAD(_Three, sampler_MainTex, uv, dx, dy).rgb; soft = SAMPLE_TEXTURE2D_GRAD(_ThreeSoft, sampler_MainTex, uv, dx, dy).rgb; }
                else { c = SAMPLE_TEXTURE2D_GRAD(_Four, sampler_MainTex, uv, dx, dy).rgb; soft = SAMPLE_TEXTURE2D_GRAD(_FourSoft, sampler_MainTex, uv, dx, dy).rgb; }
                half3 broken = lerp(soft, c, _Fine);
                bool deep = stage > 2.5;
                broken = lerp(dot(broken, half3(.2126, .7152, .0722)).xxx, broken, deep ? _Deep.y : _Sat) * (deep ? _Deep.x : _Dim);
                return stage < .5 ? c : broken;
            }

            half4 FloorColor(Varyings i)
            {
                float2 p = i.world, dx = ddx(i.uv), dy = ddy(i.uv), wx = ddx(p) / .8, wy = ddy(p) / .8;
                float4 g = CellAt(p);
                float now = Stage(g.r), old = Stage(g.b), t = g.g * Clock;
                bool breaks = now > old, heals = now < old;
                bool cracks = breaks && t < Crack, falls = breaks && t >= Crack && t < Gone, pressed = heals && t < Press;

                // Everything that breaks together sinks as one plate. Its upper end uncovers the hole, no line runs between the squares.
                float fall = saturate((t - Crack) / (Gone - Crack));
                float2 shift = float2(0, falls ? Drop * fall * fall : 0);
                bool plate = false;
                if (falls)
                {
                    float4 above = CellAt(p + shift);
                    plate = Stage(above.r) > Stage(above.b) && above.g * Clock < Gone;
                    if (!plate) shift = float2(0, 0);
                }
                float stage = cracks || plate ? old : now;

                // Only grass moves with the pointer and the ring of a kill. A hole lies still.
                if (stage < .5)
                {
                    float2 w = p + _Room.xy, a = w - _Wake.xy, q = w - _Ring.xy;
                    float reach = length(q) - _Ring.z;
                    shift -= (_Wake.zw * exp(-dot(a, a) * 1.6) + normalize(q + .001) * _Ring.w * exp(-reach * reach * 6.0)) * .3;
                }
                half3 c = Surface(stage, i.uv + shift.x * _ToUv.xy + shift.y * _ToUv.zw, dx, dy);
                if (plate) c *= 1.0 - .85 * fall;
                // Healed ground is dark for a moment, as if a hand still pressed on it.
                if (pressed) c *= lerp(.6, 1.0, t / Press);
                if (falls && !plate)
                {
                    // The missing-file checker, for as long as the square falls.
                    float fine = fmod(abs(floor(p.x * 8.0) + floor(p.y * 8.0)), 2.0);
                    c = lerp(half3(.04, 0, .08), half3(.12, .03, .28), fine);
                }

                // At most one file in every two by two units, at the bottom of a deep hole.
                float2 block = floor(p * .5), pick = float2(Hash(block + 11.0), Hash(block + 23.0));
                float2 home = block * 2.0 + step(.5, pick) + .5;
                float2 at = (p - home) / .8 + .5;
                bool torn = stage > 2.5;
                if (stage > 1.5 && !falls && Hash(block + 5.0) > .65 && all(at > 0.0) && all(at < 1.0) && (torn ? _HasIcon.y : _HasIcon.x) > .5)
                {
                    half4 file = SAMPLE_TEXTURE2D_GRAD(_Icon, sampler_linear_clamp, at, wx, wy);
                    if (torn) file = SAMPLE_TEXTURE2D_GRAD(_IconTorn, sampler_linear_clamp, at, wx, wy);
                    c = lerp(c, file.rgb, file.a);
                }

                // The cut side of the carpet, only under the upper edge of a hole.
                if (stage > .5 && !plate)
                {
                    float above = Shown(CellAt(p + float2(0, InkWide + SideWide)));
                    if (above < .5) c = Side;
                    else if (_Deep.z > .5 && stage > 2.5 && above < 2.5) c = Lip;
                }

                // Ink along the inside of the hole, on its outer line only. Around ground that is about to fall it runs in short strokes.
                float edge = min(min(Stage(CellAt(p + float2(InkWide, 0)).r), Stage(CellAt(p - float2(InkWide, 0)).r)),
                    min(Stage(CellAt(p + float2(0, InkWide)).r), Stage(CellAt(p - float2(0, InkWide)).r)));
                bool ink = now > edge;
                if (cracks) ink = ink && Hash(floor(p * 5.0) + 3.0) < t / (Crack * .8);
                if (ink) c = Ink;

                float2 far = abs((floor(p * 2.0) + .5) * .5 + _Room.xy - _Focus.xy);
                half grey = dot(c, half3(.2126, .7152, .0722)) * .8;
                c = lerp(c, grey.xxx, step(_Focus.z, max(far.x, far.y)) * _Focus.w);
                return half4(c, 1) * i.color;
            }

            half4 Frag(Varyings i) : SV_Target
            {
                if (_Floor > .5) return FloorColor(i);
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
