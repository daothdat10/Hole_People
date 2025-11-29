Shader "Custom/ColorfulWave"
{
    Properties
    {
        _Color1 ("Color 1", Color) = (0.2, 0.5, 1.0, 1.0)
        _Color2 ("Color 2", Color) = (1.0, 0.3, 0.5, 1.0)
        _Color3 ("Color 3", Color) = (0.3, 1.0, 0.5, 1.0)
        _WaveSpeed ("Wave Speed", Float) = 1.0
        _WaveFrequency ("Wave Frequency", Float) = 10.0
        _MixSpeed ("Color Mix Speed", Float) = 0.5
    }
    
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200
        
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };
            
            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };
            
            float4 _Color1;
            float4 _Color2;
            float4 _Color3;
            float _WaveSpeed;
            float _WaveFrequency;
            float _MixSpeed;
            
            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }
            
            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;
                
                // Tạo pattern sóng
                float wave1 = sin(uv.x * _WaveFrequency + _Time.y * _WaveSpeed) * 0.5 + 0.5;
                float wave2 = cos(uv.y * _WaveFrequency + _Time.y * _WaveSpeed * 0.8) * 0.5 + 0.5;
                float pattern = wave1 * wave2;
                
                // Mix màu sắc
                float3 color = lerp(_Color1.rgb, _Color2.rgb, pattern);
                
                float timeFactor = sin(_Time.y * _MixSpeed + uv.x + uv.y) * 0.5 + 0.5;
                color = lerp(color, _Color3.rgb, timeFactor);
                
                return fixed4(color, 1.0);
            }
            ENDCG
        }
    }
    
    FallBack "Diffuse"
}