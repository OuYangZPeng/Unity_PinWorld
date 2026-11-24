Shader "Vefects/SH_Vefects_VFX_Stylized_Fire_Radial_01" {
	Properties {
		[HideInInspector] _EmissionColor ("Emission Color", Vector) = (1,1,1,1)
		[Space(33)] [Header(Clevender)] [Space(13)] _ClevendercomLearnVFXNow ("- Clevender.com - Learn VFX Now!", Float) = 777
		[Space(33)] [Header(General)] [Space(13)] _Emissive ("Emissive", Float) = 1
		_OverallUVScale ("Overall UV Scale", Float) = 1
		_OverallSpeed ("Overall Speed", Float) = 1
		_NoisesTileVertical ("Noises Tile Vertical", Float) = 1
		_NoisesTileHorizontal ("Noises Tile Horizontal", Float) = 1
		_EnableRandomRotation ("Enable Random Rotation", Float) = 0
		_Erosion ("Erosion", Float) = 0
		_ErosionSmoothness ("Erosion Smoothness", Float) = 1
		[Space(33)] [Header(Noise)] [Space(13)] _NoisesTexture ("Noises Texture", 2D) = "white" {}
		_Noises01Selector ("Noises 01 Selector", Vector) = (0,1,0,0)
		_Noises01Scale ("Noises 01 Scale", Vector) = (1,1,0,0)
		_Noises01Speed ("Noises 01 Speed", Vector) = (-0.3,0.01,0,0)
		[Space(33)] [Header(Noise Secondary)] [Space(13)] _NoisesTextureSecondary ("Noises Texture Secondary", 2D) = "white" {}
		_Noises02Selector ("Noises 02 Selector", Vector) = (1,0,0,0)
		_Noises02Scale ("Noises 02 Scale", Vector) = (1,1,0,0)
		_Noises02Speed ("Noises 02 Speed", Vector) = (-0.115,0.01,0,0)
		[Space(33)] [Header(Noise Tertiary)] [Space(13)] _NoisesTextureTertiary ("Noises Texture Tertiary", 2D) = "white" {}
		_Noises03Scale ("Noises 03 Scale", Vector) = (1,1,0,0)
		_Noises03Speed ("Noises 03 Speed", Vector) = (-0.2,-0.01,0,0)
		_Noises03DistortIntensity ("Noises 03 Distort Intensity", Float) = 1
		[Space(33)] [Header(Radial Distort Mask)] [Space(13)] _RadialDistortMaskSize ("Radial Distort Mask Size", Float) = 0
		_RadialDistortMaskSharpness ("Radial Distort Mask Sharpness", Float) = 1
		_RadialDistortionMaskEro ("Radial Distortion Mask Ero", Float) = 0
		_RadialDistortionMaskEroSmo ("Radial Distortion Mask Ero Smo", Float) = 0.5
		[Space(33)] [Header(Twist)] [Space(13)] _TwistIntensity ("Twist Intensity", Float) = 0
		_PolarCoordinatesRadialScale ("Polar Coordinates Radial Scale", Float) = 0.5
		_PolarCoordinatesLengthScale ("Polar Coordinates Length Scale", Float) = 1
		_PolarCoordinatesPanSpeed ("Polar Coordinates Pan Speed", Vector) = (0,0,0,0)
		[Space(33)] [Header(Masks)] [Space(13)] _MasksTexture ("Masks Texture", 2D) = "white" {}
		_MaskErosion ("Mask Erosion", Float) = 0.7
		_MaskErosionSmoothness ("Mask Erosion Smoothness", Float) = 0.3
		[Space(33)] [Header(Distortion)] [Space(13)] _DistortionIntensity ("Distortion Intensity", Float) = 1
		[Space(33)] [Header(Camera Depth Fade)] [Space(13)] _CameraDepthFadeLength ("Camera Depth Fade Length", Float) = 0.333
		_CameraDepthFadeOffset ("Camera Depth Fade Offset", Float) = 0
		[Space(33)] [Header(LUT)] [Space(13)] _LUT ("LUT", 2D) = "white" {}
		_LUTOffset ("LUT Offset", Float) = 0
		_LUTSpeed ("LUT Speed", Float) = 0
		_LUTAmplitude ("LUT Amplitude", Float) = 1
		_LUTErosion ("LUT Erosion", Float) = 0
		_LUTErosionSmoothness ("LUT Erosion Smoothness", Float) = 1
		_HueShift ("Hue Shift", Float) = 0
		_Desaturate ("Desaturate", Float) = 0
		[Space(33)] [Header(Depth Fade)] [Space(13)] _DepthFade ("Depth Fade", Float) = 0.1
		[Space(33)] [Header(Fresnel)] [Space(13)] _FresnelIntensity ("Fresnel Intensity", Float) = 1
		_FresnelBias ("Fresnel Bias", Float) = 0
		_FresnelScale ("Fresnel Scale", Float) = 1
		_FresnelPower ("Fresnel Power", Float) = 5
		[Space(33)] [Header(Camera Offset)] [Space(13)] _CameraOffset ("Camera Offset", Float) = 0
		[Space(33)] [Header(AR)] [Space(13)] _Cull ("Cull", Float) = 2
		_Src ("Src", Float) = 5
		_Dst ("Dst", Float) = 10
		_ZWrite ("ZWrite", Float) = 0
		_ZTest ("ZTest", Float) = 2
		_DistortionInversion ("Distortion Inversion", Float) = -1
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
		[ToggleUI] [HideInInspector] _ReceiveShadows ("Receive Shadows", Float) = 1
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType" = "Opaque" }
		LOD 200

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4x4 unity_ObjectToWorld;
			float4x4 unity_MatrixVP;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
			};

			struct Vertex_Stage_Output
			{
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return float4(1.0, 1.0, 1.0, 1.0); // RGBA
			}

			ENDHLSL
		}
	}
	Fallback "Hidden/Shader Graph/FallbackError"
	//CustomEditor "UnityEditor.ShaderGraphUnlitGUI"
}