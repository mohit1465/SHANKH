Shader "Frontier/RangeParticles" {
 SubShader{ Tags{"Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline"}
 Pass{
  Blend SrcAlpha OneMinusSrcAlpha
  ZWrite Off
  Cull Off
  HLSLPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
  struct V{float4 p:SV_POSITION;half4 color:COLOR;float2 uv:TEXCOORD0;};
  V vert(float3 p:POSITION,half4 tint:COLOR,float2 uv:TEXCOORD0){
   V o;o.p=TransformObjectToHClip(p);o.color=tint;o.uv=uv;return o;
  }
  half4 frag(V i):SV_Target{float2 p=i.uv*2-1;return half4(i.color.rgb,i.color.a*(1-smoothstep(.17,1.,dot(p,p))));}
  ENDHLSL
 }
 }
}
