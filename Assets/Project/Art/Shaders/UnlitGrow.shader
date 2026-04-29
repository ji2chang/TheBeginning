Shader "Custom/UnlitGlow"
{
    Properties
    {
        _Color ("Color", Color) = (1, 0.8, 0.4, 1)
        _GlowStrength ("Glow Strength", Range(0, 5)) = 1.5
        _Radius ("Radius", Range(0, 1)) = 0.45
        _Softness ("Softness", Range(0.001, 0.5)) = 0.15
        _MainTex ("Particle Texture", 2D) = "white" {}
    }

    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "PreviewType"="Plane" }
        Blend One One
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float4 color : COLOR;
            };

            sampler2D _MainTex;
            float4 _Color;
            float _GlowStrength;
            float _Radius;
            float _Softness;

            v2f vert (appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // 粒子纹理采样
                fixed4 tex = tex2D(_MainTex, i.uv);

                // 以 UV 中心为圆心计算距离
                float2 center = float2(0.5, 0.5);
                float dist = length(i.uv - center);

                // 圆形遮罩
                float circle = 1.0 - smoothstep(_Radius, _Radius + _Softness, dist);

                // 颜色合成：Color属性 × 顶点颜色 × 纹理alpha × 圆形遮罩
                float3 col = _Color.rgb * i.color.rgb * _GlowStrength;
                float alpha = tex.a * i.color.a * circle;

                return float4(col * alpha, alpha);
            }

            ENDCG
        }
    }
}