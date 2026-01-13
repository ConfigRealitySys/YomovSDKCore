Shader "Aiferu/URP/LBE/Boundary/Boundary_UV"
{
	Properties
	{
		_InnerHandOuterRadius( "InnerHandOuterRadius", Range( -2, 10 ) ) = 1
		_InnerHandInnerRadius( "InnerHandInnerRadius", Range( 0.01, 10 ) ) = 0
		_InnerHeadOuterRadius( "InnerHeadOuterRadius", Range( -2, 10 ) ) = 1
		_InnerHeadInnerRadius( "InnerHeadInnerRadius", Range( 0.01, 10 ) ) = 0
		_GridTex( "GridTex", 2D ) = "white" {}
		_DiamondTex( "DiamondTex", 2D ) = "black" {}
		[HDR] _Color( "Color", Color ) = ( 1, 1, 1 )
		_Alpha( "Alpha", Range( 0, 1 ) ) = 1
	}
	
	SubShader
	{
		LOD 0
		Tags {"RenderType" = "Transparent" "Queue" = "Transparent"}
		
		Pass
		{
			Name "Unlit"
			ZWrite Off
			ZTest Always
			Blend SrcAlpha OneMinusSrcAlpha
			Cull Off
			
			CGPROGRAM
			#pragma target 3.0
			#include "UnityCG.cginc"
			#pragma vertex UnlitPassVertex
			#pragma fragment UnlitPassFragment

			struct Attribute
			{
				float4 posOS : POSITION;
				float2 uv : TEXCOORD0;
				UNITY_VERTEX_INPUT_INSTANCE_ID //Insert
			};

			struct Varying
			{
				float4 posCS : SV_POSITION;
				float2 uv : TEXCOORD0;
				float3 posWS : TEXCOORD1;
				UNITY_VERTEX_OUTPUT_STEREO //Insert
 			};

			float VRBF_RoundFadeMask (float3 positionWS, float3 targePointWS,float outerRadius,float innerRadius)
			{
				float outPut = distance(targePointWS,positionWS);
				outPut -= outerRadius;
				outPut = saturate(outPut);
				outPut = pow(outPut,innerRadius);
				outPut = saturate(outPut);
				return outPut;
			}

			float3 _VRBoundaryRHandTargetPosition;
			float3 _VRBoundaryLHandTargetPosition;
			float3 _VRBoundaryHeadTargetPosition;

			half _InnerHandOuterRadius;
			half _InnerHandInnerRadius;
			half _InnerHeadOuterRadius;
			half _InnerHeadInnerRadius;
			sampler2D _GridTex;
			half4 _GridTex_ST;
			sampler2D _DiamondTex;
			half4 _DiamondTex_ST;
			half4 _Color;
			half _Alpha;
			

			Varying UnlitPassVertex(Attribute IN)
			{
				Varying OUT = (Varying)0;
				UNITY_SETUP_INSTANCE_ID(IN); //Insert
				UNITY_INITIALIZE_OUTPUT(Varying, OUT); //Insert
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT); //Insert
				OUT.posCS = UnityObjectToClipPos(IN.posOS);
				OUT.posWS = mul(unity_ObjectToWorld,IN.posOS);
				OUT.uv = IN.uv;
				return OUT;
			}

			half4 UnlitPassFragment(Varying IN) : SV_Target
			{
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(IN); //Insert
				float lHandMask = VRBF_RoundFadeMask(IN.posWS,_VRBoundaryLHandTargetPosition,_InnerHandOuterRadius,_InnerHandInnerRadius);
				float rHandMask = VRBF_RoundFadeMask(IN.posWS,_VRBoundaryLHandTargetPosition,_InnerHandOuterRadius,_InnerHandInnerRadius);
				float headMask = VRBF_RoundFadeMask(IN.posWS,_VRBoundaryLHandTargetPosition,_InnerHeadOuterRadius,_InnerHeadInnerRadius);
				float mask =1-(lHandMask+rHandMask+headMask-2.0h);
				float2 diamondTexUV = IN.uv*_DiamondTex_ST.xy + _DiamondTex_ST.zw + mask;
				float2 gridTexUV = IN.uv * _GridTex_ST.xy + _GridTex_ST.zw;

				half diamondTex = tex2D(_DiamondTex,diamondTexUV).r;
				half gridTex = tex2D(_GridTex,gridTexUV).r;

				half alpha = (diamondTex + gridTex) * _Alpha;

				half3 col = alpha * _Color.rgb;
				
				return half4 (col,alpha);
			}
			
			ENDCG
			
		}
	}
	
}