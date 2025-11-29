Shader "Custom/TransparentGlass"
{
    Properties
    {
        _Color ("Glass Tint", Color) = (0.8, 0.9, 1.0, 1.0)
        _Transparency ("Transparency", Range(0, 1)) = 0.5
        _WaveSpeed ("Wave Speed", Float) = 2.0
        _WaveAmplitude ("Wave Amplitude", Float) = 0.5
        _FresnelPower ("Fresnel Power", Float) = 2.0
        _GlowColor ("Glow Color", Color) = (0.3, 0.5, 1.0, 1.0)
    }
    
    SubShader
    {
        Tags 
        { 
            "Queue"="Transparent" 
            "RenderType"="Transparent" 
            "IgnoreProjector"="True"
        }
        
        LOD 200
        
        // Bật blending cho transparency
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
            };
            
            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 worldNormal : TEXCOORD1;
                float3 viewDir : TEXCOORD2;
            };
            
            float4 _Color;
            float _Transparency;
            float _WaveSpeed;
            float _WaveAmplitude;
            float _FresnelPower;
            float4 _GlowColor;
            
            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.worldNormal = UnityObjectToWorldNormal(v.normal);
                
                float3 worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.viewDir = normalize(_WorldSpaceCameraPos - worldPos);
                
                return o;
            }
            
            fixed4 frag(v2f i) : SV_Target
            {
                // Tạo hiệu ứng sóng
                float wave = sin(i.uv.x * 15.0 + _Time.y * _WaveSpeed) * 
                            cos(i.uv.y * 15.0 + _Time.y * _WaveSpeed);
                wave = wave * 0.5 + 0.5;
                wave *= _WaveAmplitude;
                
                // Fresnel effect (viền sáng)
                float fresnel = 1.0 - saturate(dot(i.worldNormal, i.viewDir));
                fresnel = pow(fresnel, _FresnelPower);
                
                // Màu cuối cùng
                float3 finalColor = _Color.rgb * (0.5 + wave * 0.5);
                finalColor += _GlowColor.rgb * fresnel * 0.5;
                
                // Alpha (độ trong suốt)
                float alpha = _Transparency * (0.3 + wave * 0.4);
                
                return fixed4(finalColor, alpha);
            }
            ENDCG
        }
    }
    
    FallBack "Transparent/Diffuse"
}