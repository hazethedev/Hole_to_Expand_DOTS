Shader "Custom/mask1" {

	SubShader{
		
		Tags {"Queue" = "Transparent+10" }

		ColorMask 0
		ZWrite On

		Pass {}
	}
}