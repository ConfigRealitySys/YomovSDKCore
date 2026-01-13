Shader "Aiferu/URP/LBE/Void/Cube"
{
	Properties
	{
		_BaseMap( "BaseMap", 2D ) = "white" {}
		_BaseColor( "BaseColor", Color ) = ( 1, 1, 1, 1 )
	}
	
	SubShader
	{
		LOD 0
		Tags {"RenderType" = "Transparent" "Queue" = "Transparent"}
		Pass
		{
			Name "Unlit"
			ZWrite Off
			Blend One One
			
			CGPROGRAM
			#pragma target 3.0
			#include "UnityCG.cginc"
			#pragma vertex UnlitPassVertex
			#pragma fragment UnlitPassFragment

			struct Attribute
			{
				float4 posOS : POSITION;
				half2 uv : TEXCOORD0;
				half4 vertexColor : COLOR;
				UNITY_VERTEX_INPUT_INSTANCE_ID //Insert
			};

			struct Varying
			{
				float4 posCS : SV_POSITION;
				half2 uv : TEXCOORD0;
				half4 vertexColor : TEXCOORD1;
				UNITY_VERTEX_OUTPUT_STEREO //Insert
			};

			sampler2D _BaseMap;
			half4 _BaseMap_ST;
			half4 _BaseColor;

			Varying UnlitPassVertex (Attribute IN)
			{
				Varying OUT = (Varying)0;
				UNITY_SETUP_INSTANCE_ID(IN); //Insert
				UNITY_INITIALIZE_OUTPUT(Varying, OUT); //Insert
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT); //Insert
				OUT.posCS = UnityObjectToClipPos(IN.posOS);
				OUT.uv = TRANSFORM_TEX(IN.uv,_BaseMap);
				OUT.vertexColor = IN.vertexColor;
				return OUT;
			}

			half4 UnlitPassFragment (Varying IN) : SV_Target
			{
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(IN); //Insert
				half4 baseMap = tex2D(_BaseMap,IN.uv);
				half4 col = baseMap*_BaseColor*IN.vertexColor*IN.vertexColor.a;
				return col;
			}
			
			ENDCG
		}
	}

}