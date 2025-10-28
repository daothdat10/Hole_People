Shader "Custom/FakeDepthRim"
{
    Properties
    {
        _MainColor ("Main Color", Color) = (0.3, 0.1, 0.1, 1)
        _RimColor ("Rim Color", Color) = (1, 0.2, 0.2, 1)
        _RimPower ("Rim Power", Range(0.5, 8.0)) = 3.0
        _RimIntensity ("Rim Intensity", Range(0, 2)) = 1.0
        _DepthFactor ("Depth Factor", Range(0, 1)) = 0.5
        _CenterBrightness ("Center Brightness", Range(0, 1)) = 0.1
    }
    
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200
        
        CGPROGRAM
        #pragma surface surf Lambert
        
        float4 _MainColor;
        float4 _RimColor;
        float _RimPower;
        float _RimIntensity;
        float _DepthFactor;
        float _CenterBrightness;
        
        struct Input
        {
            float3 viewDir;
            float3 worldPos;
            float3 worldNormal;
        };
        
        void surf (Input IN, inout SurfaceOutput o)
        {
            // Tính toán rim lighting
            half rim = 1.0 - saturate(dot(normalize(IN.viewDir), o.Normal));
            rim = pow(rim, _RimPower);
            
            // Tính fake depth từ view direction
            float depth = saturate(dot(normalize(IN.viewDir), o.Normal));
            depth = pow(depth, 2.0) * _DepthFactor;
            
            // Kết hợp màu chính với độ sâu giả
            float3 baseColor = _MainColor.rgb * (1.0 - depth + _CenterBrightness);
            
            // Thêm rim lighting
            float3 rimLight = _RimColor.rgb * rim * _RimIntensity;
            
            // Kết quả cuối cùng
            o.Albedo = baseColor + rimLight;
            o.Alpha = 1.0;
        }
        ENDCG
    }
    
    FallBack "Diffuse"
}

// ========================================
// PHIÊN BẢN CHO SHADERGRAPH / HLSL
// ========================================

/*
// Code cho Custom Function Node trong Shader Graph:

void FakeDepthRim_float(
    float3 ViewDir, 
    float3 Normal,
    float4 MainColor,
    float4 RimColor,
    float RimPower,
    float RimIntensity,
    float DepthFactor,
    float CenterBrightness,
    out float3 Color)
{
    // Rim lighting
    float rim = 1.0 - saturate(dot(normalize(ViewDir), normalize(Normal)));
    rim = pow(rim, RimPower);
    
    // Fake depth
    float depth = saturate(dot(normalize(ViewDir), normalize(Normal)));
    depth = pow(depth, 2.0) * DepthFactor;
    
    // Base color với depth
    float3 baseColor = MainColor.rgb * (1.0 - depth + CenterBrightness);
    
    // Thêm rim
    float3 rimLight = RimColor.rgb * rim * RimIntensity;
    
    Color = baseColor + rimLight;
}
*/

// ========================================
// PHIÊN BẢN GLSL (cho Three.js, WebGL)
// ========================================

/*
// Vertex Shader:
varying vec3 vNormal;
varying vec3 vViewPosition;

void main() {
    vNormal = normalize(normalMatrix * normal);
    vec4 mvPosition = modelViewMatrix * vec4(position, 1.0);
    vViewPosition = -mvPosition.xyz;
    gl_Position = projectionMatrix * mvPosition;
}

// Fragment Shader:
uniform vec3 mainColor;
uniform vec3 rimColor;
uniform float rimPower;
uniform float rimIntensity;
uniform float depthFactor;
uniform float centerBrightness;

varying vec3 vNormal;
varying vec3 vViewPosition;

void main() {
    vec3 normal = normalize(vNormal);
    vec3 viewDir = normalize(vViewPosition);
    
    // Rim lighting
    float rim = 1.0 - max(0.0, dot(viewDir, normal));
    rim = pow(rim, rimPower);
    
    // Fake depth
    float depth = max(0.0, dot(viewDir, normal));
    depth = pow(depth, 2.0) * depthFactor;
    
    // Base color
    vec3 baseColor = mainColor * (1.0 - depth + centerBrightness);
    
    // Add rim
    vec3 rimLight = rimColor * rim * rimIntensity;
    
    gl_FragColor = vec4(baseColor + rimLight, 1.0);
}
*/