Shader "DuetCats/IrisTransition" {
    Properties {
        _IrisSize ("Iris Size", Range(0, 3)) = 2.6
        _OvalAspect ("Oval Aspect", Range(1, 4)) = 2.2
        _Feather ("Edge Feather", Range(0.001, 0.2)) = 0.035
    }
    SubShader {
        Tags { "Queue"="Transparent+100" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            float _IrisSize;
            float _OvalAspect;
            float _Feather;

            v2f vert(appdata input) {
                v2f output;
                output.vertex = UnityObjectToClipPos(input.vertex);
                output.uv = input.uv;
                return output;
            }

            fixed4 frag(v2f input) : SV_Target {
                float2 centered = input.uv * 2.0 - 1.0;
                float ovalDistance = length(float2(centered.x, centered.y * _OvalAspect));
                float alpha = smoothstep(_IrisSize - _Feather, _IrisSize + _Feather, ovalDistance);
                if (_IrisSize <= 0.001) alpha = 1.0;
                return fixed4(0.0, 0.0, 0.0, alpha);
            }
            ENDCG
        }
    }
}
