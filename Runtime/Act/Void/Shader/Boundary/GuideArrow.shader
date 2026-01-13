Shader "Aiferu/URP/LBE/Boundary/GuideArrow"
{
	Properties
	{
		_MainTex( "MainTex", 2D ) = "white" {}
	}
	SubShader
	{
		LOD 0
		Tags {"RenderType" = "Transparent" "Queue" = "Transparent"}
		Pass
		{
			Name "Unlit"
			ZTest Always
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
			
			CGPROGRAM
			#pragma target 3.0
			#include "UnityCG.cginc"
			#pragma vertex UnlitPassVertex
			#pragma fragment UnlitPassFragment

			struct Attribute
			{
				float4 posOS : POSITION;
				half2 uv : TEXCOORD0;
				UNITY_VERTEX_INPUT_INSTANCE_ID //Insert
			};
			
			struct Varying
			{
				float4 posCS : SV_POSITION;
				half2 uv : TEXCOORD0;
				UNITY_VERTEX_OUTPUT_STEREO //Insert
			};

			sampler2D _MainTex;
			half4 _MainTex_ST;

			Varying UnlitPassVertex(Attribute IN)
			{
				Varying Out = (Varying)0;
				UNITY_SETUP_INSTANCE_ID(IN); //Insert
				UNITY_INITIALIZE_OUTPUT(Varying, Out); //Insert
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(Out); //Insert
				Out.posCS = UnityObjectToClipPos(IN.posOS);
				half time = fmod(_Time.y,10.0h);
				Out.uv = IN.uv*_MainTex_ST.xy + _MainTex_ST.zw*time;
				return Out;
			}

			half4 UnlitPassFragment (Varying IN) : SV_Target
			{
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(IN); //Insert
				half4 mainTex = tex2D(_MainTex,IN.uv);
				return mainTex;
			}
			ENDCG
		}
	}
}