// Unity built-in shader source. Copyright (c) 2016 Unity Technologies. MIT license (see license.txt)

Shader "DH/UI/Blur"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _BlurRadius ("BlurRadius", Range(2, 15)) = 5  //模糊半径
        [Toggle(_Gaussian)] _Gaussian("Gaussian", Float) = 0     //1
    }
    SubShader
    {
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _GaussianOFF _Gaussian

            #include "UnityCG.cginc"

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 pos : SV_POSITION;
            };

            v2f vert (appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord;
                return o;
            }

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            int _BlurRadius;

            //这一步其实可以用计算出来的常量来替代，不需要在循环中每一步计算
            float GetGaussWeight(float x, float y, float sigma)
            {
                float sigma2 = pow(sigma, 2.0f);        //pow 次方公式 这里是平方
                float left = 1 / (2 * sigma2 * 3.1415926f);
                float right = exp(-(x*x+y*y)/(2*sigma2));     //e的指数幂
                return left * right;
            }

            fixed4 GaussBlur(float2 uv)         //高斯模糊 根据高斯公式计算出的颜色值
            {
                //因为高斯函数中3σ以外的点的权重已经很小了，因此σ取半径r/3的值
                float sigma = (float)_BlurRadius / 3.0f;
                float4 col = float4(0, 0, 0, 0);
                for (int x = - _BlurRadius; x <= _BlurRadius; ++x)
                {
                    for (int y = - _BlurRadius; y <= _BlurRadius; ++y)
                    {
                        //获取周围像素的颜色
                        //因为uv是0-1的一个值，而像素坐标是整形，我们要取材质对应位置上的颜色，需要将整形的像素坐标
                        //转为uv上的坐标值
                        float4 color = tex2D(_MainTex, uv + float2(x*_MainTex_TexelSize.x, y*_MainTex_TexelSize.y));
                        //获取此像素的权重
                        float weight = GetGaussWeight(x, y, sigma);
                        //计算此点的最终颜色
                        col += color * weight;    //颜色乘以权重
                    }
                }
                return col;
            }

            fixed4 SimpleBlur(float2 uv)
            {
                float4 col = float4(0, 0, 0, 0);
                for (int x = - _BlurRadius; x <= _BlurRadius; ++x)
                {
                    for (int y = - _BlurRadius; y <= _BlurRadius; ++y)
                    {
                        float4 color = tex2D(_MainTex, uv + float2(x*_MainTex_TexelSize.x, y*_MainTex_TexelSize.y));
                        //简单的进行颜色累加
                        col += color;
                    }
                }
                //取平均数，所取像素为边长为(半径*2+1)的矩阵
                col = col / pow(_BlurRadius * 2 + 1, 2.0f);
                return col;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                #if _Gaussian
                float4 col = GaussBlur(i.uv);
                #else
                float4 col = SimpleBlur(i.uv);
                //float4 col = tex2D(_MainTex,i.uv);
                #endif
                return col;
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}