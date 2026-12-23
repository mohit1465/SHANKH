using UnityEngine;
using static UnityEngine.Mathf;
public partial class Frontier{
 sealed class Subject{
  public bool wild;public Mesh original,cut;public int[] surface;
  public byte[] zones;
  public readonly int[] trauma=new int[6];
  public int lost;
  public GameObject fragments;
  public Transform root,model,ring,bolt;public float revive;public GameObject corpse;public float travel;public Hostile motion;public Transform[] legs;
  public int id,hits,max,hitsLeft;public float tick;public float alert,sense,clock,wind,wait,period,radius;public Vector3 home,mark;public string name;
 }
 readonly Subject[] subjects=new Subject[50];
 readonly string[] bosses={"Riot marshal","The Ram","Warden","Spine queen","Signalman","Burrower","Surgeon","Hive","Enforcer","Devourer"};
 readonly string[] abilities={"Shield bash","Charge","Triple volley","Venom pool","Suppressive fire","Quake","Drain","Spore burst","Hammer","Pull"};
 Transform enclosure;
 readonly int[] strains={204,48,206,207,51,208,209,210,211,54,212,213,216,217,218,219,220,221,222,205};
 readonly string[] calls={"Hollow","Patrol","Cook","Surgeon","Crawler","Mason","Clerk","Rifleman","Rancher","Hazmat","Runner","Medic","Welder","Sentry","Courier","Widow","Officer","Baker","Blue guard","Biter"};
 void Pen(int slot){
  bool wild=slot>=44;
  int i=wild?new[]{2,20,8,22,11,24}[slot-44]:slot;
  var p=Pad(i,true);var pen=Group("Isolation "+(i+1),p);
  if(wild)pen.gameObject.SetActive(false);else if(!enclosure){
   enclosure=Group("Steel mesh",default,pen);
   for(int side=-1;side<=1;side+=2){
    for(int j=0;j<3;j++){
     var y=.24f+j*.91f;
     if(side<0)Piece(enclosure,"Rail",new(side*3.52f,y,0),new(.07f,.063f,7.1f),steel);
     else for(int end=-1;end<=1;end+=2)Piece(enclosure,"Rail",new(3.52f,y,end*2.17f),new(.07f,.063f,2.72f),steel);
     Piece(enclosure,"Rail",new(0,y,side*3.52f),new(7.1f,.063f,.07f),steel);
    }
    for(int j=-7;j<=7;j++){
     var size=j%7==0?.09f:.024f;
     if(side<0||Abs(j)>1)Piece(enclosure,"Post",new(side*3.52f,1,j*.5f),new(size,2.45f,size),steel);
     Piece(enclosure,"Post",new(j*.5f,1,side*3.52f),new(size,2.45f,size),steel);
    }
    if(side<0)Solid(enclosure,new(-3.52f,1,0),new(.08f,2.6f,7.1f));
    else for(int end=-1;end<=1;end+=2)Solid(enclosure,new(3.52f,1,end*2.17f),new(.08f,2.6f,2.72f));Solid(enclosure,new(0,1,side*3.52f),new(7.1f,2.6f,.08f));
   }
   Pack(enclosure);

   enclosure.gameObject.layer=8;
  }else Instantiate(enclosure,pen,false);
  var a=subjects[slot]=new Subject{wild=wild,id=i,home=p,sense=6.5f+(i*17%41)*.177f,clock=i*.71f,period=.6f+(i%5)*.115f};
  a.name=i>=40?new[]{"Feral wolf","Rabid hound","Ash fox","Blight cat"}[i-40]:i>=30?bosses[i-30]:(i<20?calls[i]:"Parasite "+(i%10+1));
  if(!wild)LabelAt(pen,(i+1).ToString("00")+"   "+a.name,new(3.55f,2.49f,0),-90);
  a.root=Group(a.name,default,pen);bool boss=i>=30&&i<40,creature=i>=20&&i<40&&(!boss||i%2==1);
  a.max=a.hits=boss?490+(i-30)*36:creature?110:95;
  a.model=Group("Pose",default,a.root);a.model.localScale=Vector3.one*(boss?1.37f:.94f+.023f*(i%6));
  if(creature){
   int dye=new[]{0x513444,0x506047,0x684133,0x353848,0x563d25}[i%5];
   var shell=Group("Carapace",default,a.model);
   for(int j=0;j<6;j++){
    float w=.45f+.44f*Sin(j*.65f);
    Piece(shell,"Scale",new(0,.52f+.07f*Sin(j),.44f-j*.19f),new(w,.5f,.26f),j%2==0?dye:dark,9*j);
    Piece(shell,"Spur",new(0,.85f,.4f-j*.19f),new(.08f,.24f+.13f*Cos(i+j),.09f),0xc4b483,-32);
   }
   for(int s=-1;s<=1;s+=2){
    Piece(shell,"Mandible",new(s*.17f,.37f,.69f),new(.086f,.14f,.46f),0xb49e71,26).localRotation=Quaternion.Euler(26,-s*17,0);
    for(int j=0;j<3;j++)Piece(shell,"Eye",new(s*(.063f+j*.073f),.61f,.58f-j*.045f),new(.064f,.085f,.06f),0xff672e);
   }
   Pack(shell);
   a.legs=new Transform[6+2*(i%3)];
   for(int j=0;j<a.legs.Length;j++){
    int s=j%2==0?1:-1;var t=a.legs[j]=Group("Leg",new(.23f*s,.53f,.4f-(j/2)*.83f/(a.legs.Length/2-1)),a.model);
    Piece(t,"Femur",new(.23f*s,.083f,0),new(.53f,.078f,.088f),dye).localRotation=Quaternion.Euler(0,0,22*s);
    Piece(t,"Tibia",new(.57f*s,-.18f,0),new(.075f,.78f,.071f),dark).localRotation=Quaternion.Euler(0,0,18*s);
   }
   Solid(a.root,new(0,.59f,0),new(1.26f,1.25f,1.55f));
  }else{
   int id=i>=40?223+i-40:boss?(i%3==2?54:48):strains[i];
   var t=Field(id,a.model,default,1);
   a.motion=new Hostile{body=t.GetComponent<SkinnedMeshRenderer>(),period=lengths[id],phase=i*.37f};
   a.original=a.motion.body.sharedMesh;
   if(id>=204&&id<=222)a.zones=Resources.Load<TextAsset>("Subjects/"+id+"_zones")?.bytes;
   if(i<20&&!wild){
    a.root.gameObject.layer=8;
    a.surface=a.original.triangles;
    EnsureZones(a);
   }
   var block=new MaterialPropertyBlock();block.SetColor("_BaseColor",Color.HSVToRGB(Repeat(i*.128f,1),.24f,.83f));if(id<200)a.motion.body.SetPropertyBlock(block);
   if(i>=40){
    var bounds=a.motion.body.sharedMesh.bounds;
    Solid(a.root,bounds.center*a.model.localScale.y,Vector3.Scale(bounds.size,new(1.25f,1,1))*a.model.localScale.y);
    a.hits=a.max=65+(43-i)*11;
   }else{
   float h=(id==51?.85f:1.78f)*a.model.localScale.y;
   Solid(a.root,new(0,h*.5f,0),new(.8f,h,id==51?1.51f:.76f));
   }
   if(boss)for(int s=-1;s<=1;s+=2)Piece(a.model,"Pauldron",new(.289f*s,1.39f,0),new(.34f,.24f,.43f),i==30?0x845430:steel);
  }
  if(boss){
   var crest=Group("Mutation",default,a.model);
   float y=creature?.67f:1.3f;
   for(int j=0;j<3+i%5;j++){
    float angle=360f*j/(3+i%5);
    Vector3 v=Quaternion.Euler(0,angle,0)*Vector3.forward;
    var spike=Piece(crest,"Spine",v*(creature?.38f:.265f)+Vector3.up*y,new(.087f,.1f,.37f+.17f*Sin(j*3+i)),i%3==0?0xb9965b:0x7a3530);
    spike.localRotation=Quaternion.Euler(-31-i%4*11,angle,0);
   }
   Pack(crest);
  }
  a.bolt=Piece(pen,"Attack",default,Vector3.one*.17f,i%2==0?0xffad36:0xafd552);a.bolt.gameObject.SetActive(false);
  a.root.GetComponent<Collider>().isTrigger=true;
  a.ring=Group("Warning",default,pen);
  for(int j=0;j<20;j++){
   var q=Quaternion.Euler(0,18*j,0);
   Piece(a.ring,"Edge",q*Vector3.forward,new(.29f,.035f,.047f),0xe24b25).localRotation=q;
  }
  Pack(a.ring);a.ring.gameObject.SetActive(false);
 }
 void Constrain(Subject a,Vector3 p){
  if(a.wild&&settlement!=null){
   var center=settlement.live.position;
   p.x=Clamp(p.x,center.x-35,center.x+35);p.z=Clamp(p.z,center.z-69,center.z-23.85f);
  }else{
  p.x=Clamp(p.x,a.home.x-2.42f,a.home.x+2.42f);p.z=Clamp(p.z,a.home.z-2.35f,a.home.z+2.35f);}
  p.y=land.SampleHeight(p);a.root.position=p;
 }
 float poison,stun;
 void ResetSubject(Subject a){
    if(a.cut){a.motion.body.sharedMesh=a.original;a.surface=a.original.triangles;Destroy(a.cut);a.cut=null;}
    if(a.fragments)Destroy(a.fragments);
    System.Array.Clear(a.trauma,0,6);a.lost=0;
    if(a.corpse)Destroy(a.corpse);
    a.travel=0;a.bolt.gameObject.SetActive(false);
    a.root.gameObject.SetActive(true);a.hits=a.max;a.wind=0;a.hitsLeft=0;a.wait=1;a.ring.gameObject.SetActive(false);Constrain(a,a.home);
 }
 void Encounters(float dt,bool reset){
  float nearest=15;stun-=dt;if(reset){hp=100;poison=stun=0;}
  if(poison>0){hp-=dt*3;poison-=dt;}
  bool safe=settlement!=null&&hero.position.z>settlement.live.position.z-23&&Abs(hero.position.x-settlement.live.position.x)<27;
  foreach(var a in subjects){
   if(a.wild&&settlement==null)continue;
   if(a.alert>0)a.alert-=dt;
   if(!a.wild&&!reset&&a.hits>0&&(a.home-hero.position).sqrMagnitude>110*110){
    if(a.root.parent.gameObject.activeSelf)a.root.parent.gameObject.SetActive(false);
    continue;
   }
   if(!a.wild&&!a.root.parent.gameObject.activeSelf)a.root.parent.gameObject.SetActive(true);
   if(reset||a.hits<=0&&(a.revive-=dt)<=0){
    ResetSubject(a);}
   if(a.hits>0&&ride!=null&&Abs(ride.speed)>3){
    var local=ride.root.InverseTransformPoint(a.root.position);
    if(Abs(local.x)<ride.width+.27f&&Abs(local.z)<ride.length+.23f&&Abs(local.y)<1.52f){
     var n=ride.root.forward*Sign(ride.speed);
     var p=ride.root.TransformPoint(new(Clamp(local.x,-ride.width,ride.width),.73f,Sign(ride.speed)*ride.length));
     Scar(ride,p,n,0x631c19,.47f);Wound(a,new RaycastHit{point=p,normal=n},155,n,0);
    }
   }
   if(a.hits<=0||reset||ride!=null){a.bolt.gameObject.SetActive(false);a.travel=0;a.hitsLeft=0;a.wind=0;a.ring.gameObject.SetActive(false);continue;}
   Vector3 d=hero.position-a.root.position;d.y=0;float dist=d.magnitude;
   if(dist>46){a.bolt.gameObject.SetActive(false);a.travel=0;a.hitsLeft=0;a.wind=0;a.ring.gameObject.SetActive(false);continue;}
   int i=a.id;bool active=(dist<a.sense||a.alert>0)&&ride==null&&!(a.wild&&safe),boss=i>=30&&i<40;
   float gait=i>=40?2.75f:.98f+(i*7%17)*.071f;
   if((a.lost&48)!=0)gait*=.53f;
   a.clock+=dt*gait*(active?3:1);a.wait-=dt;
   if(dist<nearest&&ride==null){nearest=dist;prompt=a.name+"   "+a.hits+" HP   /   "+a.sense.ToString("F1")+" m   /   "+(a.wind>0?(boss?abilities[i-30]:"Strike"):active?"ALERT":"Idle");}
   if(a.wind>0){
    a.wind-=dt;
    if(a.wind<=0){
     a.ring.gameObject.SetActive(false);a.wait=boss?1.9f:1.36f;
     if(i==31||i==35||i>=20&&i<30||i>=40)Constrain(a,a.mark);
     a.hitsLeft=i==32?3:i==34?5:1;
     a.tick=0;
    }
   }else{
    var step=active?d.normalized:new Vector3(Cos(a.clock*.41f),0,Sin(a.clock*.41f));
    if(step.sqrMagnitude>.01f)a.root.rotation=Quaternion.Slerp(a.root.rotation,Quaternion.LookRotation(step),dt*6);
    if(!active||dist>1.4f)Constrain(a,a.root.position+step*dt*(active?gait:.36f));
    float range=i switch{30=>2.95f,31=>5.5f,36=>4.7f,38=>3.92f,_=>boss?a.sense:i>=20?5.6f:2.13f};
    if(active&&a.wait<=0&&dist<range){
     a.wind=boss?1.12f:a.period;
     a.mark=hero.position;a.radius=boss?(i==35?3.2f:i==37?2.55f:i==34?.87f:1.56f):1.04f;
     a.ring.position=a.mark+Vector3.up*.073f;a.ring.localScale=new(a.radius,1,a.radius);a.ring.gameObject.SetActive(true);
    }
   }
   a.tick-=dt;
   if(a.hitsLeft>0&&a.tick<=0&&a.travel<=0){
    a.travel=.24f;
    a.bolt.gameObject.SetActive(boss||i>=20&&i<30);
   }
   if(a.travel>0){
    a.travel=Max(0,a.travel-dt);
    float t=1-a.travel/.24f;
    a.bolt.position=Vector3.Lerp(a.root.position+Vector3.up*(boss?1.5f:.56f),a.mark+Vector3.up*.77f,t)+Vector3.up*Sin(t*PI)*(i==33||i==37?1.6f:0);
    if(a.travel==0){
    a.bolt.gameObject.SetActive(false);
    a.hitsLeft--;a.tick=.29f;
    if(active&&Vector3.Distance(hero.position,a.mark)<a.radius){
     hp-=boss?(i==34?4:i==32?7:19):(a.lost&12)!=0?4:8;
     if(i==33||i==37)poison=3;
     if(i==38)stun=.63f;
     if(i==36)a.hits=Min(a.max,a.hits+52);
     if(i==30||i==31||i==39)feet.Move(d.normalized*(i==39?-1.75f:1.4f));
    }
   }
   }
   float strike=a.wind>0?Sin(PI*Clamp01(a.wind/(boss?1.12f:a.period))):0;
   float sweep=i%4==0?33:i%4==1?-17:0;
   a.model.localRotation=Quaternion.Euler(strike*(i%2==0?-23:29),Sin(a.clock)*4+sweep*strike,Sin(a.clock*.72f)*(i%6+1)+strike*((i%7)-3)*5);
   a.model.localPosition=new(0,strike*(i==35?.74f:i>=20?.29f:.06f),.18f*strike);
   if(a.wind>0&&(i==31||i>=20&&i<30||i>=40))Constrain(a,Vector3.MoveTowards(a.root.position,a.mark,dt*(i==31?7:4)));
   if(a.motion!=null)a.motion.Animate(dt*gait*(active?1:.18f));
   else for(int j=0;j<a.legs.Length;j++){
    float phase=a.clock*3.6f+j*2.37f;
    a.legs[j].localRotation=Quaternion.Euler(0,Sin(phase)*22,(j%2==0?1:-1)*(Max(0,Cos(phase))*18+strike*25));
   }
  }
  if(hp<=0){poison=stun=0;ResetAt(0);}
 }
}
