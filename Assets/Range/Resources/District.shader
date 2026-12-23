Shader "Frontier/District"{
 Properties{ _Pavement("Road",2D)="gray"{}  _BaseMap("Base",2D)="white"{} _BaseColor("Tint",Color)=(1,1,1,1) _Cull("Cull",Float)=2 _Cutoff("Cut",Float)=0.5 }
 SubShader {
 Tags{"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque"}
 Pass {
 Tags{"LightMode"="UniversalForward"}
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.5
 #pragma multi_compile_fog
 #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
 #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
 #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
 #pragma multi_compile_fragment _ _SHADOWS_SOFT
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
 TEXTURE2D(_Pavement);SAMPLER(sampler_Pavement);
 struct V{float4 clip:SV_POSITION;float3 world:TEXCOORD0;half3 normal:TEXCOORD1;half4 col:COLOR;half fog:TEXCOORD2;};
 V vert(float3 p:POSITION,float3 n:NORMAL,half4 c:COLOR){
  V o;o.world=TransformObjectToWorld(p);o.clip=TransformWorldToHClip(o.world);o.normal=TransformObjectToWorldNormal(n);
  o.col=c;o.fog=ComputeFogFactor(o.clip.z);return o;
 }
 half4 frag(V i):SV_Target{
  Light sun=GetMainLight(TransformWorldToShadowCoord(i.world));
  half3 n=normalize(i.normal);
  half3 light=SampleSH(n)*.85+.107+sun.color*sun.shadowAttenuation*saturate(dot(n,sun.direction));
  #if defined(_ADDITIONAL_LIGHTS) || defined(_ADDITIONAL_LIGHTS_VERTEX)
  InputData inputData=(InputData)0;
  inputData.positionWS=i.world;
  inputData.normalizedScreenSpaceUV=GetNormalizedScreenSpaceUV(i.clip);
  uint count=GetAdditionalLightsCount();
  LIGHT_LOOP_BEGIN(count)
   Light lamp=GetAdditionalLight(lightIndex,i.world);
   light+=lamp.color*lamp.distanceAttenuation*saturate(dot(n,lamp.direction));
  LIGHT_LOOP_END
  #endif
  float3 s=frac(floor(i.world*12)*float3(.103,.093,.137));s+=dot(s,s.yzx+19.19);
  half grain=frac((s.x+s.y)*s.z);
  half3 pigment=i.col.rgb;
  if(i.col.a<.01){
   half3 tar=SAMPLE_TEXTURE2D(_Pavement,sampler_Pavement,i.world.xz*float2(.24,.19)).rgb;
   pigment=tar*half3(.101,.113,.12)*(.8+.34*grain);
  }
  half3 c=pigment*(light*(.946+.09*grain));
  return half4(MixFog(c,i.fog),1);
 }
 ENDHLSL
 }
 UsePass "Universal Render Pipeline/Lit/ShadowCaster"
 UsePass "Universal Render Pipeline/Lit/DepthOnly"
 }
}
