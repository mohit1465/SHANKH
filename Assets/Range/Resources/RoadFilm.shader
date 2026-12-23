Shader "Frontier/RoadFilm"{
Properties{_Rain("Wetness",Range(0,1))=0 _Environment("Reflection",Cube)="black"{}}
SubShader{
 Tags{"RenderPipeline"="UniversalPipeline" "Queue"="Transparent-50" "RenderType"="Transparent"}
 Pass{
 Blend SrcAlpha OneMinusSrcAlpha
 ZWrite Off
 Cull Off
 HLSLPROGRAM
 #pragma target 3.5
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
 TEXTURECUBE(_Environment);SAMPLER(sampler_Environment);
 float _Rain,_Falling;
 struct Out{float4 clip:SV_POSITION;float3 pos:TEXCOORD0;float2 uv:TEXCOORD1;float3 n:TEXCOORD2;};
 Out vert(float3 v:POSITION,float2 uv:TEXCOORD0){
  Out o;o.pos=TransformObjectToWorld(v);o.clip=TransformWorldToHClip(o.pos);o.uv=uv;
  o.n=normalize(mul((float3x3)unity_ObjectToWorld,float3(0,0,1)));return o;
 }
 float hash(float2 p){float3 a=frac(p.xyx*.1031);a+=dot(a,a.yzx+33.33);return frac((a.x+a.y)*a.z);}
 float valueNoise(float2 p){
  float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);
  return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);
 }
 float2 ripple(float2 p,float seed){
  float2 cell=floor(p);float h=hash(cell+seed);
  float t=_Time.y*(.64+h*.87)+h*15;
  float2 offset=float2(hash(cell+floor(t)),hash(cell-floor(t)+7.7));
  float2 d=frac(p)-lerp(.24,.76,offset);
  float r=length(d),age=frac(t);
  return d/max(.001,r)*sin((r-age*.36)*76)*(1-smoothstep(.015,.097,abs(r-age*.36)))*(1-age)*(1-smoothstep(.21,.33,r));
 }
 half4 frag(Out i):SV_Target{
  float2 p=i.pos.xz;
  float2 xy=i.uv*2-1;
  float n=valueNoise(p*1.74)*.46+valueNoise(p*4.82)*.15+valueNoise(p*.82)*.51;
  float edge=length(xy)+(n-.56)*.82+.26*(1-_Rain);
  float mask=(1-smoothstep(.64,.74,edge))*(1-smoothstep(.88,1,max(abs(xy.x),abs(xy.y))));
  clip(mask-.01);
  float eyeDepth=distance(i.pos,_WorldSpaceCameraPos);
  float2 wave=0;
  if(eyeDepth<16)wave=ripple(p*1.79,34.1)*_Falling*(1-smoothstep(11,16,eyeDepth));
  if(eyeDepth<6)wave+=ripple(p*2.56+6.8,1.9)*_Falling*(1-smoothstep(4,6,eyeDepth));
  float3 normal=normalize(i.n+float3(wave.x,0,wave.y)*.105+float3(sin(p.y*15+_Time.y),0,sin(p.x*19))*.006);
  float3 view=normalize(_WorldSpaceCameraPos-i.pos);
  float3 dir=reflect(-view,normal);
  float3 reflection=SAMPLE_TEXTURECUBE_LOD(_Environment,sampler_Environment,dir,1.25).rgb;
  // Local parallax for wet asphalt. Offscreen hits use the time-sliced reflection probe.
  float distanceToEye=distance(i.pos,_WorldSpaceCameraPos);
  reflection=min(reflection,float3(.22,.264,.31))*.55;
  if(distanceToEye<17){
   [loop] for(int j=1;j<=6;j++){
    float travel=.26*j+.29*j*j;
    float4 projected=TransformWorldToHClip(i.pos+dir*travel);
    if(projected.w<=.01)break;
    float2 uv=ComputeScreenPos(projected).xy/projected.w;
    if(any(uv<=.01)||any(uv>=.99))break;
    float gap=projected.w-LinearEyeDepth(SampleSceneDepth(uv),_ZBufferParams);
    if(gap>=0&&gap<.16+travel*.14){
     reflection=lerp(reflection,SampleSceneColor(uv),.84*(1-smoothstep(10,17,distanceToEye)));break;
    }
   }
  }
  float fresnel=pow(1-saturate(dot(normal,view)),3);
  float3 col=lerp(float3(.004,.008,.011),min(reflection,1.0),.23+.72*fresnel)+length(wave)*.025;
  return half4(col,_Rain*mask*(.49+.35*fresnel)*(1-smoothstep(50,74,distanceToEye)));
 }
 ENDHLSL
 }
}
}
