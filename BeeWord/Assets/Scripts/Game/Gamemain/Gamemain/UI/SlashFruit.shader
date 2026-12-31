Shader "SlashFruit/Orchard"
{
 Properties {
  _Tint ("Rind", Color) = (1,1,1,1)
  _Pulp ("Flesh", Color) = (1,1,1,1)
  _Kind ("Pattern", Float) = -1
  _Radii ("Fruit radii", Vector) = (1,1,1,0)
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
   float4 _Tint, _Pulp, _Origin, _Radii;
   float _Kind;
   struct v2f { float4 clip:SV_POSITION; float3 normal:TEXCOORD0; float3 p:TEXCOORD1; float flesh:TEXCOORD2; float3 world:TEXCOORD3; };
   v2f vert(appdata_base v) {
    v2f o;
    o.clip=UnityObjectToClipPos(v.vertex);
    o.normal=UnityObjectToWorldNormal(v.normal);
    o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
    o.p=v.vertex.xyz+_Origin.xyz;
    o.flesh=v.texcoord.x;
    if(_Kind>=0 && o.flesh<.5)
     o.normal=UnityObjectToWorldNormal(normalize(o.p/max(.001,_Radii.xyz*_Radii.xyz)));
    return o;
   }
   float4 frag(v2f i):SV_Target {
    float3 c=_Tint.rgb;
    if (_Kind < -3.5) {
     float2 cell=frac(i.world.zy*float2(1.47,1.12));
     float grid=smoothstep(.025,.065,min(cell.x,cell.y));
     float warmth=saturate(1-abs(i.world.y-2.6)*.36);
     return float4(lerp(float3(.032,.025,.065),float3(.56,.15,.069),grid*warmth*warmth),1);
    }
    if (_Kind < -2.5) {
     float h=saturate((i.world.y-1)*.079);
     float3 sky=lerp(float3(.98,.21,.073),float3(.052,.035,.145),smoothstep(0,1,h));
     return float4(sky,1);
    }
    if (_Kind < -1.5) return float4(c,1);
    float3 p=i.p;
    if (_Kind>=0) {
     float a=atan2(p.z,p.x+.00001);
     if (_Kind<.5) c*=.52+.48*smoothstep(-.3,.3,sin(a*9+sin(p.y*16)*.43));
     else if (_Kind==6) c*=.8+.2*abs(sin(a*6+p.y*20)*cos(a*6-p.y*20));
     else if (_Kind==5) c=lerp(c,float3(.52,.56,1),.26*saturate(p.y/_Radii.y+.6));
     else if (_Kind==3 || _Kind==7 || _Kind==8)
      c=lerp(c,float3(1,.60,.18),.42*smoothstep(.0,1.0,p.y/_Radii.y+.25*sin(a*3)));
     else c*=.94+.06*sin(87*p.x+91*p.z)*cos(99*p.y);
     if(i.flesh>.5) {
      float3 q=p/max(_Radii.xyz,.001);
      float r=length(q);
      float grain=sin(q.x*91+q.z*63)*cos(q.y*87-q.x*37);
      c=_Pulp.rgb*(.95+.05*grain);
      float3 cream=float3(1,.94,.72);
      if (_Kind<.5) {
       float seed=sin(19*q.x+7*q.y)*cos(22*q.z-15*q.y);
       c=lerp(c,float3(.08,.025,.018),smoothstep(.84,.93,seed)*smoothstep(.26,.4,r)*(1-smoothstep(.72,.8,r)));
       c=lerp(c,float3(.84,1,.63),smoothstep(.78,.9,r));
      } else if (_Kind==1 || _Kind==2 || _Kind==4) {
       float membrane=abs(sin(a*5))*length(q.xz);
       c=lerp(c,_Tint.rgb,.24);
       c=lerp(c,cream,1-smoothstep(.018,.055,membrane));
       c=lerp(c,cream,smoothstep(.83,.9,r));
      } else if (_Kind==7 || _Kind==8) {
       c=lerp(float3(.49,.19,.055)*(1+.22*grain),c,smoothstep(.32,.37,r));
      } else if (_Kind==9) {
       c=lerp(float3(.48,.29,.15),c,smoothstep(.6,.65,r));
      } else if (_Kind==6) {
       c=lerp(c,cream,1-smoothstep(.16,.21,length(q.xz)));
      } else {
       c=lerp(c,_Tint.rgb,.36*smoothstep(.72,.94,r));
      }
      c=lerp(c,_Tint.rgb,smoothstep(.925,.965,r));
     }
    }
    float3 n=normalize(i.normal);
    float3 l=normalize(float3(-.55,.95,-.45));
    float3 v=normalize(_WorldSpaceCameraPos-i.world);
    float rim=pow(saturate(1-dot(n,v)),3);
    float spec=pow(saturate(dot(normalize(l+v),n)),28);
    c=c*(float3(.43,.46,.56)+.72*saturate(dot(l,n)))+float3(.085,.052,.027)*rim;
    if (_Kind>=0) {
     c+=.36*spec+float3(.32,.17,.08)*rim;
     c+=.08*saturate(n.y+.2);
    }
    return float4(c,1);
   }
   ENDCG
  }
 }
}
