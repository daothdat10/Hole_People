Shader "Unlit/DimWithHole"
{
    Properties
    {
        _DimColor ("Dim Color", Color) = (0,0,0,0.6)
        _HolePos ("Hole UV Pos", Vector) = (0.5,0.5,0,0)
        _HoleRadius ("Hole Radius (0-1)", Float) = 0.15
        _Feather ("Feather", Float) = 0.05
    }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Overlay" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        GrabPass { "_GrabTex" }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _GrabTex;
            fixed4 _DimColor;
            float4 _HolePos;
            float _HoleRadius;
            float _Feather;

            struct v2f {
                float4 pos : SV_POSITION;
                float2 uv  : TEXCOORD0;
            };

            v2f vert (appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = (v.vertex.xy * 0.5) + 0.5;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float2 uv = i.uv;
                // distance from hole center
                float dist = distance(uv, _HolePos.xy);
                // define mask: 0 inside hole, 1 outside (with feather)
                float edge0 = _HoleRadius;
                float edge1 = _HoleRadius + _Feather;
                float mask = saturate( (dist - edge0) / (edge1 - edge0) );
                // sample grabbed screen behind
                fixed4 bg = tex2D(_GrabTex, uv);
                // final = lerp(original(bg), dimColor overlay blended on bg)
                // we want the dim overlay to darken the image: simple approach: lerp between bg and bg * (1 - alphaDim)
                fixed alphaDim = _DimColor.a;
                fixed4 dimmed = lerp(bg, bg * (1 - alphaDim), alphaDim);
                // combine: inside hole -> bg, outside -> dimmed, with smooth transition
                fixed4 outColor = lerp(bg, dimmed, mask);
                return outColor;
            }
            ENDCG
        }
    }
}
