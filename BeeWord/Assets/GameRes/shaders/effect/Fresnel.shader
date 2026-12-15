Shader "RE/Effects/Fresnel"
{
	Properties
	{
		_MainTex("MainTex", 2D) = "White" {}
		[IntRange]_transparentOn("TransparentOn", Range(0,1)) = 1
        _baseCol("BaseColor", Color) = (0.5,0.5,0.5,0)
		_FresnelCol("FresnelColor", color) = (1,1,1,1)
		_FresnelStr("FresnelStrength", Range(0,5)) = 1
		_FresnelFade("FresnelFade", Range(0,2)) = 1
		_YCounts("YStripe", float) = (0,0,0,0)
		
		[Space(15)]
		[MaterialToggle(_Mask_ON)] _Mask_ON("MaskON", Float) = 0
		[HideIfDisabled(_Mask_ON)]_maskTex("MaskTexure", 2D) = "white" {}
		[IntRange]_invert("Invert", Range(0,1)) = 0
		[IntRange]_UseAlphaChannel("UseAlphaChannel", Range(0,1)) = 0
        _contrast("Contrast", Range(0,1)) = 0
        _normalOffset("NormalOffset",Range(0,10)) = 0.2
        _vertexAnima("VertexAnimation",Vector) = (0,0,0,0)
		[IntRange]_UseParticleData("UseParticleData", Range(0,1)) = 0
		
		[Space(15)]
		[Toggle(_CubeMap_ON)]_CubeMap_ON("CubeMapON", float) = 0
		[NoScaleOffset]_cubeMap("CubeMap", cube) = "_skybox" {}
		_reflectStr("ReflectStrength", Range(0,1)) = 1
		_reflectsDirection("ReflectsDirection", vector) = (0,0,0,0)
		
		

	}

	SubShader
	{
		
		Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
		
		Pass
		{
			Cull back
			Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
			ZWrite Off
			
			Name "Forward"
			Tags { "LightMode"="UniversalForward" }
			
			HLSLPROGRAM

			#pragma prefer_hlslcc gles
			#pragma exclude_renderers d3d11_9x

			#pragma vertex vert
			#pragma fragment frag

			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
			#include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"


			#pragma shader_feature _Mask_ON
			#pragma shader_feature _CubeMap_ON


			struct VertexInput
			{
				float4 vertex : POSITION;
				float3 normal : NORMAL;
				float4 uv : TEXCOORD0;
				float4 color : COLOR;
				float4 customData : TEXCOORD1;
			};

			struct VertexOutput
			{
				float4 clipPos : SV_POSITION;
				float3 worldPos : TEXCOORD0;
				float4 uv : TEXCOORD1;
				float4 vertexCol : TEXCOORD2;
				#ifdef FOG
				float fogFactor : TEXCOORD3;
				#endif
				float4 normalWS : TEXCOORD4;
                float3 viewDir : TEXCOORD5;
				float3 reflect : TEXCOORD6;
				
			};

			CBUFFER_START(UnityPerMaterial)
			float4 _MainTex_ST;
			float4 _baseCol;
			float4 _FresnelCol;
			half _FresnelFade;
			half _FresnelStr;
			float4 _maskTex_ST;
            half _contrast;
            vector _vertexAnima;
            half _normalOffset;
			half _reflectStr;
			half _invert;
			vector _reflectsDirection;
			half4 _YCounts;
			half _UseAlphaChannel;
			int _UseParticleData;
			int _transparentOn;
			CBUFFER_END
			sampler2D _MainTex;
			#ifdef _Mask_ON
			sampler2D _maskTex;
			#endif
			#ifdef _CubeMap_ON
			samplerCUBE _cubeMap;
			#endif


			VertexOutput vert ( VertexInput v )
			{

				VertexOutput o = (VertexOutput)0;
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

				o.uv = v.uv;
				o.uv.zw = lerp(float2(0,0), v.uv.zw, _UseParticleData);
				o.vertexCol = v.color;
				float Time = fmod(_Time.y,1000);
				float4 normalWS = mul(GetObjectToWorldMatrix(),float4( v.normal , 0.0 ));

				// 粒子自定义属性w(y)控制顶点动画幅度
				
                #ifdef _Mask_ON
					float2 uv_Noise = v.uv.xy * _maskTex_ST.xy + frac(_maskTex_ST.zw * Time + 0.0001);
					float4 noiseTexBase = tex2Dlod( _maskTex, float4(uv_Noise,0,0));
					noiseTexBase = lerp(noiseTexBase,(1 - noiseTexBase),_invert);
					float reNoiseTexBase = lerp(noiseTexBase.r,noiseTexBase.a,_UseAlphaChannel);
					float4 NoiseTexFinal = reNoiseTexBase;
					v.vertex.xyz += v.normal * NoiseTexFinal.rgb * (_vertexAnima.xyz + float3(o.uv.w, o.uv.w, o.uv.w));
					normalWS = normalize(normalWS + (NoiseTexFinal * 2 - 0.5) * _vertexAnima * _normalOffset);
                #endif

				o.normalWS = normalize(normalWS);


                float3 positionWS = TransformObjectToWorld( v.vertex.xyz);
				float4 positionCS = TransformWorldToHClip( positionWS);

				float3 viewDir = ( _WorldSpaceCameraPos.xyz - positionWS );
                o.viewDir = normalize(viewDir);

				#ifdef _CubeMap_ON
					o.reflect =  reflect (-o.viewDir, normalize(normalWS.rgb));
					o.reflect += _reflectsDirection.rgb;
				#else
					o.reflect = 0;
				#endif

                o.worldPos.xyz = positionWS;

				#ifdef FOG
				o.fogFactor = ComputeFogFactor( positionCS.z );
				#endif
				o.clipPos = positionCS;
				return o;
			}

			half4 frag ( VertexOutput IN  ) : SV_Target
			{

				float3 WorldPosition = IN.worldPos.xyz;

				float2 uv = IN.uv.xy;
				float Time = fmod(_Time.y,1000);
				
				float VdotN = dot(IN.viewDir,IN.normalWS.rgb);

				// 条纹 _YStripe  x控制条纹数量，y控制条纹渐变衰减， z控制强度，w控制动画速度
				float yCounts = saturate(sin(WorldPosition.y * _YCounts.x + Time * _YCounts.w)) * 0.5 + 0.5;
				float yStripeCol = saturate(yCounts * 1.1 - _YCounts.y) * _YCounts.z;
				float fresnel = (saturate(1 - VdotN));
				float fresnelFinal = saturate((fresnel * 1.2 - _FresnelFade) * _FresnelStr);
				float Alpha = lerp(1,fresnelFinal,_transparentOn) + yStripeCol * fresnel;

				// 粒子自定义属性z(x)值控制fresnel范围

				#ifdef _Mask_ON
					float2 uv_Noise = uv * _maskTex_ST.xy + frac(_maskTex_ST.zw * Time);
					float4 noiseTexBase = tex2D( _maskTex, uv_Noise);
					noiseTexBase = lerp(noiseTexBase, (1 - noiseTexBase), _invert);
					float reNoiseTexBase = lerp(noiseTexBase.r,noiseTexBase.a,_UseAlphaChannel);
					float maskOut = saturate(((1 - VdotN) * reNoiseTexBase * 2 - _contrast));
					Alpha *= maskOut;
				#endif

				float2 uv_mainTex = uv * _MainTex_ST.xy + frac(_MainTex_ST.zw * Time);
				float4 mainTex = tex2D(_MainTex,uv_mainTex); 

				float3 Color = IN.vertexCol.rgb * mainTex.rgb;
                

				#ifdef _CubeMap_ON
					// float3 reflect =  reflect (-IN.viewDir, IN.normalWS.rgb);
					// reflect += _reflectsDirection.rgb;
					float3 reflect = IN.reflect;
					float4 cubemap = texCUBE(_cubeMap,reflect);
					Color = lerp(Color,cubemap.rgb,_reflectStr);
					Alpha = lerp(Alpha,1,saturate(_reflectStr * saturate((1-VdotN) * 2)));
				#endif

				Color += (fresnel * _FresnelStr + yStripeCol) * lerp(_baseCol.rgb, _FresnelCol.rgb, fresnelFinal);
                Alpha *= IN.vertexCol.a;
				

				#ifdef FOG
					Color = MixFog( Color, IN.fogFactor );
				#endif

				return half4( Color, Alpha );
			}

			ENDHLSL
		}
	}
}