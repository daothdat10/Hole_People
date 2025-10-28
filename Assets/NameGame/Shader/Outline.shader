Shader "Rabbit/Outline"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _HColor ("Highlight Color", Color) = (1,1,1,1)
        _SColor ("Shadow Color", Color) = (0.2,0.2,0.2,1)
        _MainTex ("Main Texture", 2D) = "white" {}
        _RampThreshold ("Ramp Threshold", Range(0,1)) = 0.5
        _RampSmoothing ("Ramp Smoothing", Range(0.001,1)) = 0.1
        [Toggle(_ENABLE_SPECULAR)] _EnableSpecular ("Enable Specular", Float) = 1
        _MySpecColor ("Specular Color", Color) = (1,1,1,1)
        _MySpecSize ("Specular Size", Range(0.01,1)) = 0.1
        _SpecTex ("Specular Texture", 2D) = "white" {}
        [Toggle(_USE_NORMAL)] _UseNormal ("Use Normal Map", Float) = 0
        _BumpMap ("Normal Map", 2D) = "bump" {}
        _NormalStrength ("Normal Strength", Range(0,2)) = 1

        // Thêm outline ở đây
        _OutlineColor ("Outline Color", Color) = (0,0,0,1)
        _OutlineWidth ("Outline Width", Range(0, 0.05)) = 0.02
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        // Pass Outline
        Pass
        {
            Name "OUTLINE"
            Tags { "LightMode" = "Always" }

            Cull Front    // Quan trọng: vẽ mặt ngoài

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            uniform float _OutlineWidth;
            uniform float4 _OutlineColor;

            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
            };

            v2f vert(appdata v)
            {
                v2f o;
                float3 norm = normalize(v.normal);
                // Scale theo normal ra ngoài
                o.pos = UnityObjectToClipPos(v.vertex + float4(norm * _OutlineWidth, 0));
                return o;
            }

            half4 frag(v2f i) : SV_Target
            {
                return _OutlineColor;
            }
            ENDCG
        }

        // Main Surface Pass
        CGPROGRAM
        #pragma surface surf ToonyColorsCustom fullforwardshadows addshadow
        #pragma multi_compile _ _ENABLE_SPECULAR
        #pragma multi_compile _ _USE_NORMAL
        #pragma target 3.0

        sampler2D _MainTex;
        sampler2D _SpecTex;
        sampler2D _BumpMap;
        float4 _Color;
        float4 _HColor;
        float4 _SColor;
        float _RampThreshold;
        float _RampSmoothing;
        float4 _MySpecColor;
        float _MySpecSize;
        float _NormalStrength;

        struct Input
        {
            float2 uv_MainTex;
            float2 uv_BumpMap;
            float3 viewDir;
            INTERNAL_DATA
        };

        void surf(Input IN, inout SurfaceOutput o)
        {
            float3 texColor = tex2D(_MainTex, IN.uv_MainTex).rgb;
            float3 baseColor = texColor * _Color.rgb;
            o.Albedo = baseColor;
            o.Alpha = 1;

            #ifdef _USE_NORMAL
            half3 tangentNormal = UnpackNormal(tex2D(_BumpMap, IN.uv_BumpMap));
            tangentNormal.xy *= _NormalStrength;
            tangentNormal = normalize(tangentNormal);
            o.Normal = tangentNormal;
            #endif
        }

        inline half4 LightingToonyColorsCustom(SurfaceOutput s, half3 lightDir, half3 viewDir, half atten)
        {
            half3 normal = normalize(s.Normal);
            half NdotL = dot(normal, lightDir);

            half ramp = smoothstep(_RampThreshold - _RampSmoothing * 0.5,
                                   _RampThreshold + _RampSmoothing * 0.5,
                                   NdotL);
            half3 diffuse = lerp(_SColor.rgb, _HColor.rgb, ramp) * s.Albedo;

            #ifdef _ENABLE_SPECULAR
            half3 h = normalize(lightDir + viewDir);
            half NdotH = max(0, dot(normal, h));
            half spec = pow(NdotH, 1.0 / _MySpecSize);
            half3 specSample = tex2D(_SpecTex, float2(0.5,0.5)).rgb;
            half3 specular = spec * _MySpecColor.rgb * specSample;
            diffuse += specular;
            #endif

            return half4(diffuse * _LightColor0.rgb * atten, 1);
        }

        ENDCG
    }

    Fallback "Diffuse"
}
