using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
public partial class Frontier {
 sealed class Resident {
  public Hostile walk;
  public Transform root,bag; public Pose[] anchors;
  public int health=100;public float down,burstDelay;public int magazine=18;public float home,lane,offset,rate;
  public Material[] kit;
 }
 readonly Resident[] people=new Resident[43];
 int season;
 readonly int[] fabrics={0x894537,0x345868,0x547363,0xdaa761,0x554660,0x9facaf,0x313d5d,0x734457};
 void Wardrobe(int i){
  var r=people[i];int variant=(i+season)%fabrics.Length;
  var block=new MaterialPropertyBlock();
  for(int j=0;j<r.kit.Length;j++){
   string name=r.kit[j].name;
   if(name!="Outfit"&&name!="Pants")continue;
   int rgb=i<12?new[]{0x485740,0x70664f,0x344554,0x645a48}[i%4]:
     i<18?new[]{0xd4ddd9,0x4a9997,0x86b1c1}[i%3]:
     fabrics[name=="Pants"?(variant+3)%8:variant];
   var tint=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
   block.SetColor("_BaseColor",(Color)tint*(name=="Pants"?.63f:1f));
   r.walk.body.SetPropertyBlock(block,j);
  }
 }
 void Daypack(Resident r,int i,int id){
  if(i>=18&&i<28)return;
  bool aid=i>=12&&i<18,compact=i>=28&&i<38;
  var mount=r.bag=Group("Harness",default,r.root);
  r.anchors=carryFrames[id];
  var pack=Group(aid?"Trauma kit":compact?"Courier satchel":"Patrol pack",default,mount);
  int fabric=aid?0x904034:i<12?0x41483a:compact?0x77543a:0x3f5360;
  var size=new Vector3(.335f,compact?.224f:.394f,.178f);
  var p=new Vector3(compact?.067f:0,compact?-.126f:0,-.021f);
  Piece(pack,"Canvas",p,size,fabric);
  Piece(pack,"Flap",p+new Vector3(0,size.y*.26f,-.086f),new(.321f,.088f,.046f),fabric);
  for(int side=-1;side<=1;side+=2){
   Piece(pack,"Strap",p+new Vector3(side*.105f,0,-.112f),new(.031f,size.y,.023f),dark);
   Piece(pack,"Buckle",p+new Vector3(side*.105f,-.018f,-.131f),new(.047f,.037f,.012f),steel);
  }
  if(aid)for(int j=0;j<2;j++)Piece(pack,"First aid",new(0,.019f,-.146f),new(j==0?.15f:.042f,j==0?.042f:.15f,.01f),0xe7e2cd);
  if(i<12){
   Piece(pack,"Radio",new(-.168f,.073f,-.023f),new(.097f,.196f,.092f),dark);
   Piece(pack,"Aerial",new(-.185f,.261f,-.026f),new(.009f,.232f,.009f),steel);
  }
  Pack(pack);
 }
 void People(){
  int[] civilians={306,308,309,311,312,316,318,319,320,321};
  for(int i=0;i<people.Length;i++){
   int j=i<12?i:i<18?i-12:i-18;
   int id=i<12?new[]{310,317,322}[i%3]:i<18?307+6*(i%2):civilians[j%10];
   var t=Group(i<12?"DRSS patrol":i<18?"Medical":"Resident",default);
   var skin=Field(id,t,default,1).GetComponent<SkinnedMeshRenderer>();
   float stature=.952f+.019f*(i%5)+.012f*(j/10);
   t.localScale=new(.94f+.055f*(j/10)+.023f*(i%3),stature,1);
   var r=people[i]=new Resident{root=t,walk=new Hostile{body=skin,period=lengths[id],phase=i*.37f},
    home=(i<12?216:i<18?240:256)+j/2*4.3f,lane=(j%2==0?-1:1)*(8.8f+(j%3)*.53f),
    offset=Repeat(i*3.73f,9),rate=.82f+.08f*(i%5),kit=skin.sharedMaterials};
   var cap=t.gameObject.AddComponent<CapsuleCollider>();cap.radius=.26f;cap.height=1.78f;cap.center=Vector3.up*.89f;
   if(j==0)LabelAt(t,i<12?"DRSS   /   PATROL":i<18?"MEDICAL":"CIVILIANS   /   F10   Outfit",Vector3.up*2.28f,0);
   Daypack(r,i,id);Wardrobe(i);t.gameObject.SetActive(false);
  }
 }
 void Residents(Keyboard k,float dt){
  if(k.f9Key.wasPressedThisFrame&&ride==null)ResetAt(46);
  if(k.f10Key.wasPressedThisFrame){season=(season+1)%8;for(int i=18;i<43;i++)Wardrobe(i);}
  for(int index=0;index<people.Length;index++){
   var r=people[index];
   bool onDuty=settlement!=null&&(index<4||index==12||index==13||index>=18&&index<24);
   bool close=onDuty||settlement==null&&Abs(hero.position.z-r.home)<78&&Abs(hero.position.x-MainX(r.home))<85;
   if(r.root.gameObject.activeSelf!=close)r.root.gameObject.SetActive(close);
   if(!close)continue;
   if(r.health<=0){
    if((r.down-=dt)>0){r.root.rotation=Quaternion.Euler(-88,0,0);continue;}
    r.health=100;
   }
   if(onDuty)PostResident(r,index,dt);else{
   float u=Repeat(Time.time*r.rate+r.offset,9);
   float dir=u<4.5f?1:-1;
   float z=r.home+(PingPong(u,4.5f)-2.25f)*.66f;
   var p=new Vector3(MainX(z)+r.lane,0,z);p.y=land.SampleHeight(p);
   r.root.position=p;
   r.root.rotation=Quaternion.RotateTowards(r.root.rotation,Quaternion.LookRotation(new Vector3(MainX(z+.5f)-MainX(z),0,.5f)*dir),dt*360);
   r.walk.Animate(dt*r.rate*.74f);
   }
   if(r.bag){
    int n=r.anchors.Length;
    float f=Repeat(r.walk.phase/r.walk.period,1)*n;
    var a=r.anchors[(int)f%n];var b=r.anchors[((int)f+1)%n];
    r.bag.SetLocalPositionAndRotation(Vector3.Lerp(a.position,b.position,f-Floor(f)),Quaternion.Slerp(a.rotation,b.rotation,f-Floor(f)));
   }
  }
 }
}
