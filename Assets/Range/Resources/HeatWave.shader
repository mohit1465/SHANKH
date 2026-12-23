Shader "Frontier/HeatWave" {
 SubShader{ Tags{"Queue"="Transparent-10" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline"}
 Pass{
 Blend SrcAlpha OneMinusSrcAlpha
 ZWrite Off Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
 struct V {float4 p:SV_POSITION;float2 uv:TEXCOORD0;};
 V vert(float3 p:POSITION,float2 uv:TEXCOORD0){V o;o.p=TransformObjectToHClip(p);o.uv=uv;return o;}
 half4 frag(V i):SV_Target{
 float2 uv=GetNormalizedScreenSpaceUV(i.p);
 float2 w=sin(i.uv.yx*37-_Time.y*9)*cos(i.uv.xy*23+_Time.y*13);
 float edge=1-smoothstep(.15,.48,length(i.uv-.5));
 return half4(SampleSceneColor(uv+w*.003*edge),edge*.68);
 }
 ENDHLSL
 }
 }
}
