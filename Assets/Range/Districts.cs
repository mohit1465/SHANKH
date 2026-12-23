using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using static UnityEngine.Mathf;
public partial class Frontier {
 enum Site{Block,Hamlet,Grove,Crops,Wreck,Way,Post,Campus}
 sealed class Plot {
  public Site kind;public Vector3 p;public float angle,distance;public int seed,count,design,layout;
  public Transform live,room,gate;public float lift;
 }
 readonly List<Plot> map=new();
 Material district;
 Transform districts;
 Vector3 lastSurvey=Vector3.one*9999;
 readonly List<Plot> pending=new();
 void Mark(Site type,float x,float z,float angle,int count=1){
  map.Add(new Plot{kind=type,p=new(x,0,z),angle=angle,count=count,seed=map.Count*11747+21});
 }
 bool fleetCheck(float z){
  for(int i=40;i<fleet.Length;i++)if(Abs(fleet[i].root.position.z-z)<11)return false;
  return true;
 }
 readonly List<Vector3> structures=new();
 void Plan(){
  district=new Material(Resources.Load<Shader>("District"));subjectMaterials.Add(district);district.SetTexture("_Pavement",Resources.Load<Texture2D>("asphalt_02"));
  districts=Group("NCR | Districts",default);
  var rng=new System.Random(814);
  // Main street runs east-west, with blocks separated by north-south service lanes.
  for(int i=0;i<4;i++){
   float z=365+57*i;
   for(int j=-15;j<=15;j++){
    float x=-735+20*j;
    if(j%5==0)continue;
    if(j%5==2||j%5==-2)Mark(Site.Way,x+Sign(j)*10,z,90,100);
    for(int s=-1;s<=1;s+=2){
     if(rng.Next(11)==0){Mark(Site.Grove,x,z+s*15,0,5);continue;}
     Mark(Site.Block,x,z+s*14,s>0?0:180,rng.Next(1,i==1?6:4));
     if(rng.Next(5)==0)Mark(Site.Wreck,x,z+s*5.2f,76+rng.Next(29));
    }
   }
  }
  for(int j=-3;j<=3;j++)for(int i=0;i<4;i++)Mark(Site.Way,-735+100*j,335+60*i,0,60);
  for(int i=0;i<3;i++){
   float cx=i==0?895:i==1?-1510:1470;
   for(int j=-7;j<=7;j++){
    float x=cx+j*23,z=CrossZ(x);
    for(int s=-1;s<=1;s+=2){
     if((j+s+i)%6==0)Mark(Site.Grove,x,z+s*18,0,7);
     else Mark(Site.Hamlet,x,z+s*(15+rng.Next(5)),(s>0?0:180)+rng.Next(-11,12));
     if(j%3==1&&s<0)Mark(Site.Wreck,x,z-6.7f,rng.Next(55,124));
    }
   }
  }
  for(int j=0;j<9;j++){
   float z=-975+j*82;
   for(int i=0;i<9;i++){
    float x=315+85*i;
    if((i+2*j)%13==0&&i!=5){
     Mark(Site.Hamlet,x,z,0);Mark(Site.Wreck,x+10,z-12,26);
    }else Mark(Site.Crops,x,z,0);
   }
  }
  for(int j=0;j<15;j++)Mark(Site.Way,-250+100*j,-688,90,100);
  for(int j=0;j<20;j++)Mark(Site.Way,698,-990+j*80,0,80);
  // Forest canopy follows two ridges, giving way to scrub in the basin.
  for(int j=-37;j<=37;j++)for(int i=-37;i<=37;i++){
   float x=i*80,z=j*80,n=PerlinNoise(13+x*.0021f,9+z*.0021f);
   if(Reserve(x,z))continue;
   if(Abs(x-MainX(z))<66||Abs(z-CrossZ(x))<72)continue;
   if(Abs(x+735)<410&&Abs(z-435)<205||Abs(x-660)<480&&Abs(z+664)<440)continue;
   if(Abs(z+688)<50&&x>-350&&x<1270||Abs(x-698)<55&&z<560&&z>-1150)continue;
   if(Abs(z)<348&&Abs(x-MainX(z))<116)continue;
   int density=(z>875||x<-1240)?(int)(24+n*66):n>.56f?(int)(n*31):rng.Next(4);
   if(density>0)Mark(Site.Grove,x,z,0,density);
  }
  for(int j=-34;j<35;j++){
   float z=j*57;
   if(Abs(z-CrossZ(MainX(z)))<46||Abs(z+688)<52)continue;
   for(int s=-1;s<=1;s+=2){
    float x=MainX(z)+s*(z>=-205&&z<330?54:31);
    if(j%7==0||j==-3)Mark(Site.Hamlet,x,z,s*90);
    else Mark(Site.Grove,x,z,0,z>900?28:12);
    if(j%4==0&&Abs(z)>345&&fleetCheck(z))Mark(Site.Wreck,MainX(z)+s*8,z,17);
   }
  }
  for(int j=0;j<posts.Length;j++)Mark(Site.Post,posts[j].x,posts[j].y,0,j);
  foreach(int z in new[]{-1998,-726,1092}){
   for(int j=-26;j<=26;j++){
    float x=j*100;
    if(z==-726&&x>=-300&&x<=1100)continue;
    Mark(Site.Way,x,z,90,100);
    if(!Reserve(x,z+64)&&Abs(x-MainX(z))>100&&j%3==1)Mark(Site.Hamlet,x,z+23,0);
   }
  }
  Mark(Site.Way,-325,-688,90,50);
  foreach(int x in new[]{-350,1198})Mark(Site.Way,x,-707,0,40);
  int serial=0;
  map.RemoveAll(p=>{
   if(p.kind!=Site.Block&&p.kind!=Site.Hamlet)return false;
   var rot=Quaternion.Euler(0,p.angle,0);
   float low=float.MaxValue,high=float.MinValue;
   for(int i=-3;i<=3;i++)for(int j=-4;j<=3;j++){
    float y=land.SampleHeight(p.p+rot*new Vector3(i*2,0,j*2));
    low=Min(low,y);high=Max(high,y);
   }
   if(high-low>1.15f)return true;
   p.design=(serial*13+7)%20;p.layout=(serial/20+p.design*7)%12;serial++;
   structures.Add(p.p);return false;
  });
  // Civic strip south of Bawana. The two courtyards face the bus road.

  for(int i=0;i<2;i++){
   float x=-785+i*100;
   Mark(Site.Campus,x,270,180,6+i);
   for(int j=-3;j<=3;j++)for(int k=-1;k<=1;k++)structures.Add(new(x+9*j,0,275+k*9));
  }
  forts.AddRange(map.FindAll(p=>p.kind==Site.Post));
  Stream(true);
 }
 void Stream(bool force=false){
  var center=hero.position;center.y=0;
  if(force||(center-lastSurvey).sqrMagnitude>144){
   lastSurvey=center;pending.Clear();
   foreach(var plot in map){
    plot.distance=(plot.p-center).sqrMagnitude;
    float range=plot.kind switch{Site.Campus=>365,Site.Post=>320,Site.Block=>255,Site.Grove=>315,Site.Way=>380,Site.Crops=>238,_=>199};
    if(plot.live){
     if(plot.room&&plot.room.gameObject.activeSelf!=(plot.distance<51*51))
      plot.room.gameObject.SetActive(plot.distance<51*51);
     if(plot.distance>(range+53)*(range+53)){Destroy(plot.live.gameObject);plot.live=null;}
    }else if(plot.distance<range*range)pending.Add(plot);
   }
   pending.Sort((a,b)=>b.distance.CompareTo(a.distance));
  }
  double end=Time.realtimeSinceStartupAsDouble+.0026;
  while(pending.Count>0){
   int i=pending.Count-1;var plot=pending[i];
   if(Time.realtimeSinceStartupAsDouble>end&&plot.distance>45*45)break;
   pending.RemoveAt(i);Construct(plot);
  }
 }
 void Construct(Plot p){
  var point=p.p;point.y=land.SampleHeight(point);
  var t=p.live=Group(p.kind+" "+p.seed,point,districts);
  t.rotation=Quaternion.Euler(0,p.angle,0);var b=new Lot(t,p.seed);
  switch(p.kind){
   case Site.Campus:
    t.position+=Vector3.up*.21f;
    p.room=Group("Campus rooms",default,t);
    var interior=new Lot(p.room,p.seed+117);
    Campus(b,interior,p.count);
    interior.Finish(district);p.room.gameObject.SetActive(p.distance<51*51);
    break;
   case Site.Post:Fort(b,p);break;
   case Site.Block:case Site.Hamlet:
    float floor=.12f;
    for(int j=-1;j<=1;j++)for(int i=-1;i<=1;i++)floor=Max(floor,b.Ground(land,j*5.6f,i*5.2f)+.11f);
    t.position+=Vector3.up*floor;
    p.room=Group("Interior",default,t);
    var furnishings=new Lot(p.room,p.seed+2040);
    House(b,p.kind==Site.Block,p.count,p.design,furnishings,p.layout);
    furnishings.Finish(district);p.room.gameObject.SetActive(p.distance<51*51);
    break;
   case Site.Grove:
    float radius=p.count<=7?7:p.count<=28?16:38;
    var avoid=structures.FindAll(q=>(q-p.p).sqrMagnitude<6400);
    for(int i=0;i<p.count;i++){
     float x=b.R(-radius,radius),z=b.R(-radius,radius);
     Vector3 pos=p.p+new Vector3(x,0,z);
     bool occupied=false;
     foreach(var center in avoid)if((pos-center).sqrMagnitude<225){occupied=true;break;}
     if(occupied||Abs(pos.z+1998)<9||Abs(pos.z-1092)<9||Abs(pos.z+726)<9)continue;
     if(i==0&&p.count>20){
      float r=b.R(1.7f,5.5f);
      for(int n=0;n<4;n++){
       float dx=x+n*r*.71f,dz=z+b.R(-1,1);
       b.Rock(new(dx,b.Ground(land,dx,dz),dz),new(r,r*b.R(.56f,1.32f),r*.88f),b.Pick(0x72695b,0x817564,0x615e59),true);
       r*=.8f;
      }
      continue;
     }
     Tree(b,x,z,b.R(.65f,1.31f),point.z>890&&i%4!=0);
     for(int j=0;j<(i%3==0?2:1);j++)Weeds(b,x+b.R(-2,2),z+b.R(-2,2));
     if(i%3==1)b.Rock(new(x+1,b.Ground(land,x+1,z),z),new(1.3f,.92f,.98f),0x817969,true);
    }break;
   case Site.Crops:Farm(b);break;
   case Site.Wreck:Wreck(b);break;
   case Site.Way:Street(b,p);break;
  }
  b.Finish(district);
 }
 void Tree(Lot b,float x,float z,float h,bool pine){
  var p=new Vector3(x,b.Ground(land,x,z)-.32f,z);
  int bark=b.Pick(0x715443,0x54453b,0x655341);
  Vector3 top=p+new Vector3(b.R(-.61f,.61f),pine?7:4.58f,b.R(-.45f,.45f))*h;
  b.Pole(p,top,.29f*h,.114f*h,bark,6,true);
  bool dead=b.random.Next(8)==0;
  bool spreading=!pine&&b.random.Next(3)==1;
  if(h>1.01f){
   for(int i=0;i<3;i++){
    var radial=new Vector3(Cos(i*2.09f),0,Sin(i*2.09f));
    b.Pole(p+Vector3.up*h,p+radial*.95f*h,.19f*h,.061f*h,bark,4);
   }
  }
  for(int i=0;i<4;i++){
   float a=1.67f*i;
   var branch=Vector3.Lerp(p,top,.39f+i*.14f);
   var end=branch+new Vector3(Cos(a)*1.63f,1.52f,Sin(a)*1.65f)*h;
   if(!pine||dead)b.Pole(branch,end,.15f*h,.049f*h,bark,4);
   if(dead){
    b.Pole(end,end+new Vector3(.42f*Sin(a),.87f,.41f*Cos(a))*h,.057f,.011f,bark,4);
    continue;
   }
   if(spreading){
    var spray=end+new Vector3(1.52f*Cos(a),.62f,1.5f*Sin(a))*h;
    b.Pole(end,spray,.103f*h,.051f*h,bark,4);
    Crown(b,spray,h,0x566933);
    if(i%2==0)for(int n=0;n<3;n++){
     var knot=spray+new Vector3(.38f*n,-.22f,.52f)*h;
     b.Pole(knot,knot+new Vector3(-.14f,-b.R(1.3f,3.16f),.16f)*h,.24f*h,.072f*h,0x78813d,4);
    }
   }
   if(pine){
    if(i<2&&h>1)for(int k=0;k<3;k++){
     float turn=i+2.09f*k;
     var spray=branch+new Vector3(Cos(turn)*1.76f,-.54f,Sin(turn)*1.76f)*h;
     b.Pole(spray,spray+Vector3.up*1.27f*h,.89f*h,.018f,0x455b3b,5);
    }
    var lower=branch-Vector3.up*.55f*h;
    b.Pole(lower,lower+Vector3.up*3.6f*h,(2.45f-i*.34f)*h,.03f,b.Pick(0x334d3e,0x49634b,0x41533b),7);
    b.Pole(lower,lower-Vector3.up*.43f*h,(2.45f-i*.34f)*h,.18f,0x384633,7);
   }else Crown(b,end,h,b.Pick(0x596936,0x828745,0x647649,0x626638));
  }
  if(!dead&&!pine)Crown(b,top+Vector3.up*1.5f*h,h*1.2f,0x89944e);
 }
 void Crown(Lot b,Vector3 p,float h,int tint){
  var top=p+Vector3.up*1.59f*h;
  Vector3 a=default,c=default,firstA=default,firstC=default;
  for(int j=0;j<=7;j++){
   float angle=j*PI*2/7;
   var d=new Vector3(Cos(angle),0,Sin(angle))*h;
   var v=j==7?firstA:p+d*b.R(1.8f,2.47f)+Vector3.up*b.R(-.47f,.11f)*h;
   var u=j==7?firstC:p+d*b.R(1.17f,1.82f)+Vector3.up*b.R(.69f,1.15f)*h;
   if(j==0){firstA=v;firstC=u;}else{
    b.Face(a,c,u,v,tint);b.Face(top,u,c,c,tint);b.Face(p-Vector3.up*.77f*h,a,v,v,0x475332);
   }
   a=v;c=u;
  }
 }
 void Weeds(Lot b,float x,float z){
  var p=new Vector3(x,b.Ground(land,x,z)-.05f,z);
  for(int j=0;j<6;j++){
   var d=new Vector3(Cos(j),0,Sin(j));
   var end=p+d*b.R(.21f,.48f)+Vector3.up*b.R(.28f,.92f);
   var edge=Vector3.Cross(d,Vector3.up)*.108f;
   int c=b.Pick(0x768044,0x8e9149,0x556739);
   b.Face(p-edge,p+edge,end,end,c);b.Face(p+edge,p-edge,end,end,c);
  }
 }
 void Farm(Lot b){
  bool stubble=b.random.Next(5)==1;
  int crop=b.Pick(0x989544,0xbda661,0x81914d,0x91a055,0x80763f);
  // Raised earth ridges with uneven clusters of paired leaves, fallow strips and harvest gaps.
  for(int i=0;i<26;i++){
   float x=-34+i*2.68f;
   for(int j=-34;j<34;j+=4){
    var p=new Vector3(x,b.Ground(land,x,j),j);
    var q=new Vector3(x,b.Ground(land,x,j+4),j+4);
    Vector3 edge=Vector3.right*1.34f,h=Vector3.up*.168f;
    Vector3 Edge(Vector3 v,float sign){
     v+=sign*edge;v.y=b.Ground(land,v.x,v.z)+.05f;return v;
    }
    b.Face(Edge(p,-1),Edge(q,-1),q+h,p+h,0x76553a);
    b.Face(p+h,q+h,Edge(q,1),Edge(p,1),0x826244);
    if(i%9==0)continue;
    for(int k=0;k<6;k++){
     var a=Vector3.Lerp(p,q,(k+b.R(.1f,.9f))/6)+Vector3.right*b.R(-.49f,.49f);
     var tip=a+Vector3.up*b.R(.8f,1.47f)*(stubble?.32f:1);
     for(int leaf=-1;leaf<=1;leaf+=2){
      var side=new Vector3(.15f,.02f,.16f*leaf);
      var peak=tip+new Vector3(.22f*leaf,0,b.R(-.31f,.28f));
      b.Face(a-side,a+side,peak,peak,crop);
      b.Face(a+side,a-side,peak,peak,stubble?0xb69860:0x8b9244);
     }
    }
   }
  }
  if(stubble){
   for(int n=0;n<7;n++){
    float x=b.R(-30,30),z=b.R(-30,30);
    var p=new Vector3(x,b.Ground(land,x,z)+.8f,z);
    b.Pole(p-Vector3.right,p+Vector3.right,.91f,.91f,0xac8349,10,true);
    b.Pole(p-Vector3.right*.95f,p-Vector3.right*1.01f,.9f,.9f,0xbe9d59,10);
    for(int s=-1;s<=1;s+=2)b.Pole(p+Vector3.right*(s*.62f),p+Vector3.right*(s*.62f+.08f),.93f,.93f,wood,10);
   }
  }
  if(b.random.Next(6)==0||Abs(b.root.position.x-740)<1&&Abs(b.root.position.z+647)<1){
   var foot=new Vector3(-29,b.Ground(land,-29,-28),-28);
   for(int j=0;j<4;j++){
    var vec=new Vector3(j%2==0?1:-1,0,j<2?1:-1);
    b.Pole(foot+vec*1.7f-Vector3.up,foot+vec*1.45f+Vector3.up*9,.21f,.15f,cement,6,true);
    b.Pole(foot+vec*1.66f+Vector3.up,foot+new Vector3(-vec.x*1.45f,7,vec.z*1.45f),.084f,.085f,iron);
   }
   var tank=foot+Vector3.up*8;
   b.Pole(tank+Vector3.up*.05f,tank-Vector3.up*.17f,2,1.93f,iron,12);
   b.Pole(tank,tank+Vector3.up*1.68f,1.97f,3.6f,cement,12);
   b.Pole(tank+Vector3.up*1.68f,tank+Vector3.up*5.27f,3.6f,3.6f,0xb9b092,12);
   for(int j=0;j<3;j++)b.Pole(tank+Vector3.up*(1.76f+j*1.64f),tank+Vector3.up*(1.98f+j*1.64f),3.7f,3.7f,0x476665,12);
   b.Pole(tank+Vector3.up*5.26f,tank+Vector3.up*6,3.66f,.43f,cement,12);
  }
  for(int j=-35;j<36;j+=5){
   float y=b.Ground(land,j,35);
   b.Box(new(j,y+.48f,35),new(.13f,1.25f,.13f),wood);
   if(j<35)b.Box(new(j+2.5f,y+.76f,35),new(5.13f,.105f,.11f),wood);
  }
  for(int i=0;i<4;i++)Tree(b,36,b.R(-32,32),b.R(.68f,1),false);
 }
 void Street(Lot b,Plot p){
  float half=p.count*.5f;
  float w=p.p.z<0?3.45f:4.4f;
  for(float z=-half;z<half;z+=2){
   Vector3 V(float x,float k,float offset)=>new(x,b.Ground(land,x,k)+offset,k);
   float y=p.angle==90?.107f:.139f;
   b.Face(V(-w,z,y),V(-w,z+2,y),V(w,z+2,y),V(w,z,y),0x4a4c4c,true);
   if(p.seed%3!=0&&b.random.Next(6)<(p.seed%3==1?1:3)){
    float x=b.R(-w+.65f,w-.65f);
    var a=V(x,z,y+.008f);
    for(int k=0;k<(p.seed%3==1?2:6);k++){
     x+=b.R(-.28f,.28f);
     var end=V(x,z+.29f+k*.27f,y+.008f);
     var side=Vector3.right*b.R(.014f,.06f);
     b.Face(a-side,end-side,end+side,a+side,0x272525);
     a=end;
    }
   }
   if((z+half)%8==0)b.Face(V(-.07f,z,y+.017f),V(-.07f,z+2,y+.017f),V(.07f,z+2,y+.017f),V(.07f,z,y+.017f),0xd3bc82);
  }
  // Verge and power line follow the field road. Keep crossings and running lanes clear.
  if(p.angle==0&&p.p.x>600){
   Vector3 Top(float z)=>new(w+1.7f,b.Ground(land,w+1.7f,z)+7.51f,z);
   for(int j=-40;j<40;j+=40){
    var head=Top(j);
    b.Pole(head-Vector3.up*7.94f,head,.176f,.107f,cement,6,true);
    b.Box(head,new(2.43f,.164f,.159f),iron);
    for(int i=-1;i<=1;i++){
     var a=head+new Vector3(i,.24f,0);
     b.Pole(a-Vector3.up*.24f,a,.075f,.075f,0x76654f);
     for(int k=1;k<=7;k++){
      var end=Vector3.Lerp(head,Top(j+40),k/7f)+new Vector3(i,.24f-1.25f*Sin(k*PI/7),0);
      b.Pole(a,end,.025f,.025f,0x383c3b,3);a=end;
     }
    }
   }
  }
  if(p.p.z>200&&p.angle==90){
   for(int side=-1;side<=1;side+=2)for(int k=0;k<7;k++){
    float x=(w-b.R(.21f,.88f))*side,z=b.R(-43,43);
    if(Abs(z)<4)continue;
    var pos=new Vector3(x,b.Ground(land,x,z)+.113f,z);
    b.Box(pos,new(.085f,.008f,1.72f),0x333234,false,0,0,b.R(-32,32));
    for(int i=0;i<3;i++)b.Rock(pos+new Vector3(b.R(-.3f,.3f),.022f,b.R(-.9f,.9f)),new(.22f,.125f,.16f),b.Pick(0x676059,0x95604a,cement));
   }
  }
  if(p.angle==90)for(int j=-1;j<=1;j++){
   float z=j*29+8;
   var foot=new Vector3(-w-.52f,b.Ground(land,-w-.52f,z),z);
   b.Pole(foot,foot+Vector3.up*6,.133f,.069f,iron,6,true);
   b.Box(foot+new Vector3(.73f,6,0),new(1.62f,.089f,.088f),iron);
   LampSocket(b.root,foot+new Vector3(1.48f,5.75f,0),p.seed+j);
   b.Box(foot+new Vector3(1.48f,5.92f,0),new(.74f,.14f,.32f),0x908875);
  }
 }
 void Wreck(Lot b){
  var car=fleet[b.Pick(1,3,5,6,8,10,11,13,15,18,20,21)];
  var child=Group("Abandoned",new(0,-.113f,0),b.root);
  child.localRotation=Quaternion.Euler(b.R(-3,3),0,b.R(-8,8));
  var combine=new List<CombineInstance>();
  foreach(var f in car.root.GetComponentsInChildren<MeshFilter>()){
   if(f.name=="Distant body"||!f.sharedMesh||f.GetComponent<Renderer>().sharedMaterial!=livery)continue;
   var m=car.root.worldToLocalMatrix*f.transform.localToWorldMatrix;
   if(f.name=="Bonnet")m*=Matrix4x4.Rotate(Quaternion.Euler(-39,0,0));
   combine.Add(new CombineInstance{mesh=f.sharedMesh,transform=m});
  }
  var mesh=new Mesh();mesh.CombineMeshes(combine.ToArray());
  child.gameObject.AddComponent<Remains>().meshes.Add(mesh);
  child.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
  var renderer=child.gameObject.AddComponent<MeshRenderer>();renderer.sharedMaterial=livery;
  var tint=new MaterialPropertyBlock();tint.SetColor("_BaseColor",new Color(.54f,.447f,.375f));renderer.SetPropertyBlock(tint);
  Solid(child,new(0,.89f,0),new(car.width*1.82f,1.15f,car.length*1.87f));
  for(int i=0;i<18;i++)Weeds(b,b.R(-1.66f,1.66f),b.R(-3,3));
 }
}
