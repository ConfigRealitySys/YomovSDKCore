Shader "Aiferu/URP/ColorMask0"
{
	Properties
	{
		
	}

	SubShader
	{
		LOD 0
		
		Tags {"RenderType"="Opaque" "Queue"="Geometry"}

		Cull Back
		
		Pass
		{
			Name "Unlit"
			ColorMask 0
			ZWrite Off
		}
	
	}
}