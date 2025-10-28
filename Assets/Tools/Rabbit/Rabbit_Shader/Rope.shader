Shader "Rabbit/Rope"
{
	  Properties
    {
		
		 _MainTex("Texture", 2D) = "white" {}
		_Scale("Scale",float) = 1
		 _RopeTex("Texture", 2D) = "white" {}
		_ScaleRope("ScaleRope",float) = 1
		_Process("Process",float) = 1


	
	
    }
    SubShader
    {
         Tags
        {
           "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }
		
		
		Blend SrcAlpha OneMinusSrcAlpha
		LOD 100
	
		Pass
		{
        CGPROGRAM
         
        #pragma vertex vert
		#pragma fragment frag
		#pragma multi_compile_local _ UNITY_UI_CLIP_RECT
        #pragma multi_compile_local _ UNITY_UI_ALPHACLIP


		#include "UnityCG.cginc"
		 
     
                struct appdata_t
				{
					float4 vertex : POSITION;
					float2 uv : TEXCOORD0;
				};

				struct v2f
				{
					float2 uv : TEXCOORD0;
					float4 vertex : SV_POSITION;
				};
		
				sampler2D _MainTex;
				sampler2D _RopeTex;
				float4 _MainTex_ST;
				float4 _RopeTex_ST;
				float _Scale;
				float _ScaleRope;
				float _Process;
				



				v2f vert(appdata_t v)
				{
					v2f o;
					o.vertex = UnityObjectToClipPos(v.vertex);
					o.uv = TRANSFORM_TEX(v.uv, _MainTex);

					UNITY_TRANSFER_FOG(o,o.vertex);
					return o;
				}

			

				half4 frag(v2f i) : SV_Target
				{
					fixed4 col = tex2D(_MainTex,fixed2( i.uv.x*_Scale,i.uv.y));
					fixed4 colRope = tex2D(_RopeTex,fixed2( i.uv.x*_ScaleRope,i.uv.y));
					colRope= lerp(col,colRope,colRope.a);
					fixed4 snake= lerp(col,colRope,i.uv.x<_Process);
				
					return snake;
				}
	
        ENDCG
		}
	
	 }
}
