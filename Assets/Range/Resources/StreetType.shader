Shader "Frontier/StreetType" {
 Properties { _MainTex ("Glyphs",2D)="white"{} }
 SubShader { Tags {"Queue"="Transparent" "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent"}
 Pass{
 Cull Back ZWrite Off ZTest LEqual Blend SrcAlpha OneMinusSrcAlpha
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
 struct Out{float4 p:SV_POSITION;float2 uv:TEXCOORD0;half4 col:COLOR;};
 Out vert(float3 p:POSITION,float2 uv:TEXCOORD0,half4 color:COLOR){
  Out o;float3 world=TransformObjectToWorld(p);o.p=TransformWorldToHClip(world);o.uv=uv;
  o.col=half4(color.rgb,color.a*(1-smoothstep(37,69,distance(world,_WorldSpaceCameraPos))));return o;
 }
 half4 frag(Out i):SV_Target {return half4(i.col.rgb,i.col.a*SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv).a);}
 ENDHLSL
 }
 }
}
