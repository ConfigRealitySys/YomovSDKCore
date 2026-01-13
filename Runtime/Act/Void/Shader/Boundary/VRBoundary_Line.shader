Shader "Aiferu/URP/LBE/Boundary/VRBoundary_Line"
{
	Properties
	{
		_Alpha( "Alpha", Range( 0, 1 ) ) = 1
		_MainTex( "MainTex", 2D ) = "white" {}
		_Color( "Color", Color ) = ( 1, 1, 1, 0 )
		_EdgeRange( "EdgeRange", Float ) = 1
		_Speed( "Speed", Float ) = 1
	}

	SubShader
	{
		LOD 0
		
		Tags {"RenderType"="Transparent" "Queue"="Transparent"}
		
		AlphaToMask Off
		Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
		ZWrite Off
		ZTest LEqual
		
		CGINCLUDE
		#pragma target 3.0
		#include "UnityCG.cginc"
		ENDCG
		
		Pass
		{
			Name "UnlitFount"
			
			Tags {"LightMode" = "UniversalForward"}
			Cull Back
			
			CGPROGRAM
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
			half4 _Color;
			half _Alpha;
			half _Speed;
			half _EdgeRange;
			

			Varying UnlitPassVertex(Attribute IN)
			{
				Varying Out = (Varying)0;
				UNITY_SETUP_INSTANCE_ID(IN); //Insert
				UNITY_INITIALIZE_OUTPUT(Varying, Out); //Insert
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(Out); //Insert
				Out.posCS = UnityObjectToClipPos(IN.posOS);
				half time = fmod(_Time.y,10.0h);
				half u = IN.uv.x + time * _Speed;
				half v = IN.uv.y * _EdgeRange;
				half2 uv = half2(u*-1.0h,v);
				Out.uv = uv;
				return Out;
			}

			half4 UnlitPassFragment(Varying IN) : SV_Target
			{
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(IN); //Insert
				half4 mainTexBack = tex2Dbias(_MainTex,half4(IN.uv, 0.0h,-2.0h));
				return mainTexBack * _Alpha * step(IN.uv.y,1.0h);
			}
			
			ENDCG

		}
		Pass
		{
			Name "UnlitBack"
			
			Tags {"LightMode" = "SRPDefaultUnlit"}
			Cull Front
			
			CGPROGRAM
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
			half4 _Color;
			half _Alpha;
			half _Speed;
			half _EdgeRange;
			

			Varying UnlitPassVertex(Attribute IN)
			{
				Varying Out = (Varying)0;
				UNITY_SETUP_INSTANCE_ID(IN); //Insert
				UNITY_INITIALIZE_OUTPUT(Varying, Out); //Insert
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(Out); //Insert
				Out.posCS = UnityObjectToClipPos(IN.posOS);
				half time = fmod(_Time.y,10.0h);
				half u = IN.uv.x + time * _Speed;
				half v = IN.uv.y * _EdgeRange;
				half2 uv = half2(u,v);
				Out.uv = uv;
				return Out;
			}

			half4 UnlitPassFragment(Varying IN) : SV_Target
			{
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(IN); //Insert
				half4 mainTexBack = tex2Dbias(_MainTex,half4(IN.uv, 0.0h,-2.0h));
				return mainTexBack * _Alpha * step(IN.uv.y,1.0h);
			}
			
			ENDCG

		}
	}

	SubShader
	{
		LOD 0
		
		Tags {"RenderType"="Transparent" "Queue"="Transparent"}
		
		AlphaToMask Off
		Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
		ZWrite Off
		ZTest LEqual
		
		CGINCLUDE
		#pragma target 3.0
		#include "UnityCG.cginc"
		ENDCG
		
		Pass
		{
			Name "UnlitFount"
			
			//Tags {"LightMode" = "UniversalForward"}
			Cull Back
			
			CGPROGRAM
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
			half4 _Color;
			half _Alpha;
			half _Speed;
			half _EdgeRange;
			

			Varying UnlitPassVertex(Attribute IN)
			{
				Varying Out = (Varying)0;
				UNITY_SETUP_INSTANCE_ID(IN); //Insert
				UNITY_INITIALIZE_OUTPUT(Varying, Out); //Insert
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(Out); //Insert
				Out.posCS = UnityObjectToClipPos(IN.posOS);
				half time = fmod(_Time.y,10.0h);
				half u = IN.uv.x + time * _Speed;
				half v = IN.uv.y * _EdgeRange;
				half2 uv = half2(u * -1.0h,v);
				Out.uv = uv;
				return Out;
			}

			half4 UnlitPassFragment(Varying IN) : SV_Target
			{
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(IN); //Insert
				half4 mainTexBack = tex2Dbias(_MainTex,half4(IN.uv, 0.0h,-2.0h));
				return mainTexBack * _Alpha * step(IN.uv.y,1.0h);
			}
			
			ENDCG

		}
		Pass
		{
			Name "UnlitBack"
			
			//Tags {"LightMode" = "UniversalForward"}
			Cull Front
			
			CGPROGRAM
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
			half4 _Color;
			half _Alpha;
			half _Speed;
			half _EdgeRange;
			

			Varying UnlitPassVertex(Attribute IN)
			{
				Varying Out = (Varying)0;
				UNITY_SETUP_INSTANCE_ID(IN); //Insert
				UNITY_INITIALIZE_OUTPUT(Varying, Out); //Insert
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(Out); //Insert
				Out.posCS = UnityObjectToClipPos(IN.posOS);
				half time = fmod(_Time.y,10.0h);
				half u = IN.uv.x + time * _Speed;
				half v = IN.uv.y * _EdgeRange;
				half2 uv = half2(u,v);
				Out.uv = uv;
				return Out;
			}

			half4 UnlitPassFragment(Varying IN) : SV_Target
			{
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(IN); //Insert
				half4 mainTexBack = tex2Dbias(_MainTex,half4(IN.uv, 0.0h,-2.0h));
				return mainTexBack * _Alpha * step(IN.uv.y,1.0h);
			}
			
			ENDCG

		}
	}
}