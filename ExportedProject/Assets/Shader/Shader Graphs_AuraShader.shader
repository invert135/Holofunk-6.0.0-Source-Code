Shader "Shader Graphs/AuraShader" {
	Properties {
		_Color ("Color", Vector) = (0.773,1,1,1)
		_Color_2 ("Color 2", Vector) = (1,1,1,1)
		_GlowStrength ("GlowStrength", Range(0, 1)) = 0
		_GlowColor ("GlowColor", Vector) = (0,0,0,0)
		_NoiseSpeed ("NoiseSpeed", Float) = 0.1
		_Radius ("Radius", Float) = 15
		_HStep ("HStep", Range(0, 1)) = 0.5
		_VStep ("VStep", Range(0, 1)) = 0.5
		_Resolution ("Resolution", Float) = 800
		_Distortion ("Distortion", Float) = 0.2
		[NoScaleOffset] _Texture2DAsset_4a16139c471746769b31266f868dfef8_Out_0 ("Texture2D", 2D) = "white" {}
		[NoScaleOffset] _Texture2DAsset_ec46fb74d557411798ae1fadc9dedad5_Out_0 ("Texture2D", 2D) = "white" {}
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType"="Opaque" }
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

			float4 _Color;

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return _Color; // RGBA
			}

			ENDHLSL
		}
	}
	Fallback "Hidden/Shader Graph/FallbackError"
	//CustomEditor "UnityEditor.ShaderGraph.GenericShaderGraphMaterialGUI"
}