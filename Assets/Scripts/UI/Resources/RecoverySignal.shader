Shader "Cursed Cursor/Photo signal"
{
    Properties
    {
        [PerRendererData] _MainTex ("Photograph", 2D) = "white" {}
        _Shift ("Channel offset", Float) = 0.005
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _Shift;

            struct Output
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Output vert(float4 vertex : POSITION, float2 uv : TEXCOORD0)
            {
                Output result;
                result.position = UnityObjectToClipPos(vertex);
                result.uv = uv;
                return result;
            }

            half4 frag(Output input) : SV_Target
            {
                // Split the printed image in narrow bands. No screen capture or camera pass.
                float2 uv = input.uv;
                float seam = step(abs(uv.y - 0.215), 0.022) + step(abs(uv.y - 0.635), 0.008);
                uv.x = saturate(uv.x + seam * 2.8 * _Shift);
                float2 offset = float2((1 + seam) * _Shift, 0);
                half4 pixel = tex2D(_MainTex, uv);
                pixel.r = tex2D(_MainTex, saturate(uv + offset)).r;
                pixel.b = tex2D(_MainTex, saturate(uv - offset)).b;
                return pixel;
            }
            ENDCG
        }
    }
}
