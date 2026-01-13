Shader "Aiferu/URP/DepthOnly"
{
	Properties
	{
		
	}

	SubShader
	{
		LOD 0
		
		Tags {"RenderType"="Transparent" "Queue"="Transparent"}

		Cull Back
		
		Pass
		{
			Name "DepthOnly"
			ZWrite On
			ZTest LEqual
			ColorMask 0
			CGPROGRAM
			#pragma target 3.0
			#include "UnityCG.cginc"

			#pragma vertex UnlitPassVertex
			#pragma fragment UnlitPassFragment

			struct Attribute
			{
				float4 posOS : POSITION;
				UNITY_VERTEX_INPUT_INSTANCE_ID //Insert
			};

			struct Varying
			{
				float4 posCS : SV_POSITION;
				UNITY_VERTEX_OUTPUT_STEREO //Insert
			};

			Varying UnlitPassVertex (Attribute IN)
			{
				Varying OUT = (Varying)0;
				UNITY_SETUP_INSTANCE_ID(IN); //Insert
				UNITY_INITIALIZE_OUTPUT(Varying, OUT); //Insert
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT); //Insert
				OUT.posCS = UnityObjectToClipPos(IN.posOS);
				return OUT;
			}

			half4 UnlitPassFragment(Varying IN) : SV_Target
			{
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(IN); //Insert
				return half4(0.0f,0.0f,0.0f,0.0f);
			}
			ENDCG
		}
	
	}
}