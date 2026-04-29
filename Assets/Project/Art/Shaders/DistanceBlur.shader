Shader "Custom/DistanceBlur"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _BlurStrength ("Blur Strength", Float) = 1.0
        _StartDist ("Start Distance", Float) = 5.0
        _EndDist ("End Distance", Float) = 20.0
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            ZTest Always Cull Off ZWrite Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _CameraDepthTexture;

            float _BlurStrength;
            float _StartDist;
            float _EndDist;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            float Linear01Depth(float z)
            {
                return LinearEyeDepth(z) / _ProjectionParams.z;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float depth = SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, i.uv);

                // 👉 如果是天空（深度接近1）
                if (depth >= 0.9999)
                {
                    return tex2D(_MainTex, i.uv); // 不模糊
                }

                float linearDepth = LinearEyeDepth(depth);

                float blurFactor = saturate((linearDepth - _StartDist) / (_EndDist - _StartDist));
                blurFactor *= _BlurStrength;

                float2 offset = float2(0.002, 0.002) * blurFactor;

                fixed4 col = tex2D(_MainTex, i.uv);
                col += tex2D(_MainTex, i.uv + offset);
                col += tex2D(_MainTex, i.uv - offset);
                col += tex2D(_MainTex, i.uv + float2(offset.x, -offset.y));
                col += tex2D(_MainTex, i.uv + float2(-offset.x, offset.y));

                col /= 5;

                return col;
            }
            ENDCG
        }
    }
}