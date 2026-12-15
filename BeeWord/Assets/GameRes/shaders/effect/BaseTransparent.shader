Shader "DH/Effects/BaseTransparent"
{
	Properties
	{
        [Enum(UnityEngine.Rendering.CullMode)] _CullMode("剔除模式", Float) = 2
		[Enum(UnityEngine.Rendering.BlendMode)]_Src("Src混合模式",Float) = 5
		[Enum(UnityEngine.Rendering.BlendMode)]_Dst("Dst混合模式",Float) = 10
		[Enum(UnityEngine.Rendering.CompareFunction)]_Ztest("[ZTest]",Range(0,7)) = 4 
		[Enum(Off,0,On,1)]_ZWriteMode("深度开关",float) = 0

		[Toggle]_UseParticleData("使用粒子属性", Float) = 0
		[Toggle]_AddON("打开叠加--混合模式为叠加时勾选", Float) = 0

		//[Toggle]_UseCircleSampler("使用圆形采样", Float) = 0
		//[Toggle]_CircleSamplerDir("圆形采样方向", Float) = 0
		//[Toggle]_SwitchUV("交换UV", Float) = 0

		_MainTex("主贴图", 2D) = "white" {}
		[Toggle]_UseAlpha("使用Alpha通道", Float) = 0
		//[Toggle]_InvertMainTex("反相主贴图颜色", Float) = 0
		[Toggle]_UseMainTexColor("使用主贴图颜色", Float) = 0
		_MainTexTransparent("主贴图透明", Range( 0 , 1)) = 1
		_VertexTransparent("顶点色透明", Range( 0 , 1)) = 1
		
		[HDR]_LightColor("亮色", Color) = (1,1,1,0)
		_MidColor("中间色", Color) = (1,1,1,1)
		_BackColor("暗色", Color) = (1,1,1,0)
		[Toggle]_controlLightCol("粒子属性控制亮色范围", Float) = 0
		//_LightValue("亮部颜色溢值", Range(1,10)) = 1
		_LightColorRange("亮色范围", Range( 0 , 0.999)) = 0.5
		
		_MidColorRange("中间色范围", Range( 0 , 1)) = 0.5
		_ColorFade("颜色软边", Range( 0 , 1)) = 1
		_VRampColor("V向渐变色", Color) = (0,0,0,0)
		[Toggle]_URamp("U向渐变", Float) = 0
		_RampRange("渐变叠加范围", Range( 0 , 10)) = 1
		[Toggle]_RampAdd("渐变叠加", Float) = 0
		[Toggle]_VInvert("V向渐变反相", Float) = 0
		_MainMaskAnima("主贴图遮罩贴图动画", Vector) = (0,0,0,0)

        [Space(10)]
        [Toggle(_MaskON)]_MaskON("打开遮罩",Float) = 0
		_MaskTex("遮罩贴图", 2D) = "white" {}
		_MaskRange("遮罩范围", Range( 0 , 1)) = 0
		_MaskFade("遮罩软边", Range( 0 , 1)) = 1
		[Toggle]_UseMaskAlpha("使用遮罩Alpha通道", Float) = 0
		[Toggle]_InvertMask("反相遮罩", Float) = 0

        [Space(20)]
        [Toggle(_DistorationON)]_DistorationON("打开扭曲",Float) = 0
		_DistorationTex("扭曲贴图", 2D) = "black" {}
		[Toggle]_UseFlowMap("使用FlowMap", Float) = 0
		[Toggle]_UseDistorAlpah("使用扭曲贴图Alpha", Float) = 0
		_distorDir("扭曲方向", Vector) = (1,1,0,0)
		_DistorStr("扭曲强度", Range( 0 , 1)) = 0
		_DistorDissolveAnima("扭曲溶解贴图动画", Vector) = (0,0,0,0)

        [Space(10)]
        [Toggle(_DissovleON)]_DissovleON("打开溶解",Float) = 0
		_DissovleTex("溶解贴图", 2D) = "white" {}
		[Toggle]_InvertDissolve("反相溶解贴图", Float) = 0
		[Toggle]_UseDissolveAlpha("使用溶解贴图Alpha", Float) = 0
		_DissolveStr("溶解强度", Range( 0 , 1)) = 0
		_DissolveSoft("软边溶解", Range( 0 , 1)) = 0
		_DissolveEdgeWidth("溶解边宽度", Range( 0 , 1)) = 0
		[HDR]_DissolveEdgeColor("溶解边颜色", Color) = (1,1,1,0)
		[Toggle]_DissovleControlON("打开溶解程度控制", Float) = 0
		_DissovleControlRange("溶解程度范围控制", Range(0,1)) = 0
		_DissovleControlFade("溶解程度范围软边", Range(0,1)) = 1
		[Toggle]_DissovleControlDirSwicth("溶解程度控制方向切换", Float) = 0


        [Space(20)]
        [Toggle(_VertexAnimaON)]_VertexAnimaON("打开顶点动画",Float) = 0
		[Toggle]_UseMainTexOffsetVertex("使用主贴图作为顶点偏移贴图", Float) = 0
		[Toggle]_UseTangentDir("使用切线作为偏移方向", Float) = 1
		_VertexAnimaTex("顶点动画贴图", 2D) = "white" {}
		_VertexOffsetStr("顶点偏移强度", Range( -2 , 1)) = 0
		_VertexAlphaControl("顶点Alpha控制顶点偏移强度", Range(0,1)) = 1
		_VetexTexAnima("顶点贴图动画", Vector) = (0,0,0,0)

        [Space(20)]
        [Toggle(_FresnelON)]_FresnelON("打开菲涅尔",Float) = 0
		_FresnelRange("菲涅尔范围", Range( 0 , 0.999)) = 0
		_FresnelFade("菲涅尔软边", Range( 0 , 1)) = 1
		_FresnelColor("菲涅尔颜色", Color) = (1,1,1,1)
		[Toggle]_FresnelBlendAlpha("菲涅尔混合透明", Float) = 1
		_FresnelDir("菲涅尔方向", Vector) = (0,1,1,0)
		
		[Space(20)]
		[Toggle(_ConvertY2ZON)]_ConvertY2ZON("打开y轴转化z深度功能",Float) = 0
		_Y2zOffset("y轴转化z深度偏移",Float) = 0
		
	}

	SubShader
	{

		Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" "PreviewType" = "Plane"}

		Cull [_CullMode]
		AlphaToMask Off

		Pass
		{
			
			Name "Universal2D"
			Tags { "LightMode"="Universal2D" }
			
			Blend [_Src] [_Dst]
			ZWrite [_ZWriteMode]
			//ZWrite Off
			ZTest [_Ztest]
			

			HLSLPROGRAM


			#pragma vertex vert
			#pragma fragment frag
            #pragma shader_feature _MaskON 
			#pragma shader_feature _DistorationON 
			#pragma shader_feature _DissovleON 
			#pragma shader_feature _VertexAnimaON 
			#pragma shader_feature _FresnelON
			#pragma shader_feature _ConvertY2ZON

			#pragma target 2.5

			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
			//#include "../dh_cameraInput.hlsl"


			struct VertexInput
			{
				half4 vertex : POSITION;
				half3 normal : NORMAL;
				half4 uv : TEXCOORD0;
                half4 tangent : TANGENT;
				half4 color : COLOR;
				half4 particleData1 : TEXCOORD1;
				half4 particleData2 : TEXCOORD2;
				
			};

			struct VertexOutput
			{
				half4 clipPos : SV_POSITION;
				half3 worldPos : TEXCOORD0;
				half4 uv : TEXCOORD1;
				half4 particleData1 : TEXCOORD2;
				half4 particleData2 : TEXCOORD3;
				half4 color : COLOR;
				half4 normalWS : TEXCOORD4;
				half4 mainUVDistorUV : TEXCOORD5;
			};

			CBUFFER_START(UnityPerMaterial)
			
			half4 _VertexAnimaTex_ST;
			half4 _FresnelColor;
			half4 _DissovleTex_ST;
			half4 _MaskTex_ST;
			half4 _VRampColor;
			half4 _LightColor;
			half4 _MidColor;
			half4 _BackColor;
			half4 _MainMaskAnima;
			half4 _DissolveEdgeColor;
			half4 _MainTex_ST;
			half4 _VetexTexAnima;
			half4 _DistorDissolveAnima;
			half4 _DistorationTex_ST;
			half4 _distorDir;
			half _MainTexTransparent;
			half _VertexTransparent;
			half _MaskRange;
			half _MaskFade;
			int _UseMaskAlpha;
			int _InvertMask;
			half _DissolveStr;
			half _DissolveSoft;
			int _InvertDissolve;
			half _UseDissolveAlpha;
			half _DissolveEdgeWidth;
			half _DissovleControlRange;
			half _DissovleControlFade;
			int _DissovleControlDirSwicth;
			int _DissovleControlON;
			half _FresnelRange;
			half _FresnelFade;
			int _RampAdd;
			half _UseMainTexOffsetVertex;
			int _UseParticleData;
			half _RampRange;
			half _UseMainTexColor;
			half _UseDistorAlpah;
			int _AddON;
			int _URamp;
			half _ZTest;
			half _Dst;
			half _Src;
			half _ColorFade;
			half _MidColorRange;
			half _LightColorRange;
			half _UseFlowMap;
			half _DistorStr;
			half _UseTangentDir;
			half _VertexOffsetStr;
			half _VertexAlphaControl;
			int _VInvert;
			int _UseAlpha;
			int _UseCircleSampler;
			int _CircleSamplerDir;
			//int _InvertMainTex;
			//int _SwitchUV;
			//half _LightValue;
			int _controlLightCol;
			int _FresnelBlendAlpha;
			half4 _FresnelDir;
			half _Y2zOffset;
			CBUFFER_END

			sampler2D _VertexAnimaTex;
			sampler2D _MainTex;
			sampler2D _DistorationTex;
			sampler2D _MaskTex;
			sampler2D _DissovleTex;


			VertexOutput vert ( VertexInput v )
			{
				VertexOutput o = (VertexOutput)0;
                
                half Time = fmod(_TimeParameters.x, 1000.0 );
				half2 reUV = v.uv.xy * 2 - 1;
				
				half circleY = dot(reUV,reUV);
				half circleX = ( atan2( v.uv.x , v.uv.y ) / TWO_PI ) + 0.5;

				half2 circleSampler = lerp(half2(circleX,circleY),half2(circleY,circleX),_CircleSamplerDir);
				//v.uv.xy = lerp(v.uv.xy,circleSampler,_UseCircleSampler>0.5);

                half2 distorUVOutput = v.uv.xy;
				half2 distorationUV = v.uv.xy;
                #ifdef _DistorationON
                    half2 uv_DistorationTex = v.uv.xy * _DistorationTex_ST.xy + _DistorationTex_ST.zw;
                    half4 distorDissolveAnima = ( _DistorDissolveAnima * Time );
                    half2 distorTexXOffset = (half2(v.particleData1.w , 0.0));
                    half2 distorTexYOffset = (half2(0.0 , v.particleData1.w));
                    half2 distorTexXYSwitch = lerp( distorTexXOffset , distorTexYOffset , v.particleData1.z > 1.0);
                    half2 distorTexXYOffsetOutput = lerp( distorTexXYSwitch , v.particleData1.w , v.particleData1.z > 2.0);
                    distorationUV = uv_DistorationTex + lerp(distorDissolveAnima.xy, distorTexXYOffsetOutput, _UseParticleData);
					distorationUV *= _distorDir.xy;
					half4 distorationCol = tex2Dlod( _DistorationTex, half4( distorationUV, 0, 0.0) );
                    half distorationGray = lerp( distorationCol.r , distorationCol.a , _UseDistorAlpah);
                    distorationGray = distorationGray * 2.0 - 1.0;
                    half2 distorationXYdir = (half2(distorationCol.r , distorationCol.g));
                    half2 distorationOutput = lerp( distorationGray , distorationXYdir , _UseFlowMap);
                    half distorStrParticleData = clamp( frac( v.particleData1.z ) , 0.001 , 0.999 ) * 2.0;
                    half distorStrSwitch = lerp( _DistorStr , distorStrParticleData , _UseParticleData);
                    distorUVOutput = ( distorationOutput * distorStrSwitch );
                #endif

                
				half2 uv_MainTex = v.uv.xy * _MainTex_ST.xy + _MainTex_ST.zw;
				half4 mainMaskAnima = ( Time * _MainMaskAnima );
				half2 lerpResult77 = lerp( mainMaskAnima.xy , v.uv.zw , _UseParticleData);
				uv_MainTex += lerpResult77;

				//顶点动画
				#ifdef _VertexAnimaON
					half4 mainTex = tex2Dlod( _MainTex, half4( ( distorUVOutput + uv_MainTex), 0, 0.0) );
					half2 uv_VertexAnimaTex = v.uv.xy * _VertexAnimaTex_ST.xy + _VertexAnimaTex_ST.zw;
					half4 vetexAnimaTex = tex2Dlod( _VertexAnimaTex, half4( ( uv_VertexAnimaTex + (_VetexTexAnima).xy * Time ), 0, 0.0) );
					half mainVertexTexSwitch = lerp( vetexAnimaTex.r , mainTex.r , _UseMainTexOffsetVertex);
					half vertexAnimaStr = lerp( _VertexOffsetStr , v.particleData1.x , _UseParticleData) * lerp(1,v.color.a, _VertexAlphaControl);
					half3 NswitchT = lerp( v.normal , v.tangent.xyz , _UseTangentDir);
					v.vertex.xyz += ( ( mainVertexTexSwitch * vertexAnimaStr ) * NswitchT );
				#endif

				half3 normalWS = TransformObjectToWorldNormal(v.normal);
				o.normalWS.xyz = normalize(normalWS);
				
				o.uv = v.uv;
				//o.uv.xy = lerp(o.uv.xy,float2(o.uv.y,o.uv.x),_SwitchUV);
				o.particleData1 = v.particleData1;
				o.particleData2.xy = v.particleData2.xy;
				o.color = v.color;
				o.color.a = lerp(1,v.color.a,_VertexTransparent);
				
				//setting value to unused interpolator channels and avoid initialization warnings
				o.particleData2.z = Time;
                o.particleData2.w = 0;
				o.normalWS.w = 0;
				o.mainUVDistorUV = half4(uv_MainTex,distorationUV);
				
				half3 positionWS = TransformObjectToWorld( v.vertex.xyz );

				//#ifdef _ConvertY2ZON
				//half down = dh_CameraRangeInYZ.x;
                //half up = dh_CameraRangeInYZ.y;
                //half near = dh_CameraRangeInYZ.z;
                //half far = dh_CameraRangeInYZ.w;
				//float3 viewPos = TransformWorldToView(positionWS);
				//float4x4 o2m = GetObjectToWorldMatrix();
                //float3 viewOffset = TransformWorldToView(o2m[1].www);
				//half viewOffsetY = viewOffset.y + _Y2zOffset;
                //viewPos.z = viewPos.z + max(viewOffsetY - down, 0)/(up - down) * (far - near) + near;
				//half4 positionCS = TransformWViewToHClip(viewPos);
				//positionWS = TransformViewToWorld(viewPos);
				//#else
				
				half4 positionCS = TransformWorldToHClip( positionWS );
				o.worldPos = positionWS;

				//#endif
				
				
				o.clipPos = positionCS;

				return o;
			}
			
			half4 frag ( VertexOutput IN  ) : SV_Target
			{
				half3 WorldPosition = IN.worldPos;
                half Time = IN.particleData2.z;
                //扭曲贴图

                half4 distorDissolveAnima = ( _DistorDissolveAnima * Time );
                half2 distorUVOutput = 0;
                #ifdef _DistorationON
                    half4 distorationCol = tex2D( _DistorationTex, IN.mainUVDistorUV.zw );
                    half distorationGray = lerp( distorationCol.r , distorationCol.a , _UseDistorAlpah);
                    distorationGray = distorationGray * 2.0 - 1.0;
                    half2 distorationXYdir = (half2(distorationCol.r , distorationCol.g));
                    half2 distorationOutput = lerp( distorationGray , distorationXYdir , _UseFlowMap);
                    half distorStrParticleData = clamp( frac( IN.particleData1.z ) , 0.001 , 0.999 );
                    half particleDataB145 = ( distorStrParticleData * 2.0 );
                    half distorStrSwitch = lerp( _DistorStr , particleDataB145 , _UseParticleData);
                    distorUVOutput = ( distorationOutput * distorStrSwitch );
                #endif

                //主纹理
				half4 mainMaskAnima = ( Time * _MainMaskAnima );
				half4 mainTex = tex2D( _MainTex, ( distorUVOutput + IN.mainUVDistorUV.xy) );
				half mainTexGray = lerp( mainTex.r , mainTex.a , _UseAlpha);
				//mainTexGray = lerp(mainTexGray,1-mainTexGray,_InvertMainTex);
				_LightColorRange = lerp(_LightColorRange , saturate(IN.particleData1.y), _UseParticleData * _controlLightCol);
				half midColRange = ( _LightColorRange - _MidColorRange );
				midColRange = smoothstep( midColRange , saturate( ( midColRange + _ColorFade) ) , mainTexGray);
				half4 midBackCol = lerp( _BackColor , _MidColor , midColRange);
				half mainTexGrayPSet = lerp( 0.0 , IN.particleData1.y , _UseParticleData * (1-_controlLightCol));
				half lightColRange = smoothstep( _LightColorRange , saturate( ( _LightColorRange + _ColorFade ) ) , saturate( ( mainTexGrayPSet + mainTexGray ) ));
				half4 customMainCol = lerp( midBackCol , _LightColor, lightColRange);
				half4 mainCol = lerp( customMainCol , mainTex , _UseMainTexColor);

				//UV V方向渐变
				half vRamp = saturate( pow( saturate(lerp(IN.uv.y, IN.uv.x, _URamp)) , _RampRange ) );
				vRamp = lerp( vRamp , ( 1.0 - vRamp ) , _VInvert);
				half4 vRampCol = ( vRamp * _VRampColor );
				half4 mainVrampColBlend = lerp( mainCol , vRampCol , ( vRamp * _VRampColor.a ));
				mainCol = lerp( mainVrampColBlend , ( mainCol + vRampCol ) , _RampAdd);
				
				half4 Color = mainCol;
				half Alpha = lerp( 1.0 , midColRange , _MainTexTransparent);

				//遮罩
				#ifdef _MaskON
					half2 uv_MaskTex = IN.uv.xy * _MaskTex_ST.xy + _MaskTex_ST.zw;
					half4 maskTex = tex2D( _MaskTex, mainMaskAnima.zw + uv_MaskTex );
					half maskTexGray = lerp( maskTex.r , maskTex.a , _UseMaskAlpha);
					maskTexGray = lerp( maskTexGray , ( 1.0 - maskTexGray ) , _InvertMask);
					half maskRange = smoothstep( _MaskRange , ( _MaskRange + _MaskFade ) , maskTexGray);
					Alpha *= maskRange;
				#endif

				//溶解
				#ifdef _DissovleON
					half dissovleStr = clamp( frac( IN.particleData2.x ) , 0.001 , 0.999 );
					dissovleStr = lerp( _DissolveStr , dissovleStr , _UseParticleData);
					half2 dissovleUV = IN.uv.xy * _DissovleTex_ST.xy + _DissovleTex_ST.zw;
					half2 dissovleTexXOffest = (half2(IN.particleData2.y , 0.0));
					half2 dissovleTexYOffest = (half2(0.0 , IN.particleData2.y));
					half2 dissovleTexXYSwitch = lerp( dissovleTexXOffest , dissovleTexYOffest , ( IN.particleData2.x > 1.0));
					half2 dissovleTexXYOffsetOutput = lerp( dissovleTexXYSwitch , IN.particleData2.y , ( IN.particleData2.x > 2.0));
					dissovleUV = dissovleUV + lerp( distorDissolveAnima.zw , dissovleTexXYOffsetOutput, _UseParticleData);
					half4 dissovleCol = tex2D( _DissovleTex, dissovleUV ) * Alpha ;
					half dissovleGray = lerp( dissovleCol.r , dissovleCol.a , _UseDissolveAlpha);
					dissovleGray = lerp(dissovleGray, 1-dissovleGray, _InvertDissolve);
					half dissovleControl = smoothstep(_DissovleControlRange, saturate(_DissovleControlRange + _DissovleControlFade), lerp(IN.uv.x,IN.uv.y,_DissovleControlDirSwicth));
					dissovleStr = lerp(dissovleStr, dissovleStr * dissovleControl, _DissovleControlON);
					half dissovleGrayStep = smoothstep( dissovleStr , saturate( ( dissovleStr + _DissolveSoft ) ) , dissovleGray);

					half dissovleEdgeGray = ( dissovleStr + _DissolveEdgeWidth);
					half dissovleExpand = smoothstep( dissovleEdgeGray , saturate( ( dissovleEdgeGray + _DissolveSoft ) ) , dissovleGray);
					half dissovleEdge = saturate(dissovleGrayStep - dissovleExpand );

					Color = lerp( Color , _DissolveEdgeColor , ( dissovleEdge * Alpha ));
					Alpha *= dissovleGrayStep;
					//Alpha += dissovleEdge;
				#endif

				//菲涅尔
				#ifdef _FresnelON
					half3 viewDirWS = normalize( _WorldSpaceCameraPos.xyz );
					half NdotV = dot( IN.normalWS.xyz , lerp(viewDirWS,normalize(_FresnelDir.xyz),_FresnelDir.w) );
					half fresnel = saturate(smoothstep( _FresnelRange , saturate( ( _FresnelRange + _FresnelFade ) ) , ( 1.0 - NdotV)));
					half fresnelAlpha = lerp( 1.0 , fresnel , _FresnelColor.a);
					half fresnelAlphaON = lerp( 1.0 , fresnelAlpha , saturate(_AddON + (_Dst<10)));
					Color += fresnel * _FresnelColor;
					Color *= fresnelAlphaON;
					Alpha *= lerp(1 , fresnelAlpha, _FresnelBlendAlpha);
				#endif

				Color *= IN.color * lerp(1,mainTexGray,_AddON);
				Alpha *= IN.color.a * _MidColor.a;

				
				
				return half4( Color.rgb, Alpha );
			}
			ENDHLSL
		}
	}
	
	//CustomEditor "UnityEditor.ShaderGraphUnlitGUI"
	Fallback "Hidden/InternalErrorShader"
	
}
