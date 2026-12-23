using UnityEngine;
using static UnityEngine.Mathf;
public partial class Frontier {
 AudioSource sfx;
 AudioClip release,latch,boltSound;
 readonly AudioSource[] gunshots=new AudioSource[6];
 readonly AudioClip[,] reports=new AudioClip[4,3];
 readonly AudioClip[] steps=new AudioClip[4];
 int shotNo,stepNo;
 void Shot(Gun g){
  var source=gunshots[shotNo%gunshots.Length];
  int tone=g.feed==Feed.Tube?0:g.feed==Feed.Pistol?1:g.zoom<35||g.feed==Feed.Drum?2:3;
  source.pitch=Lerp(1.13f,.93f,g.length)+Random.Range(-.035f,.035f);
  source.clip=reports[tone,shotNo++%3];
  source.volume=g.interval<.14f?.38f:.49f;
  if(Equipped(4)){source.volume*=.32f;source.pitch*=.81f;}
  source.Play();
 }
 void MakeSounds(){
  sfx=gameObject.AddComponent<AudioSource>();sfx.playOnAwake=false;
  release=Resources.Load<AudioClip>("Range_catch");
  latch=Resources.Load<AudioClip>("Range_clunk");
  boltSound=Resources.Load<AudioClip>("Range_bolt");
  string[] banks={"scatter","short","heavy","carbine"};
  for(int i=0;i<4;i++){
   steps[i]=Resources.Load<AudioClip>("Range_step"+i);
   for(int j=0;j<3;j++)reports[i,j]=Resources.Load<AudioClip>("Range_"+banks[i]+(j==0?"":j.ToString()));
  }
  for(int i=0;i<gunshots.Length;i++){
   var src=gunshots[i]=gameObject.AddComponent<AudioSource>();src.playOnAwake=false;
   src.bypassReverbZones=true;src.dopplerLevel=0;
  }
  sfx.bypassReverbZones=true;
 }
 void OnDestroy(){
  if(rangePipeline&&QualitySettings.renderPipeline==rangePipeline)QualitySettings.renderPipeline=oldPipeline;
  if(rangePipeline)Destroy(rangePipeline);
  if(poolProbe)QualitySettings.realtimeReflectionProbes=oldReflections;
  foreach(var clip in soles)if(clip)Destroy(clip);

  foreach(var mesh in generated)if(mesh)Destroy(mesh);
  foreach(var m in subjectMaterials)if(m)Destroy(m);

  foreach(var material in paints.Values)Destroy(material);
  if(bevel)Destroy(bevel);
  if(body){Destroy(body.sharedMesh);Destroy(body.sharedMaterial);}
  if(trail)Destroy(trail.sharedMaterial);
 }
}
