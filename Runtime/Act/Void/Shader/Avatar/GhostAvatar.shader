// Upgrade NOTE: replaced 'mul(UNITY_MATRIX_MVP,*)' with 'UnityObjectToClipPos(*)'

Shader "Aiferu/URP/Avatar/GhostAvatar"
{
	Properties
	{
		[Header(Noise)][Space(10)]
		_NoiseTex( "NoiseTex", 2D ) = "white" {}
		_NoiseIntensity( "NoiseIntensity", Float ) = 0
		[Header(Star)][Space(10)]
		[NoScaleOffset]_StarTex( "StarTex", 2D ) = "white" {}
		_Star1_TO( "Star1_TO", Vector ) = ( 1, 1, 0, 0 )
		_Star2_TO( "Star2_TO", Vector ) = ( 1, 1, 0, 0 )
		_StarIntensity( "StarIntensity", Float ) = 1
		_StarPower( "StarPower", Float ) = 1
		[HDR] _StarColor( "StarColor", Color ) = ( 1, 1, 1, 1 )
		[Header(Fresnel)][Space(10)]
		_FresnelScale( "FresnelScale", Float ) = 1
		_FresnelPower( "FresnelPower", Float ) = 5
		_BackgroundIntensity( "BackgroundIntensity", Range( 0, 1 ) ) = 0.1
		_BackgroundColor( "BackgroundColor", Color ) = ( 1, 1, 1, 1 )
		_Alpha( "Alpha", Range( 0, 1 ) ) = 1
		[Header(Mask)][Space(10)]
		[NoScaleOffset]_Mask( "Mask", 2D ) = "white" {}
		_LineIntensity( "LineIntensity", Float ) = 1
		_LineColor( "LineColor", Color ) = ( 1, 1, 1, 0 )
	}

	SubShader
	{
		LOD 0
		
		Tags {"RenderType"="Transparent" "Queue"="Transparent"}

		Cull Back
		AlphaToMask Off
		
		CGINCLUDE
		#pragma target 3.0
		ENDCG

		
		Pass
		{
			Name "Unlit"
			Blend One One, One OneMinusSrcAlpha
			ZWrite Off
			ZTest LEqual
			ColorMask RGBA

			CGPROGRAM
			#pragma vertex UnlitPassVertex
			#pragma fragment UnlitPassFragment

			#include "UnityCG.cginc"

			struct Attribute
			{
				float4 posOS : POSITION;
				half3 normal : NORMAL;
				half2 uv : TEXCOORD0;
				UNITY_VERTEX_INPUT_INSTANCE_ID //Insert
			};

			struct Varying
			{
				float4 posCS : SV_POSITION;
				half2 uv : TEXCOORD0;
				half2 uvOS : TEXCOORD1;
				half3 normalWS : TEXCOORD2;
				half3 viewDirWS : TEXCOORD3;
				UNITY_VERTEX_OUTPUT_STEREO //Insert
			};


            sampler2D _NoiseTex;
            half4 _NoiseTex_ST;
            sampler2D _StarTex;
            sampler2D _Mask;

			
            half _NoiseIntensity;
            half4 _Star1_TO;
            half4 _Star2_TO;
            half _StarIntensity;
            half _StarPower;
            half4 _StarColor;
            half _FresnelScale;
            half _FresnelPower;
            half _BackgroundIntensity;
            half4 _BackgroundColor;
            half _Alpha;
            half _LineIntensity;
            half4 _LineColor;;

			Varying UnlitPassVertex(Attribute IN)
			{
				Varying Out = (Varying)0;
				UNITY_SETUP_INSTANCE_ID(IN); //Insert
				UNITY_INITIALIZE_OUTPUT(Varying, Out); //Insert
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(Out); //Insert
				Out.posCS = UnityObjectToClipPos(IN.posOS);
				Out.uv = IN.uv;
				Out.uvOS = IN.posOS.xy;
				Out.normalWS = normalize(UnityObjectToWorldNormal(IN.normal));
				float3 positionWS = mul(unity_ObjectToWorld,IN.posOS);
				Out.viewDirWS = normalize(UnityWorldSpaceViewDir(positionWS));
				return Out;
			}

			half4 UnlitPassFragment(Varying IN) : SV_Target
			{
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(IN); //Insert
				half time = fmod(_Time.y,100.0);
				
				//noise
				half2 noiseUV = IN.uvOS*_NoiseTex_ST.xy+_NoiseTex_ST.zw*time;
				half noiseColor = tex2D(_NoiseTex,noiseUV).r;
				noiseColor *= _NoiseIntensity;

				//star
				half2 star1UV = IN.uv *_Star1_TO.xy + _Star1_TO.zw * time;
				half2 star2UV = IN.uv *_Star2_TO.xy + _Star2_TO.zw;
				half star1Color = tex2Dbias(_StarTex,half4(star1UV,0,-1)).a;
				half star2Color = tex2Dbias(_StarTex,half4(star2UV,0,-1)).a;
				half starColor = star1Color*star2Color*pow(noiseColor,_StarPower)*_StarIntensity;

				//fresnel
				half fresnel = dot(IN.normalWS,IN.viewDirWS);
				fresnel = pow(1-fresnel,_FresnelPower);
				fresnel *= _FresnelScale;
				fresnel += noiseColor+_BackgroundIntensity;

				//Mask
				half mask = tex2D(_Mask,IN.uv).r *_LineIntensity;
				
				
				half4 col = (starColor * _StarColor) + (fresnel *_BackgroundColor)+ (mask * _LineColor);
				col = saturate(col);
				return col*_Alpha;
			}
			ENDCG
		}
	}
}