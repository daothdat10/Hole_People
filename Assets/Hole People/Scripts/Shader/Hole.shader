Shader "Unlit/Hole"
{
    SubShader
    {
        // Vẫn render sau Geometry (Geometry+1)
        Tags {"Queue" = "Geometry+1" "RenderType"="Opaque"}

        // Vẫn giữ nguyên logic:
        // Không ghi vào buffer màu (tạo ra "lỗ" vô hình)
        ColorMask 0
        // Nhưng GHI vào buffer độ sâu (để che vật thể khác)
        ZWrite On

        // Thay vì Pass{} rỗng, chúng ta dùng một Pass với shader tối giản
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            // Struct đầu vào (chỉ cần vị trí đỉnh)
            struct appdata
            {
                float4 vertex : POSITION;
            };

            // Struct đầu ra (chỉ cần vị trí clip space)
            struct v2f
            {
                float4 pos : SV_POSITION;
            };

            // Vertex shader tối giản
            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                return o;
            }

            // Fragment shader tối giản
            // Nó sẽ return màu 0 (màu đen), nhưng ColorMask 0
            // sẽ ngăn không cho màu này được ghi vào màn hình.
            fixed4 frag(v2f i) : SV_Target
            {
                return 0;
            }
            ENDCG
        }
    }
}