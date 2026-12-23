Shader "Frontier/MonsoonSky" {
 Properties { _Sky("Horizon",Color)=(.5,.6,.7,1) _LightDir("Sun",Vector)=(0,1,0,0) _Rain("Storm",Range(0,1))=0 _Day("Day",Range(0,1))=1 }
 SubShader{
 Tags{"Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" "RenderPipeline"="UniversalPipeline"}
 Cull Off ZWrite Off
 Pass{
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 float4 _Sky,_LightDir;
 float _Rain,_Day;
 struct Out{float4 p:SV_POSITION;float3 ray:TEXCOORD0;};
 Out vert(float3 v:POSITION){Out o;o.p=TransformObjectToHClip(v);o.ray=v;return o;}
 float hash(float2 p){float3 a=frac(p.xyx*.1031);a+=dot(a,a.yzx+33.33);return frac((a.x+a.y)*a.z);}
 float noise(float2 p){
  float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);
  return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);
 }
 half4 frag(Out i):SV_Target{
  float3 d=normalize(i.ray);
  float3 zenith=lerp(float3(.003,.007,.024),float3(.055,.179,.34),_Day);
  float3 sky=lerp(_Sky.rgb,zenith,smoothstep(0,.72,d.y));
  float2 p=d.xz/(max(.0,d.y)+.14)*2.1+_Time.y*float2(.012,.004);
  float n=.54*noise(p)+.27*noise(2.17*p)+.13*noise(4.21*p)+.06*noise(9.5*p);
  float clouds=smoothstep(.44-_Rain*.28,.69-_Rain*.19,n)*smoothstep(.015,.25,d.y);
  float sun=saturate(dot(d,_LightDir.xyz));
  float3 halo=lerp(float3(.34,.53,.72),float3(1,.768,.496),_Day);
  float2 stars=d.xz/(d.y+.001+max(0,-d.y))*390;
  sky+=step(.998,hash(floor(stars)))*(1-smoothstep(0,.24,length(frac(stars)-.5)))*(1-_Day)*smoothstep(.02,.4,d.y);
  sky+=halo*(.36*pow(sun,43)+1.6*smoothstep(.99976,.99986,sun))*(1-_Rain*.92);
  float3 cloud=lerp(float3(.03,.044,.075),float3(.83,.855,.87),_Day)*(1-_Rain*.72)*(.64+.5*n);
  return half4(lerp(sky,cloud,clouds*.92),1);
 }
 ENDHLSL
 }
 }
}
