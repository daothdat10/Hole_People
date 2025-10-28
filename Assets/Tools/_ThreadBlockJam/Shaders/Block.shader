Shader "Rabbit/Block"
{
    Properties
    {
      _Color ("Base Color", Color) = (1,1,1,1)
        _BaseMap ("Base Map", 2D) = "white" {}
       [HideInInspector]
        [HDR] _EmissionColor ("Emission Color", Color) = (0,0,0,0)
        [NoScaleOffset] _EmissionMap ("Emission Map", 2D) = "black" {}
        [HideInInspector]
        [HDR] _FresnelColor ("Fresnel Color", Color) = (0.8949356, 0, 1, 1)
        _Fresnel_Scale ("Fresnel Scale", Float) = 0.4
        _Fresnel_Power ("Fresnel Power", Float) = 4

        _Smoothness ("Smoothness", Range(0,1)) = 0.4
        _Metal ("Metal", Range(0,1)) = 0
        _Contrast ("Contrast", Range(0,1)) = 0

    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        CGPROGRAM

        #pragma surface surf Standard fullforwardshadows
        #include "UnityCG.cginc"

        sampler2D _BaseMap;
        fixed4 _Color;

        sampler2D _EmissionMap;
        fixed4 _EmissionColor;

        fixed4 _FresnelColor;
        float _Fresnel_Scale;
        float _Fresnel_Power;

        float _Smoothness;
        float _Metal;
        float _Contrast;

        struct Input
        {
            float2 uv_BaseMap;
            float3 viewDir;
             float3 worldNormal;
        };

        void surf(Input IN, inout SurfaceOutputStandard o)
        {
             _EmissionColor=_Color*0.1;
            _FresnelColor=_Color;
            fixed4 baseTex = tex2D(_BaseMap, IN.uv_BaseMap);
            baseTex.rgb= lerp( float3(1,1,1),baseTex.rgb,_Contrast);
            o.Albedo = baseTex.rgb * _Color.rgb;

            // Fresnel Effect
            float3 normalDir = normalize(o.Normal);
            float3 viewDirection = normalize(IN.viewDir);
            float fresnel = pow(1.2 - saturate(dot(normalDir, viewDirection)), _Fresnel_Power);
            fixed3 fresnelColor = _FresnelColor.rgb * fresnel * _Fresnel_Scale;

            // Emission
            fixed3 emissionTex = tex2D(_EmissionMap, IN.uv_BaseMap).rgb;
            fixed3 emission = emissionTex * _EmissionColor.rgb + fresnelColor;

            o.Emission = emission;
            o.Smoothness = _Smoothness;
            o.Metallic = _Metal;
        }
        ENDCG
    }

    FallBack "Diffuse"
}
