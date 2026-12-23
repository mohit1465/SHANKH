using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
public partial class Frontier{
 [Range(0,24)] public float hour=15.8f;
 public float minutesPerDay=28;
 float rainfall,wet,weatherIn=115,rumbleIn=26,footTime;
 bool raining;
 Light sun;
 AudioSource showers,night,engine,skid;
 AudioClip crash,swish,thud,thunder;
 ParticleSystem spray,drops;
 Material film,skyDome;
 ReflectionProbe poolProbe;
 int capture=-1;float captureWait;
 void ReflectRain(float dt,Vector3 point){
  film.SetFloat("_Falling",rainfall);
  if(capture>=0&&poolProbe.IsFinishedRendering(capture)){
   film.SetTexture("_Environment",poolProbe.texture);capture=-1;
  }
  if(wet<.045f||capture>=0||(captureWait-=dt)>0)return;
  poolProbe.transform.position=point+Vector3.up*.39f;
  capture=poolProbe.RenderProbe();captureWait=ride!=null?1.6f:3.8f;
 }
 Transform[] pools=new Transform[245];
 Vector3 lastPool=new(10000,0,0);
 ParticleSystem Effect(string title,bool rain){
  var obj=Group(title,default);obj.gameObject.layer=10;
  var ps=obj.gameObject.AddComponent<ParticleSystem>();
  ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
  var main=ps.main;main.simulationSpace=ParticleSystemSimulationSpace.World;
  main.maxParticles=rain?1700:480;main.gravityModifier=rain?.12f:1.05f;
  main.startSize=rain?.013f:.042f;main.startSpeed=0;main.startLifetime=rain?.82f:.5f;
  main.startColor=rain?new Color(.55f,.69f,.79f,.51f):Color.white;
  var sh=ps.shape;sh.enabled=rain;
  if(rain){
   sh.shapeType=ParticleSystemShapeType.Box;sh.scale=new(22,3,22);
   main.startSize=new ParticleSystem.MinMaxCurve(.004f,.015f);
   main.startLifetime=new ParticleSystem.MinMaxCurve(.62f,1.13f);
   main.startColor=new ParticleSystem.MinMaxGradient(new Color(.52f,.6f,.68f,.18f),new Color(.73f,.81f,.88f,.57f));
   var vel=ps.velocityOverLifetime;vel.enabled=true;vel.space=ParticleSystemSimulationSpace.World;
   vel.y=new ParticleSystem.MinMaxCurve(-22,-13);vel.x=new ParticleSystem.MinMaxCurve(-.78f,2.34f);
   vel.z=new ParticleSystem.MinMaxCurve(-1.15f,1.12f);
   var gust=ps.forceOverLifetime;gust.enabled=true;gust.space=ParticleSystemSimulationSpace.World;
   gust.x=1.2f;
   var col=ps.collision;col.enabled=true;col.type=ParticleSystemCollisionType.World;
   col.maxCollisionShapes=64;col.enableDynamicColliders=false;col.quality=ParticleSystemCollisionQuality.Low;col.lifetimeLoss=1;col.collidesWith=~(4|1<<10);
  }
  var em=ps.emission;em.rateOverTime=0;
  var r=ps.GetComponent<ParticleSystemRenderer>();r.sharedMaterial=new Material(Resources.Load<Shader>("RangeParticles"));subjectMaterials.Add(r.sharedMaterial);

  if(rain){r.renderMode=ParticleSystemRenderMode.Stretch;r.lengthScale=3;r.velocityScale=.018f;}
  ps.Play();return ps;
 }
 void Burst(Vector3 p,Vector3 direction,int dye,int count,float lifetime){
  for(int i=0;i<count;i++){
   var e=new ParticleSystem.EmitParams{position=p,velocity=direction*Random.Range(1,3)+Random.insideUnitSphere*2,
    startSize=Random.Range(.018f,.066f),startLifetime=lifetime*Random.Range(.62f,1.15f),
    startColor=new Color32((byte)(dye>>16),(byte)(dye>>8),(byte)dye,255)};
   spray.Emit(e,1);
  }
 }
 AudioSource Bed(AudioClip clip){
  var src=gameObject.AddComponent<AudioSource>();src.loop=true;src.volume=0;src.clip=clip;src.Play();return src;
 }
 UnityEngine.Rendering.RenderPipelineAsset oldPipeline,rangePipeline;
 bool oldReflections;
 void Atmosphere(){
  oldReflections=QualitySettings.realtimeReflectionProbes;oldPipeline=QualitySettings.renderPipeline;
  if(UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline is UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset source){
   var profile=Instantiate(source);
   profile.shadowCascadeCount=2;profile.shadowDistance=48;profile.cascade2Split=.32f;
   rangePipeline=profile;QualitySettings.renderPipeline=profile;
  }
  sun=RenderSettings.sun;
  if(!sun)foreach(var lamp in FindObjectsByType<Light>())if(lamp.type==LightType.Directional){sun=lamp;break;}
  if(!sun){sun=Group("Sun",default).gameObject.AddComponent<Light>();sun.type=LightType.Directional;}
  RenderSettings.sun=sun;sun.shadows=LightShadows.Soft;
  RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
  skyDome=new Material(Resources.Load<Shader>("MonsoonSky"));subjectMaterials.Add(skyDome);
  RenderSettings.skybox=skyDome;lens.clearFlags=CameraClearFlags.Skybox;
  spray=Effect("Impacts",false);drops=Effect("Rain",true);
  AudioClip Load(string sound)=>Resources.Load<AudioClip>("Range_"+sound);
  horn=Load("horn");blow=Load("blow");rattle=Load("rattle");
  fumes=Effect("Vehicle vapour",false);var main=fumes.main;main.gravityModifier=0;main.maxParticles=226;
  var size=fumes.sizeOverLifetime;size.enabled=true;size.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,.68f,1,2.74f));
  var fade=fumes.colorOverLifetime;fade.enabled=true;
  var gradient=new Gradient();gradient.SetKeys(new[]{new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1)},
    new[]{new GradientAlphaKey(.83f,0),new GradientAlphaKey(0,1)});fade.color=gradient;
  showers=Bed(Load("showers"));night=Bed(Load("crickets"));
  crash=Load("crumple");swish=Load("swing");thud=Load("strike");thunder=Load("thunder");
  engine=Bed(Load("motor"));siren=Bed(Load("siren"));skid=Bed(Load("skid"));
  film=new Material(Resources.Load<Shader>("RoadFilm"));subjectMaterials.Add(film);
  QualitySettings.realtimeReflectionProbes=true;
  poolProbe=Group("Wet road reflections",default).gameObject.AddComponent<ReflectionProbe>();
  poolProbe.mode=UnityEngine.Rendering.ReflectionProbeMode.Realtime;
  poolProbe.refreshMode=UnityEngine.Rendering.ReflectionProbeRefreshMode.ViaScripting;
  poolProbe.timeSlicingMode=UnityEngine.Rendering.ReflectionProbeTimeSlicingMode.IndividualFaces;
  poolProbe.resolution=64;poolProbe.farClipPlane=125;poolProbe.hdr=false;
  poolProbe.shadowDistance=0;poolProbe.cullingMask=~(1<<10);poolProbe.size=Vector3.one*.1f;
  var quad=GameObject.CreatePrimitive(PrimitiveType.Quad);var mesh=quad.GetComponent<MeshFilter>().sharedMesh;Destroy(quad);
  for(int i=0;i<pools.Length;i++){
   var t=pools[i]=Group("Rain pool",default);t.gameObject.layer=10;t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
   var r=t.gameObject.AddComponent<MeshRenderer>();r.sharedMaterial=film;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
   t.gameObject.SetActive(false);
  }
 }
 void Forecast(Keyboard k,float dt){
  hour=Repeat(hour+dt*.4f/Max(1,minutesPerDay)+(k.f8Key.wasPressedThisFrame?4:0),24);
  if((weatherIn-=dt)<0||k.f7Key.wasPressedThisFrame){raining=!raining;weatherIn=Random.Range(135,360);}
  rainfall=MoveTowards(rainfall,raining?1:0,dt*.097f);wet=MoveTowards(wet,rainfall,dt*(raining?.06f:.017f));
  float elevation=Sin((hour-6)*PI/12),day=SmoothStep(0,1,InverseLerp(-.16f,.26f,elevation));
  float golden=1-SmoothStep(0,1,InverseLerp(.05f,.6f,Abs(elevation)));
  sun.transform.rotation=Quaternion.Euler((hour-6)*15+(elevation<0?180:0),-32,0);
  sun.intensity=Lerp(.41f,1.28f,day)*(1-.51f*rainfall);
  sun.color=Color.Lerp(new(.48f,.61f,1),Color.Lerp(new(1,.956f,.85f),new(1,.58f,.36f),golden),day);
  Color sky=Color.Lerp(new(.139f,.194f,.296f),Color.Lerp(new(.51f,.694f,.815f),new(.89f,.545f,.364f),golden),day);
  sky=Color.Lerp(sky,new Color(.36f,.405f,.48f)*(.25f+.75f*day),rainfall*.81f);
  skyDome.SetColor("_Sky",sky.linear);skyDome.SetFloat("_Rain",rainfall);
  skyDome.SetFloat("_Day",day);skyDome.SetVector("_LightDir",-sun.transform.forward);
  lens.backgroundColor=sky;RenderSettings.ambientSkyColor=sky*.91f;RenderSettings.ambientEquatorColor=sky*.64f;
  RenderSettings.ambientGroundColor=Color.Lerp(new(.065f,.061f,.092f),new(.47f,.39f,.316f),day);
  RenderSettings.fogColor=sky;RenderSettings.fogDensity=.0014f+.0026f*(1-day)+.0081f*rainfall;
  bool indoors=ride==null&&Physics.Raycast(hero.position+Vector3.up*1.56f,Vector3.up,5,~4,QueryTriggerInteraction.Ignore);
  bool sheltered=indoors||ride!=null&&!ride.bike&&camMode==1;
  var center=hero.position;
  StreetLights(day);
  var wind=drops.forceOverLifetime;wind.x=Sin(Time.time*.58f)*3+1;wind.z=Cos(Time.time*.34f)*1.4f;
  drops.transform.position=center+Vector3.up*11+(ride==null?velocity:ride.rb.linearVelocity)*.57f;
  if(sheltered&&drops.particleCount>0)drops.Clear();
  if(ride==null)Shader.SetGlobalVector("_WipeRange",Vector4.zero);
  // At this distance exponential squared fog transmits less than 1% of scene light.
  lens.farClipPlane=rainfall>.001f?Min(3500,2.23f/(.00063f+.0081f*rainfall)):3500;
  var em=drops.emission;em.rateOverTime=rainfall*(sheltered?0:1260);
  showers.volume=rainfall*(sheltered?.16f:.37f);night.volume=(1-day)*(1-rainfall)*.19f;
  if(rainfall>.72f&&(rumbleIn-=dt)<=0){rumbleIn=Random.Range(21,68);sfx.PlayOneShot(thunder,.32f);}
  bool running=ride!=null&&!ride.rb.isKinematic&&ride.state.power>0;
  float follow=1-Exp(-9*dt);
  engine.volume=Lerp(engine.volume,running?.116f+.065f*Abs(ride.pedal):0,follow);
  engine.pitch=Lerp(engine.pitch,running?(ride.bike?1.32f:ride.length>3?.75f:.94f)*Lerp(1,2.39f,InverseLerp(850,5150,ride.rpm)):1,follow);
  skid.volume=Lerp(skid.volume,running?.16f*InverseLerp(.21f,.71f,ride.slip):0,follow);
  siren.volume=Lerp(siren.volume,ride!=null&&ride.alarm?(sheltered?.074f:.124f):0,follow);
  film.SetFloat("_Rain",wet);ReflectRain(dt,center);
  if(wet<=.01f){if(lastPool.x!=10000){foreach(var t in pools)t.gameObject.SetActive(false);lastPool.x=10000;}return;}
  if((lastPool-center).sqrMagnitude<49)return;
  lastPool=center;
  int cellX=FloorToInt(center.x/10),cellZ=FloorToInt(center.z/10);
  for(int i=0;i<pools.Length;i++){
   int x=cellX+i%14-7,z=cellZ+i/14-7;
   bool close=i>=196;
   if(close){x=FloorToInt(center.x/4)+(i-196)%7-3;z=FloorToInt(center.z/4)+(i-196)/7-3;}
   float grid=close?4:10;
   var rng=new System.Random(x*18187^z*78191);
   float Next()=> (float)rng.NextDouble();
   var p=new Vector3((x+Next())*grid,0,(z+Next())*grid);p.y=land.SampleHeight(p)+1;
   var t=pools[i];t.gameObject.SetActive(false);
   if(Physics.Raycast(p,Vector3.up,9,~4,QueryTriggerInteraction.Ignore)||!Physics.Raycast(p,Vector3.down,out var h,2,~4,QueryTriggerInteraction.Ignore)||h.normal.y<.945f||h.rigidbody)continue;
   t.SetPositionAndRotation(h.point+h.normal*.014f,Quaternion.FromToRotation(Vector3.forward,h.normal)*Quaternion.Euler(0,0,Next()*180));
   float span=close?1.3f+Next()*3.6f:1.4f+Pow(Next(),1.36f)*8;t.localScale=new(span,span*Lerp(.27f,1,Next()),1);t.gameObject.SetActive(true);
  }
 }
}
