Shader "Unlit/CheckerboardWorld"
{
    Properties
    {
        _ColorA ("Color A", Color) = (1,1,1,1)
        _ColorB ("Color B", Color) = (0,0,0,1)
        _TileSize ("Tile Size (World Units)", float) = 0.5
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float3 worldPos : TEXCOORD0;
            };

            float4 _ColorA;
            float4 _ColorB;
            float _TileSize;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);

                // 转世界坐标
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;

                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // 使用世界坐标（XZ 平面）
                float2 coord = i.worldPos.xz / _TileSize;

                float2 tile = floor(coord);

                // 奇偶判断（更稳定写法）
                float pattern = frac((tile.x + tile.y) * 0.5) * 2;

                return lerp(_ColorA, _ColorB, pattern);
            }
            ENDCG
        }
    }
}