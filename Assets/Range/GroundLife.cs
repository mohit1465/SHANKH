using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using static UnityEngine.Mathf;
public partial class Frontier{
 sealed class Entry{
  public Transform hinge;
  public bool open;
 }
 readonly List<Entry> entries=new();
 void Entrance(Transform t,int role,int layout,int trim){
  var hinge=Group("Entry",new(-.83f,0,-5.13f),t);
  var panel=Piece(hinge,"Door",new(.825f,1.19f,0),new(1.645f,2.38f,.079f),trim);
  panel.gameObject.AddComponent<BoxCollider>();
  Piece(hinge,"Latch",new(1.49f,1.07f,0),new(.17f,.064f,.21f),steel);
  for(int j=0;j<3;j++)Piece(hinge,"Raised panel",new(.81f,.48f+j*.706f,-.05f),new(1.38f,.54f,.037f),role%2==0?wood:iron);
  bool open=layout%3!=0;
  hinge.localRotation=Quaternion.Euler(0,open?102:0,0);
  entries.Add(new Entry{hinge=hinge,open=open});
  for(int j=-1;j<=1;j+=2){
   if((layout+j)%5==0)continue;
   var window=Piece(t,"Street glass",new(3.27f*j,1.71f,-5.11f),new(2.21f,1.43f,.032f),iron);
   var r=window.GetComponent<Renderer>();r.sharedMaterial=glass;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
   window.gameObject.AddComponent<BoxCollider>();
  }
 }
 void VisitDoor(Keyboard k,float dt){
  for(int i=entries.Count-1;i>=0;i--){
   var e=entries[i];if(!e.hinge){entries.RemoveAt(i);continue;}
   if(!e.hinge.gameObject.activeInHierarchy||(e.hinge.position-hero.position).sqrMagnitude>12)continue;
   if((e.hinge.position-hero.position).sqrMagnitude<6){
    prompt=e.open?"E   Close entrance":"E   Open entrance";
    if(k.eKey.wasPressedThisFrame&&(e.open==false||Abs(e.hinge.InverseTransformPoint(hero.position).z)>.42f))e.open=!e.open;
   }
   e.hinge.localRotation=Quaternion.RotateTowards(e.hinge.localRotation,Quaternion.Euler(0,e.open?102:0,0),dt*154);
  }
 }
 float stance;
 bool crouched;
 void Stance(Keyboard k,float dt){
  if(k.cKey.wasPressedThisFrame)crouched=!crouched;
  float goal=k.leftCtrlKey.isPressed?1.05f:crouched?.49f:0;
  if(goal<stance&&Physics.SphereCast(hero.position+Vector3.up*(feet.height-.31f),.295f,Vector3.up,out _,stance-goal,~4,QueryTriggerInteraction.Ignore))return;
  stance=MoveTowards(stance,goal,dt*3.4f);
  feet.height=1.79f-stance;feet.center=Vector3.up*(feet.height/2);
 }
 readonly AudioClip[,] soles=new AudioClip[4,4];
 int beat=-1;
 bool grounded;
 void Footfall(Vector3 v){
  bool landing=!grounded&&feet.isGrounded;
  grounded=feet.isGrounded;
  int now=FloorToInt(Repeat(phase+.053f,1)*2);
  if(!grounded||!landing&&(now==beat||v.magnitude<.27f))return;
  beat=now;
  if(Time.time<footTime)return;
  footTime=Time.time+.14f;
  int surface=0;
  if(Physics.Raycast(hero.position+Vector3.up*.25f,Vector3.down,out var hit,.6f,~4,QueryTriggerInteraction.Ignore)){
   string id=hit.collider.name;
   surface=hit.collider is TerrainCollider?0:id.Contains("road")||id.StartsWith("Way")?1:2;
   if(wet>.57f&&surface!=2)surface=3;
  }
  int j=stepNo++%4;
  if(!soles[surface,j]){
   var rng=new System.Random(774+surface*27+j);
   var pcm=new float[5500];float bass=0,fine=0;
   for(int i=0;i<pcm.Length;i++){
    float t=i/22050f,n=(float)rng.NextDouble()*2-1;
    bass+=(n-bass)*.034f;fine+=(n-fine)*(surface==1?.28f:.14f);
    float crunch=Exp(-t*25)+.62f*Exp(-Abs(t-.073f)*46);
    pcm[i]=Clamp((bass*2.6f*Exp(-t*22)+fine*crunch*(surface==2?.38f:.82f)+
     (surface==3?fine*.53f*Sin(127*t)*Exp(-t*11):0))*Min(t*290,1),-.95f,.95f);
   }
   var clip=soles[surface,j]=AudioClip.Create("Sole",pcm.Length,1,22050,false);clip.SetData(pcm,0);
  }
  sfx.PlayOneShot(soles[surface,j],landing?.64f:Lerp(.27f,.5f,v.magnitude/6)*(1-.53f*stance));
 }
 readonly List<(Transform point,int state)> lampsNcr=new();
 readonly Light[] streetPool=new Light[7];
 void LampSocket(Transform parent,Vector3 p,int seed){
  int state=Abs(seed)%7;
  if(state==0||state==1)return;
  lampsNcr.Add((Group("Sodium",p,parent),state));
 }
 float nextLamp;
 void StreetLights(float day){
  if(Time.time<nextLamp)return;
  nextLamp=Time.time+.107f;int used=0;
  for(int i=lampsNcr.Count-1;i>=0;i--){
   var lamp=lampsNcr[i];
   if(!lamp.point){lampsNcr.RemoveAt(i);continue;}
   if(day>.8f||used>=streetPool.Length||(hero.position-lamp.point.position).sqrMagnitude>65*65)continue;
   if(!streetPool[used])streetPool[used]=Group("Street light",default).gameObject.AddComponent<Light>();
   var l=streetPool[used++];l.transform.position=lamp.point.position;l.type=LightType.Point;
   l.color=new(1,.71f,.42f);l.range=13;l.intensity=(1-day)*14;
   l.enabled=lamp.state!=2||PerlinNoise(Time.time*11,i)>.36f;
  }
  for(int i=used;i<streetPool.Length;i++)if(streetPool[i])streetPool[i].enabled=false;
 }
}