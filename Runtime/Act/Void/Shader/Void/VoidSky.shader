Shader "Aiferu/URP/LBE/Void/VoidSky"
{
	Properties
	{
		_Add( "Add", Float ) = 0.86
		_Multiply1( "Multiply1", Float ) = 0.003
		_Multiply2( "Multiply2", Float ) = 0.1
	}
	
	SubShader
	{
		LOD 0
		Tags {"RenderType" = "Opaque" "Queue" = "Geometry"}
		Pass
		{
			Name "Unlit"
			Cull Front
			ZTest On
			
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
				float3 posWS : TEXCOORD0;
				UNITY_VERTEX_OUTPUT_STEREO //Insert
			};

			half _Add;
			half _Multiply1;
			half _Multiply2;

			Varying UnlitPassVertex (Attribute IN)
			{
				Varying OUT  = (Varying) 0;
				UNITY_SETUP_INSTANCE_ID(IN); //Insert
				UNITY_INITIALIZE_OUTPUT(Varying, OUT); //Insert
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT); //Insert
				OUT.posCS = UnityObjectToClipPos(IN.posOS);
				OUT.posWS = mul(unity_ObjectToWorld,IN.posOS);
				return OUT;
			}

			half4 UnlitPassFragment(Varying IN) :SV_Target
			{
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(IN); //Insert
				float3 objectWorldPos = unity_ObjectToWorld._m03_m13_m23;
				half distance = IN.posWS.y - objectWorldPos.y;
				distance *= _Multiply1;
				distance = 1-saturate(distance+_Add);
				distance *= _Multiply2;
				return half4(distance,distance,distance,1.0h);
			}
			ENDCG
		}
	}
	
}