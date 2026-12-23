using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
public partial class Frontier{
 const int WorldKey=417;
 Plot settlement;
 bool Reserve(float x,float z){
  foreach(var p in posts)if(Abs(p.x-x)<82&&Abs(p.y-z)<85)return true;
  return Abs(z+1998)<46||Abs(z-1092)<46||Abs(z+726)<45;
 }
 void Fort(Lot b,Plot p){
  int paint=b.Pick(0x466564,0x84523e,0x607246,0x476179);
  void Wall(float x,float z,float width,float depth){
   b.Box(new(x,1.9f,z),new(width,4.24f,depth),cement,true);
   b.Box(new(x,3.82f,z),new(width+.13f,.49f,depth+.13f),paint);
   b.Box(new(x,.58f,z),new(width+.15f,.54f,depth+.15f),iron);
  }
  Wall(0,22,54,1);
  for(int s=-1;s<=1;s+=2){
   Wall(s*27,0,1,45);Wall(s*15.5f,-22,23,1);
   for(int i=-3;i<=3;i++)b.Box(new(27*s,2.2f,i*6),new(1.6f,4.9f,.47f),iron);
   b.Box(new(4.36f*s,3.65f,-22),new(1,7.5f,1.47f),iron,true);
   for(int j=0;j<7;j++)b.Box(new(s*4.36f,.46f+j*.66f,-22.76f),new(.91f,.264f,.037f),0xdab444,false,18*s);
   var t=Group("Shelter",new(14*s,.14f,10),b.root);
   var shell=new Lot(t,p.seed+s);
   var room=new Lot(Group("Quarters",default,t),p.seed+s+21);
   House(shell,s>0,1+(s>0?p.count%2:0),s<0?0:5,room);shell.Finish(district);room.Finish(district);
   var platform=new Vector3(s*21,0,-15);
   for(int j=0;j<4;j++){
    var leg=platform+new Vector3(j%2==1?1.65f:-1.65f,0,j<2?-1.65f:1.65f);
    b.Pole(leg,leg+Vector3.up*8,.13f,.11f,iron,5,true);
   }
   b.Box(platform+Vector3.up*5,new(4,.37f,4),wood,true);
   b.Box(platform+Vector3.up*5.63f,new(3.92f,1,3.93f),paint);
   b.Box(platform+Vector3.up*8,new(4.5f,.31f,4.5f),iron);
   b.Pole(platform+Vector3.up*8,platform+Vector3.up*13,.074f,.039f,steel);
   b.Box(platform+new Vector3(.78f,12.24f,0),new(1.55f,.91f,.04f),paint);
   for(int n=0;n<5;n++){
    var box=new Vector3(s*(13+n%3*1.7f),.62f,-14+n/3*1.6f);
    b.Box(box,new(1.5f,1.24f,1.4f),wood,true);
    foreach(int strap in new[]{-1,1})b.Box(box+Vector3.right*strap*.44f,new(.114f,1.29f,1.47f),iron);
   }
  }
  // Water point, raised mess awning, bunks and a contrasting muster path.
  b.Box(new(0,.016f,-4),new(5.96f,.062f,43),0x978875);
  for(int i=0;i<12;i++)for(int side=-1;side<=1;side+=2)
   b.Box(new(2.74f*side,.052f,-20+i*3.31f),new(.16f,.015f,1.66f),0xd2b76b);
  for(int side=-1;side<=1;side+=2){
   var pad=new Vector3(side*14,0,-5);
   for(int j=0;j<4;j++){
    var foot=pad+new Vector3(j%2==1?1.98f:-1.98f,0,j<2?-3:3);
    b.Pole(foot,foot+Vector3.up*3.15f,.068f,.062f,steel,5,true);
   }
   b.Box(pad+Vector3.up*3.13f,new(4.54f,.121f,6.55f),side<0?0x92623c:paint,false,3);
   for(int j=0;j<2;j++){
    var table=pad+Vector3.forward*(j*2.8f-1.44f);
    b.Box(table+Vector3.up*.86f,new(2.96f,.096f,1.1f),wood,true);
    for(int k=-1;k<=1;k+=2){
     b.Box(table+new Vector3(k*1.28f,.425f,0),new(.127f,.85f,.87f),steel);
     b.Box(table+new Vector3(0,.411f,k*.93f),new(2.92f,.164f,.39f),wood,true);
    }
   }
  }
  b.Pole(new(0,0,18),new(0,3.17f,18),1.79f,1.82f,paint,12,true);
  for(int j=0;j<4;j++)b.Pole(new(0,.24f+j*.93f,18),new(0,.36f+j*.93f,18),1.89f,1.89f,iron,12);
  b.Box(new(0,7.17f,-22),new(10.22f,1.3f,1.58f),paint,true);
  var sign=Group("Sector",new(0,7.18f,-22.82f),b.root).gameObject.AddComponent<TextMesh>();
  sign.text="DRSS  /  "+sectors[p.count].ToUpperInvariant()+"   "+(p.count+1).ToString("00");
  sign.anchor=TextAnchor.MiddleCenter;sign.characterSize=.086f;sign.fontSize=76;WorldText(sign);
  p.gate=Group("Sliding blast gate",new(0,0,-22),b.root);
  var doors=new Lot(p.gate,p.seed);
  doors.Box(new(0,2.64f,0),new(8,5.38f,.43f),paint,true);
  for(int i=-6;i<=6;i++)doors.Box(new(i*.61f,2.69f,-.23f),new(.119f,5.34f,.12f),iron);
  for(int i=0;i<3;i++)doors.Box(new(0,.31f+i*2.27f,-.33f),new(8,.151f,.13f),0xb79457);
  doors.Finish(district);p.lift=0;
 }
 void UpdatePost(Keyboard k,float dt){
  var pos=ride==null?hero.position:ride.root.position;
  Plot current=null;
  foreach(var site in forts)if(site.live&&(site.live.position-pos).sqrMagnitude<150*150){current=site;break;}
  if(settlement!=current){
   settlement=current;
   for(int j=44;j<subjects.Length;j++){
    var mob=subjects[j];
    mob.root.parent.gameObject.SetActive(current!=null);
    if(current==null)continue;
    mob.home=current.live.position+new Vector3((j%2==0?-1:1)*(8+(j-44)*2),0,-42-(j%3)*4);
    mob.root.parent.position=mob.home;
    ResetSubject(mob);mob.alert=0;
    mob.wind=mob.travel=0;mob.hitsLeft=0;mob.ring.gameObject.SetActive(false);
    mob.bolt.gameObject.SetActive(false);Constrain(mob,mob.home);
    mob.wait=1;mob.sense=34;
   }
  }
  if(current==null)return;
  var local=current.live.InverseTransformPoint(pos);
  bool open=Abs(local.x)<9&&Abs(local.z+22)<13;
  current.lift=MoveTowards(current.lift,open?1:0,dt*.83f);
  current.gate.localPosition=new(0,5.84f*SmoothStep(0,1,current.lift),-22);
 }
 readonly System.Collections.Generic.List<Plot> forts=new();
 void PostResident(Resident r,int i,float dt){
  bool guard=i<2;
  float u=PingPong(Time.time*r.rate*.72f+r.offset,6);
  float s=i%2==0?-1:1;
  Vector3 pos=guard?new Vector3(4.85f*s,0,-23.64f):new Vector3(s*(5.42f+u),0,i>=18?-9+(i-18)*1.69f:i>=12?3.2f:6.8f);
  r.root.position=settlement.live.TransformPoint(pos);
  float dir=Repeat(Time.time*r.rate*.72f+r.offset,12)<6?1:-1;
  r.root.rotation=Quaternion.RotateTowards(r.root.rotation,Quaternion.Euler(0,guard?180+Sin(Time.time*.52f)*17:s*dir*90,0),dt*245);
  if(!guard)r.walk.Animate(dt*.67f);
  else{
   Sentry(r,dt);
   r.walk.phase=r.walk.period*.24f;r.walk.Animate(0);
   if(!r.root.Find("Guard rifle")){
    var rifle=Group("Guard rifle",new(.195f,1.31f,.245f),r.root);
    Piece(rifle,"Stock",new(0,0,-.107f),new(.077f,.119f,.27f),wood);
    Piece(rifle,"Receiver",new(0,0,.134f),new(.078f,.129f,.34f),steel);
    Piece(rifle,"Mag",new(0,-.132f,.19f),new(.057f,.184f,.092f),dark,-12);
    Piece(rifle,"Barrel",new(0,.012f,.46f),new(.038f,.039f,.34f),dark);
    Piece(rifle,"Sight",new(0,.091f,.121f),new(.046f,.065f,.126f),dark);
    Pack(rifle);
   }
  }
 }
}