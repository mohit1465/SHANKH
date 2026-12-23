using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using static UnityEngine.Mathf;
public partial class Frontier{
 readonly List<Rigidbody> salvage=new();
 Rigidbody carried;
 float carryYaw,heldAngle;
 void Stock(){
  string[] names={"Timber board","River stone","Glass bottle","Fuel can","Radio","Tool case","Traffic marker","Brick"};
  for(int site=0;site<3;site++)for(int i=0;i<names.Length;i++){
   var p=Pad(site==0?0:site==1?20:30,true);
   p.x=MainX(p.z)+6.8f+(i%2)*.91f;p.z+=i/2*1.07f-1.6f;
   p.y=land.SampleHeight(p)+.48f;
   var t=Group(names[i],p);
   void Part(Vector3 center,Vector3 size,int color)=>Piece(t,"Detail",center,size,color);
   Vector3 box;
   switch(i){
    case 0:
     box=new(.18f,.067f,1.03f);Part(default,box,0x986339);
     for(int j=-1;j<=1;j+=2)Part(new(0,.032f,j*.39f),new(.17f,.01f,.035f),steel);break;
    case 1:
     box=new(.27f,.19f,.31f);Part(default,box,0x646053);
     Piece(t,"Flake",new(.013f,.057f,0),box*.81f,0x817d69,19).localRotation=Quaternion.Euler(17,21,7);break;
    case 2:
     box=new(.119f,.374f,.119f);
     Part(new(0,-.046f,0),new(.117f,.276f,.117f),0x235547);
     Part(new(0,.135f,0),new(.05f,.11f,.05f),0x235547);
     Part(new(0,.177f,0),new(.056f,.026f,.056f),0xb55437);
     Part(new(0,-.051f,0),new(.122f,.104f,.122f),0xe5cb97);break;
    case 3:
     box=new(.33f,.4f,.158f);Part(Vector3.down*.028f,new(.33f,.344f,.158f),0x823824);
     Part(new(0,.164f,0),new(.184f,.058f,.069f),dark);
     for(int s=-1;s<=1;s+=2)Piece(t,"Rib",new(0,-.038f,-.078f),new(.028f,.324f,.019f),0xaa5432).localRotation=Quaternion.Euler(0,0,s*39);break;
    case 4:
     box=new(.163f,.224f,.084f);Part(default,box,dark);Part(new(0,.052f,-.045f),new(.125f,.066f,.01f),0x8caa80);
     for(int j=0;j<4;j++)Part(new(0,-.018f-j*.02f,-.046f),new(.129f,.01f,.01f),steel);break;
    case 5:
     box=new(.437f,.218f,.274f);Part(default,box,0x47553e);Part(Vector3.up*.052f,new(.448f,.035f,.278f),dark);
     for(int j=-1;j<=1;j+=2)Part(new(j*.125f,.04f,-.143f),new(.04f,.076f,.018f),0xb7a578);break;
    case 6:
     box=new(.29f,.38f,.29f);Part(Vector3.down*.164f,new(.29f,.05f,.29f),dark);
     for(int j=0;j<7;j++){float d=.211f-j*.024f;Part(Vector3.up*(j*.046f-.118f),new(d,.049f,d),j==3||j==4?0xffefcc:0xd45524);}break;
    default:box=new(.26f,.083f,.126f);Part(default,box,0x9f5236);break;
   }
   Pack(t);
   t.gameObject.AddComponent<BoxCollider>().size=box;
   var rb=t.gameObject.AddComponent<Rigidbody>();rb.mass=new[]{2.1f,3f,.52f,3.5f,.6f,4f,.78f,1.6f}[i];
   rb.interpolation=RigidbodyInterpolation.Interpolate;rb.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
   salvage.Add(rb);
  }
 }
 bool Carry(Keyboard k,Mouse m,Quaternion q){
  var ray=lens.ViewportPointToRay(new(.5f,.5f,0));
  if(overhead)ray=new Ray(hero.position+hero.forward*1.6f+Vector3.up*3,Vector3.down);
  bool picking=!carried;
  if(!carried){
   if(!Physics.Raycast(ray,out var h,23,~4,QueryTriggerInteraction.Ignore)||!h.rigidbody||!salvage.Contains(h.rigidbody)||Vector3.Distance(h.point,hero.position)>3.2f)return false;
   prompt="F    Pick up    "+h.rigidbody.name;
   if(!k.fKey.wasPressedThisFrame)return false;
   carried=h.rigidbody;carryYaw=heldAngle=0;carried.GetComponent<BoxCollider>().enabled=false;carried.interpolation=RigidbodyInterpolation.None;carried.isKinematic=true;carried.gameObject.layer=2;
   NormalShadow();gun.gameObject.SetActive(false);loading=false;flash=0;trail.enabled=pulse.enabled=false;
  }
  prompt=carried.name+"    F  Place    LMB  Throw    Wheel  Rotate    X  Drop";
  float wheel=m.scroll.ReadValue().y;
  if(wheel!=0)carryYaw=Clamp(carryYaw+Sign(wheel)*10,-85,85);
  heldAngle=MoveTowards(heldAngle,carryYaw,Time.deltaTime*105);
  var box=carried.GetComponent<BoxCollider>().size*.5f;
  var rot=Quaternion.Euler(0,yaw+heldAngle,0);
  var from=first?transform.position:chest.position;
  var hold=from+(overhead?hero.rotation:q)*new Vector3(0,first?-.19f:-.085f,box.z>.45f?.68f:.49f);
  if(Physics.BoxCast(from,box,(hold-from).normalized,out var wall,rot,(hold-from).magnitude,~4,QueryTriggerInteraction.Ignore))
   hold=from+(hold-from).normalized*Max(.14f,wall.distance-.02f);
  carried.transform.SetPositionAndRotation(hold,rot);
  left.gameObject.SetActive(first);right.gameObject.SetActive(first);
  for(int i=0;i<2;i++){
   float width=Min(.26f,Abs(Cos(heldAngle*Deg2Rad))*box.x+Abs(Sin(heldAngle*Deg2Rad))*box.z);
   var hand=hold+hero.right*(i==0?-1:1)*width-Vector3.up*Min(.08f,box.y*.4f);
   if(first)BindView(i,hand,hero.rotation,1);Reach(i,hand,hero.rotation);
  }
  if(!picking&&k.fKey.wasPressedThisFrame){
   if(!Physics.Raycast(ray,out var ground,24,~4,QueryTriggerInteraction.Ignore)||Vector3.Distance(ground.point,hero.position)>3.4f||ground.normal.y<.57f){
    prompt="Aim at a nearby level surface    F  Place    X  Drop";return true;
   }
   rot=Quaternion.FromToRotation(Vector3.up,ground.normal)*rot;
   var pos=ground.point+ground.normal*(box.y+.025f);
   if(Physics.Linecast(first?transform.position:chest.position,pos,~4,QueryTriggerInteraction.Ignore)||Physics.CheckBox(pos,box,rot,~4,QueryTriggerInteraction.Ignore)||Vector3.ProjectOnPlane(pos-hero.position,Vector3.up).magnitude<.34f+box.magnitude){
    prompt="Placement blocked    X  Drop";return true;
   }
   ReleaseProp(pos,rot,default);
  }else if(m.leftButton.wasPressedThisFrame||k.xKey.wasPressedThisFrame){
   var dir=overhead?hero.forward:ray.direction;
   var pos=hero.position+Vector3.up*1.31f+hero.forward*(.39f+box.magnitude);
   if(Physics.BoxCast(hero.position+Vector3.up*1.31f,box,hero.forward,out _,rot,.39f+box.magnitude,~4,QueryTriggerInteraction.Ignore)){
    prompt="Move away from the obstacle";return true;
   }
   ReleaseProp(pos,rot,k.xKey.wasPressedThisFrame?default:dir*(15/Sqrt(carried.mass)) +Vector3.up*2);
  }
  return true;
 }
 void ReleaseProp(Vector3 p,Quaternion rotation,Vector3 force){
  carried.position=p;carried.rotation=rotation;carried.gameObject.layer=0;carried.isKinematic=false;carried.GetComponent<BoxCollider>().enabled=true;carried.interpolation=RigidbodyInterpolation.Interpolate;
  carried.linearVelocity=force;carried.angularVelocity=Vector3.Cross(force,Vector3.up)*.41f;
  carried=null;delay=.3f;gun.gameObject.SetActive(true);
  left.gameObject.SetActive(false);right.gameObject.SetActive(false);
 }
}
