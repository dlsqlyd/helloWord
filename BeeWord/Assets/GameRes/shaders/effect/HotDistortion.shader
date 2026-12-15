Shader "RE/Effects/HotDistortion"
{
	Properties
	{
		[Enum(UnityEngine.Rendering.CullMode)] _CullMode("[Cull Mode]", Float) = 2
		_dirtortionTex("DistortionTexure", 2D) = "white" {}
		_maskTex("MaskTexure", 2D) = "white" {}
		[IntRange]_UseAlphaChannel("UseAlphaChannel", Range(0,1)) = 0
		_DirtortionStrength("DirtortionStrength", Range( 0 , 1)) = 1
		[IntRange]_UseParticleData("UseParticleData", Range(0,1)) = 0
		[Toggle(_fllowMap)]_fllowMap("FlowMap",float) = 0
		[HideInInspector] _texcoord( "", 2D ) = "white" {}

	}

	SubShader
	{
		
		Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
		
		Cull [_CullMode]
		//AlphaToMask Off
		
		Pass
		{
			
			Name "Forward"
			Tags { "LightMode"="Grab" }
			
			Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
			ZWrite Off
			// AlphaToMask Off
			// ZTest LEqual
			// Offset 0 , 0
			// ColorMask RGBA
			

			HLSLPROGRAM

			#define REQUIRE_OPAQUE_TEXTURE 1

			#pragma vertex vert
			#pragma fragment frag
			#pragma shader_feature_local _fllowMap

			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ShaderGraphFunctions.hlsl"
			

			struct VertexInput
			{
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float4 uv : TEXCOORD0;
				float4 color : COLOR;
				float4 particleData : TEXCOORD1;
			};

			struct VertexOutput
			{
				float4 clipPos : SV_POSITION;
				float4 uv : TEXCOORD0;
				float4 vertexCol : TEXCOORD1;
				float4 screenPos : TEXCOORD2;
				float4 particleCustom : TEXCOORD3;
				
			};

			CBUFFER_START(UnityPerMaterial)
			float4 _dirtortionTex_ST;
			float4 _maskTex_ST;
			float _DirtortionStrength;
			int _UseAlphaChannel;
			int _UseParticleData;
			CBUFFER_END
			sampler2D _dirtortionTex;
			sampler2D _maskTex;
			sampler2D _AfterPostProcessTexture;
			
			VertexOutput vert ( VertexInput v )
			{
				VertexOutput o = (VertexOutput)0;
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

				float4 clipPos = TransformObjectToHClip((v.vertex).xyz);
				o.screenPos = ComputeScreenPos(clipPos);
				
				o.uv.xy = v.uv.xy + v.uv.zw;
				o.uv.zw = v.uv.zw;
				o.particleCustom.x = lerp(0,v.particleData.x,_UseParticleData);

				o.vertexCol = v.color;

				float3 positionWS = TransformObjectToWorld( v.vertex.xyz );
				float4 positionCS = TransformWorldToHClip( positionWS );


				o.clipPos = positionCS;
				return o;
			}

			half4 frag ( VertexOutput IN  ) : SV_Target
			{

				float Time = fmod(_Time.y,1000);
                float2 uv_noise = IN.uv.xy * _dirtortionTex_ST.xy + _dirtortionTex_ST.zw * Time;
				float4 noiseTex = tex2D(_dirtortionTex,uv_noise);
				float2 uv_mask = IN.uv.xy * _maskTex_ST.xy + _maskTex_ST.zw * Time;
				float4 maskTex = tex2D(_maskTex,uv_mask);
				#ifdef _fllowMap
					float4 reNoiseTex = noiseTex * 2 - 1;
				#else
					float4 AChannel = lerp(noiseTex.r,noiseTex.a,_UseAlphaChannel);
					float4 reNoiseTex  = AChannel;
				#endif

				float4 screenPos = IN.screenPos;
				float4 screenNormal = screenPos / screenPos.w;

				//可以使用粒子系统自定义数据Y值做曲线控制扭曲强度
				float2 uv_screen = (float4( ( IN.uv.xy * ( reNoiseTex * (_DirtortionStrength + IN.particleCustom.x) * 0.1 ).rg ), 0.0 , 0.0 ) + screenNormal ).xy;
				//float4 screenCol = float4( SHADERGRAPH_SAMPLE_SCENE_COLOR( uv_screen ), 1.0 );
				float4 screenCol = tex2D(_AfterPostProcessTexture,uv_screen);
				
				float3 Color = screenCol.rgb;
				float Alpha = IN.vertexCol.a * maskTex.r;


				return half4( Color, Alpha );
			}
			ENDHLSL
		}	
	}
}
