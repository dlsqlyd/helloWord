Shader "SlashFruit/Orchard"
{
 Properties {
  _Tint ("Rind", Color) = (1,1,1,1)
  _Pulp ("Flesh", Color) = (1,1,1,1)
  _Kind ("Pattern", Float) = -1
  _Origin ("Offset", Vector) = (0,0,0,0)
 }
 SubShader {
  Tags { "RenderType"="Opaque" }
  Pass {
   Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   float4 _Tint, _Pulp, _Origin;
   float _Kind;
   struct v2f { float4 clip:SV_POSITION; float3 normal:TEXCOORD0; float3 p:TEXCOORD1; float flesh:TEXCOORD2; float3 world:TEXCOORD3; };
   v2f vert(appdata_base v) {
    v2f o;
    o.clip=UnityObjectToClipPos(v.vertex);
    o.normal=UnityObjectToWorldNormal(v.normal);
    o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
    o.p=v.vertex.xyz+_Origin.xyz;
    o.flesh=v.texcoord.x;
    return o;
   }
   float4 frag(v2f i):SV_Target {
    float3 c=_Tint.rgb;
    if (_Kind < -1.5) return float4(c,1);
    float3 p=i.p;
    if (_Kind>=0) {
     float a=atan2(p.z,p.x+.00001);
     if (_Kind<.5) c*=.52+.48*smoothstep(-.3,.3,sin(a*9+sin(p.y*16)*.43));
     else if (_Kind==6) c*=.8+.2*abs(sin(a*6+p.y*20)*cos(a*6-p.y*20));
     else c*=.85+.15*sin(37*p.x+61*p.z)*cos(49*p.y);
     if(i.flesh>.5) {
      c=_Pulp.rgb;
      float r=length(p/_Origin.w);
      c=lerp(c,float3(1,.86,.54),smoothstep(.86,.94,r));
      if (_Kind<.5 && r<.82 && sin(61*p.x+17*p.y)*cos(52*p.z-36*p.y)>.9) c*=.06;
     }
    }
    float3 n=normalize(i.normal);
    float3 l=normalize(float3(-.55,.95,-.45));
    float3 v=normalize(_WorldSpaceCameraPos-i.world);
    float rim=pow(saturate(1-dot(n,v)),3);
    float spec=pow(saturate(dot(normalize(l+v),n)),28);
    c=c*(float3(.43,.46,.56)+.72*saturate(dot(l,n)))+float3(.085,.052,.027)*rim;
    if (_Kind>=0) c+=.2*spec;
    return float4(c,1);
   }
   ENDCG
  }
 }
}
