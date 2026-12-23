Shader "Frontier/RainGlass" {
 Properties { _Rain("Water",Range(0,1))=0 }
 SubShader { Tags {"Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline"}
 Pass {
  Blend SrcAlpha OneMinusSrcAlpha
  ZWrite Off Cull Off
  HLSLPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
  CBUFFER_START(UnityPerMaterial)
  float _Rain;float4 _Fracture;float4 _WipeRange;float4x4 _CabinSpace;
  CBUFFER_END
  struct V {float4 p:SV_POSITION;float3 local:TEXCOORD0;float3 world:TEXCOORD1;};
  V vert(float3 p:POSITION){
   V o;
   o.world=TransformObjectToWorld(p);
   o.p=TransformWorldToHClip(o.world);
   o.local=p*float3(length(TransformObjectToWorldDir(float3(1,0,0),false)),length(TransformObjectToWorldDir(float3(0,1,0),false)),length(TransformObjectToWorldDir(float3(0,0,1),false)));
   return o;
  }
  float3 beads(float2 p,float speed){
   p.y+=_Time.y*speed;
   float2 cell=floor(p);
   float3 h=frac(float3(cell.xyx)*float3(.1031,.11369,.13787));
   h+=dot(h,h.yzx+19.19);
   h=frac((h.xxy+h.yzz)*h.zyx);
   float2 d=frac(p)-.5+(h.xy-.5)*.65;
   d.y*=.74;
   float r=length(d);
   return float3(d,(1-smoothstep(.064,.13,r))*step(h.z,_Rain*.59));
  }
  half4 frag(V i):SV_Target{
   float3 tint=float3(.045,.095,.11);
   if(_Fracture.w>0){
    float3 d=i.local-_Fracture.xyz;
    float theta=atan2(d.y,d.x+d.z);
    float dist=length(d);
    float cracks=abs(sin(6*theta+2*sin(theta*5)+dist*14));
    if(dist<.012 || (dist<_Fracture.w*.22 && (cracks<.058 || abs(dist-.05-.009*cos(8*theta))<.0016)))return half4(.64,.75,.76,.69);
   }
   if(_Rain<.02 || distance(i.world,_WorldSpaceCameraPos)>12)return half4(tint,.055);
   float2 uv=float2(i.local.x+i.local.z,i.local.y+.35*i.local.z);
   float3 a=beads(uv*15,.59),b=beads(uv*31+13,.13);
   float3 drop=a.z>b.z?a:b;
   float3 cabin=mul(_CabinSpace,float4(i.world,1)).xyz;
   if(_WipeRange.w>0 && abs(cabin.z)<.08){
    float2 v=cabin.xy-float2((cabin.x>0?.09:-.84)*_WipeRange.x,0);
    if(v.y>0 && length(v)<_WipeRange.y && atan2(v.y,v.x)<_WipeRange.w)drop.z*=.06;
   }
   float2 st=GetNormalizedScreenSpaceUV(i.p);
   float3 light=SampleSceneColor(st+drop.xy*.014)+saturate(.03-drop.y)*1.54;
   return half4(lerp(tint,light,drop.z),.052+.39*drop.z);
  }
  ENDHLSL
 }
 }
}
