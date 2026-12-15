Shader "RE/Effects/LightBase"
{
	Properties
	{
		[Enum(UnityEngine.Rendering.CullMode)] _CullMode("[Cull Mode]", Float) = 2
		[HDR]_Color("Color", Color) = (1,1,1,0)
		_MainTex("MainTex", 2D) = "Black" {}
		
		
		[Space(15)]
		[Toggle(_Distortion_ON)] _Distortion_ON("Distortion", Float) = 0
		[NoScaleOffset]_flowMapTex("FlowMap", 2D) = "White" {}
		_DistortionStrength("DistortionStrength", Range( -1 , 1)) = 0
		_loopSpeed("LoopSpeed", Range(0,1)) = 0

		[Space(15)]
		[Toggle(_vertexOffset_ON)] _vertexOffset_ON("VertexOffset", Float) = 0
		_NoiseTex("Noise", 2D) = "White" {}
		_vertexOffsetStrength("VertexOffsetStrength", vector) = (0,0,0,0)
		
		
		[Space(15)]
		_Dissolve("Dissolve", Range( 0 , 1)) = 0
		[IntRange]_UseAlphaChannel("UseAlphaChanncel", Range(0,1)) = 0
		_EdgeWidth("EdgeWidth", Range( 0 , 1)) = 1
		[HDR]_EdgeColor("EdgeColor", Color) = (1,1,1,0)
		[Toggle(_UseWorldPOS_Y)]_UseWorldPOS_Y("UseWorldPos_Y", Float) = 0
		_YFade("PosYDissolve", Range(-0.1,1)) = 0


		
		[Space(15)]
		[Toggle(_LightON)]_Toggle1("Light", Float) = 0
		_lightColAdd("LightColAdd", color) = (1,1,1,1)
		_BackColor("BackColor", color) = (0,0,0,0)
		[IntRange]_halflambert("Halflambert", Range(0,1)) = 0
		
		[Space(15)]
		[Toggle(_FresnelON)]_Toggle2("Fresnel", Float) = 0
		_FresnelCol("FresnelColor", color) = (1,1,1,1)
		_FresnelStr("FresnelStrength", Range(0,5)) = 1
		_FresnelFade("FresnelFade", Range(0,1)) = 0
		[Toggle(_FresnelMaskON)]_Toggle3("FresnelMask", Float) = 0
		_fresnelMask("FresnelMask", 2D) = "Black" {}
		_fresnelMaskFade("Contrast", Range(0,1)) = 0
		_viewVectorOffset("ViewVectorOffset", vector) = (0,0,0,0)
		

	}

	SubShader
	{
		
		Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
		
		Pass
		{
			Cull [_CullMode]
			ZWrite On
			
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


			#pragma shader_feature_local _Distortion_ON
			#pragma shader_feature _LightON
			#pragma shader_feature _FresnelON
			#pragma shader_feature _FresnelMaskON
			#pragma shader_feature _UseWorldPOS_Y
			#pragma shader_feature _vertexOffset_ON
			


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
				float4 customCol : TEXCOORD4;
				float4 normalWS : TEXCOORD5;
				
			};

			CBUFFER_START(UnityPerMaterial)
			float4 _MainTex_ST;
			float4 _flowMapTex_ST;
			float4 _Color;
			float4 _EdgeColor;
			float _DistortionStrength;
			float _loopSpeed;
			float _EdgeWidth;
			float _Dissolve;
			float4 _lightColAdd;
			float _halflambert;
			float4 _BackColor;
			float4 _FresnelCol;
			float _FresnelFade;
			float _FresnelStr;
			vector _viewVectorOffset;
			half _UseAlphaChannel;
			half _YFade;
			half _fresnelMaskFade;
			float4 _fresnelMask_ST;
			float4 _NoiseTex_ST;
			float4 _vertexOffsetStrength;
			CBUFFER_END
			sampler2D _MainTex;
			#ifdef _Distortion_ON
			sampler2D _flowMapTex;
			#endif
			#ifdef _FresnelON
			sampler2D _fresnelMask;
			#endif
			#ifdef _vertexOffset_ON
				sampler2D _NoiseTex;
			#endif


			VertexOutput vert ( VertexInput v )
			{

				VertexOutput o = (VertexOutput)0;
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

				o.uv.xy = v.uv.xy;
				o.vertexCol = v.color;
				
				
				o.uv.zw = v.uv.zw;

				float Time = fmod(_Time.y,1000);

				#ifdef _vertexOffset_ON
					float2 uv_noise = v.uv.xy * _NoiseTex_ST.xy + frac(_NoiseTex_ST.zw * Time);
					float4 noiseTex = tex2Dlod(_NoiseTex,float4(uv_noise,0,0));
					v.vertex.xyz += v.normal * noiseTex.rgb * _vertexOffsetStrength.rgb;
				#endif

				float3 positionWS = TransformObjectToWorld( v.vertex.xyz);
				
				float4 normalWS = mul(GetObjectToWorldMatrix(),float4( v.normal , 0.0 ));
				o.normalWS = normalize(normalWS);

				o.worldPos = normalize(positionWS);
				o.customCol = float4(0,0,0,0);

				

				// #ifdef _UseWorldPOS_Y
				// float invertY = saturate(1 - (positionWS.y - _YFade) - 0.8);
				// positionWS += v.normal;
				// #endif

				#ifdef _FresnelON
					float3 viewDir = ( _WorldSpaceCameraPos.xyz - mul(GetObjectToWorldMatrix(), float4( 0,0,0,1 ) ).xyz );
					float3 viewOffset = normalize(viewDir + _viewVectorOffset.xyz);
					float3 normalOffset = o.normalWS.xyz;

					#ifdef _FresnelMaskON
						float4 uv_fresnelMask = float4((v.uv.xy * _fresnelMask_ST.xy + _fresnelMask_ST.zw * Time),0,0);
						float4 fresnelMaskTex = tex2Dlod(_fresnelMask,uv_fresnelMask);
						normalOffset = normalize(o.normalWS.rgb + fresnelMaskTex.rgb);
						positionWS += normalOffset * fresnelMaskTex.rgb * _viewVectorOffset.w;
					#endif

					float VdotN = saturate(1 - dot(viewOffset,normalOffset));
					float fresnel = (VdotN * 1.2 - (_FresnelFade * v.uv.w)) * _FresnelStr;
					o.customCol.r = saturate(fresnel);
					o.customCol.g = VdotN;
					o.customCol.b = v.customData.x;
				#endif

				float4 positionCS = TransformWorldToHClip( positionWS );

				#ifdef FOG
				o.fogFactor = ComputeFogFactor( positionCS.z );
				#endif
				o.clipPos = positionCS;
				return o;
			}

			half4 frag ( VertexOutput IN  ) : SV_Target
			{

				float2 uv = IN.uv.xy;
				float Time = fmod(_Time.y,1000);

				// UV扭曲 flowmap循环动画
				#ifdef _Distortion_ON
					float2 uv_Noise = uv * _flowMapTex_ST.xy + _flowMapTex_ST.zw * Time;
					float4 noiseTexBase = tex2D( _flowMapTex, uv_Noise);
					
					float4 noiseTex = noiseTexBase * 2 - 1;
					float BaseAnima = Time * _loopSpeed;
					float distortionAnima = frac(BaseAnima);
					float2 uvLayer1 = uv + noiseTex.rg * distortionAnima * _DistortionStrength;

					float2 uv_MainTex = uvLayer1 * _MainTex_ST.xy + _MainTex_ST.zw * Time;
					float4 mainTex = tex2D( _MainTex,uv_MainTex);

					float distortionAnima2 = frac(BaseAnima - 0.5);
					float2 uvLayer2 = uv + noiseTex.rg * distortionAnima2 * _DistortionStrength;
					float2 uv_MainTexLayer2 = uvLayer2 * _MainTex_ST.xy + _MainTex_ST.zw * Time;
					float4 mainTexLayer2 = tex2D( _MainTex,uv_MainTexLayer2);
					float timeInOut = 1 - abs(distortionAnima * 2 - 1);
					mainTex = lerp(mainTexLayer2,mainTex,timeInOut);
				#else
					float2 uv_MainTex = uv * _MainTex_ST.xy + frac(_MainTex_ST.zw * Time);
					float4 mainTex = tex2D( _MainTex,uv_MainTex);
				#endif

				//粒子自定义属性z(x)控制溶解速度 mainTex的alpha通道作为溶解贴图

				float texGray = Luminance(mainTex.rgb);
				float alphaOut = lerp(texGray,mainTex.a,_UseAlphaChannel);
				#ifdef _UseWorldPOS_Y
					float rePosWS = saturate(IN.worldPos.y - _YFade - IN.uv.z);
					alphaOut = lerp(alphaOut, 1 , rePosWS * 2);
					float edgeMask = step(alphaOut, (_EdgeWidth + (_YFade + IN.uv.z + 0.35)));
					clip(alphaOut - (_YFade + 0.5) - IN.uv.z);
				#else
					float edgeMask = step(alphaOut, (_EdgeWidth + IN.uv.z));
					clip(alphaOut - _Dissolve - IN.uv.z);
				#endif
				
				
				float Alpha = 1;
				float3 Color = mainTex.rgb * _Color.rgb;

				#ifdef _LightON
					float LdotN = dot(_MainLightPosition.xyz, IN.normalWS.xyz);
					float halflambert = LdotN * 0.5 + 0.5;
					float lightFinal = lerp(saturate(LdotN),halflambert,_halflambert);
					float3 backCol = (1 - lightFinal) * _BackColor.rgb;
					Color *= lightFinal * _MainLightColor.rgb * _lightColAdd.rgb + backCol;
				#endif

				#ifdef _FresnelON
					float3 FresnelCol = IN.customCol.r * _FresnelCol.rgb;
					#ifdef _FresnelMaskON
						float2 uv_fresnelMask = uv * _fresnelMask_ST.xy + _fresnelMask_ST.zw * Time;
						float4 fresnelMaskTex = tex2D(_fresnelMask,uv_fresnelMask);
						FresnelCol = (IN.customCol.r + saturate(fresnelMaskTex.r * IN.customCol.g * 1.2 - (_fresnelMaskFade * IN.customCol.b))) * _FresnelCol.rgb;
					#endif
					Color += FresnelCol;
				#endif


				Color = lerp(Color, _EdgeColor.rgb, edgeMask);
				

				//Color = edgeMask;

				#ifdef FOG
					Color = MixFog( Color, IN.fogFactor );
				#endif

				return half4( Color, 1 );
			}

			ENDHLSL
		}
	}
}