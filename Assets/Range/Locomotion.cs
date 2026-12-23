using UnityEngine;
using static UnityEngine.Mathf;
public partial class Frontier{
 int view;
 bool overhead=>view==2;
 float strideAngle,pelvisDrop;
 Vector3[] locks=new Vector3[2],normals={Vector3.up,Vector3.up};
 readonly float[] contacts=new float[2];

 static void Solve(Transform a,Transform b,Transform c,Vector3 target,Vector3 pole){
  Vector3 d=target-a.position;
  if(d.sqrMagnitude<.000001f)return;
  if(Vector3.Cross(d.normalized,pole).sqrMagnitude<.001f)pole=b.position-a.position;
  float u=(b.position-a.position).magnitude,v=(c.position-b.position).magnitude;
  float r=Clamp(d.magnitude,Abs(u-v)+.002f,u+v-.001f),x=(u*u+r*r-v*v)/(2*r);
  Vector3 hinge=d.normalized*x+Vector3.ProjectOnPlane(pole,d).normalized*Sqrt(Max(0,u*u-x*x));
  a.rotation=Quaternion.FromToRotation(b.position-a.position,hinge)*a.rotation;
  b.rotation=Quaternion.FromToRotation(c.position-b.position,a.position+d.normalized*r-b.position)*b.rotation;
 }
 readonly float[] correction=new float[2];
 void ResetFeet(){strideAngle=pelvisDrop=contacts[0]=contacts[1]=correction[0]=correction[1]=0;normals[0]=normals[1]=Vector3.up;}
 void Plant(float dt,Vector3 v){
  float blend=1-Exp(-19*Min(dt,.08f));
  var local=hero.InverseTransformDirection(v);
  float turn=Atan2(local.x*(local.z<-.12f?-1:1),Max(.3f,Abs(local.z)))*Rad2Deg;
  strideAngle=Lerp(strideAngle,Clamp(turn,-68,68),blend);
  var pelvis=joints[1];var torso=joints[2];var rot=torso.rotation;
  pelvis.rotation=Quaternion.AngleAxis(strideAngle,Vector3.up)*pelvis.rotation;
  torso.rotation=Quaternion.AngleAxis(strideAngle*.23f,Vector3.up)*rot;
  float drop=0;
  for(int s=0;s<2;s++){
   var foot=joints[35+s*4];var toe=joints[36+s*4];var p=foot.position;
   float sole=Min(p.y-.134f,toe.position.y-.043f);
   float lift=sole-hero.position.y;
   float weight=0,offset=0;
   if(feet.isGrounded&&Physics.Raycast(p+Vector3.up*.34f,Vector3.down,out var h,1.12f,~4,QueryTriggerInteraction.Ignore)&&h.normal.y>.57f){
    float ground=h.point.y;
    if(Physics.Raycast(toe.position+Vector3.up*.31f,Vector3.down,out var end,.8f,~4,QueryTriggerInteraction.Ignore)&&Abs(end.point.y-ground)<.19f)
     ground=Max(ground,end.point.y-.014f);
    weight=1-SmoothStep(0,1,InverseLerp(.019f,.11f,lift));
    offset=Clamp(ground-sole,-.105f,.128f);
    normals[s]=Vector3.Slerp(normals[s],h.normal,blend);
   }
   contacts[s]=Lerp(contacts[s],weight,blend);
   correction[s]=Lerp(correction[s],offset*weight,blend);
   // Keep horizontal motion and knee plane from the source clip.
   locks[s]=p+Vector3.up*correction[s];
   if(Abs(local.x)>.1f){
    float side=InverseLerp(.45f,.95f,Abs(local.normalized.x));
    var arc=hero.InverseTransformPoint(p);
    var target=hero.TransformPoint(new Vector3((s==0?-1:1)*.146f+Sin(phase*2*PI+s*PI)*.235f*Sign(local.x),arc.y,arc.z*.26f));
    locks[s]=Vector3.Lerp(locks[s],target,side);
   }
   drop=Min(drop,correction[s]);
  }
  pelvisDrop=Lerp(pelvisDrop,drop,blend);
  pelvis.position+=Vector3.up*(pelvisDrop-Min(stance,.54f));
  float prone=InverseLerp(.5f,1.05f,stance);
  pelvis.position-=Vector3.up*.19f*prone;
  torso.rotation=Quaternion.AngleAxis(stance*63,hero.right)*torso.rotation;
  for(int s=0;s<2;s++)locks[s]-=hero.forward*prone*(.65f+.086f*Sin(phase*2*PI+PI*s));
  if(!feet.isGrounded)joints[33].rotation=Quaternion.AngleAxis(-flight*23,hero.right)*joints[33].rotation;
  for(int s=0;s<2;s++){
   int i=33+s*4;var foot=joints[i+2];
   var facing=foot.rotation;
   Vector3 pole=joints[i+1].position-joints[i].position;
   var axis=(foot.position-joints[i].position).normalized;
   // Bias toward the forward hemisphere near full extension to prevent knee flips.
   var forward=Vector3.ProjectOnPlane(hero.forward,axis).normalized;
   pole=Vector3.ProjectOnPlane(pole,axis);
   pole+=forward*Max(.018f,.045f-Vector3.Dot(pole,forward));
   float influence=SmoothStep(0,1,Abs(correction[s]-pelvisDrop)/.012f);
   influence=Max(influence,Clamp01(stance*5),InverseLerp(.5f,.94f,Abs(local.normalized.x)));
   if(influence>0){
    var hip=joints[i].localRotation;var knee=joints[i+1].localRotation;
    Solve(joints[i],joints[i+1],foot,locks[s],pole);
    joints[i].localRotation=Quaternion.Slerp(hip,joints[i].localRotation,influence);
    joints[i+1].localRotation=Quaternion.Slerp(knee,joints[i+1].localRotation,influence);
   }
   foot.rotation=Quaternion.Slerp(Quaternion.identity,Quaternion.FromToRotation(Vector3.up,normals[s]),contacts[s])*facing;
  }
 }
 void FitGrip(Vector3 support){
  for(int j=0;j<5;j++){
   int s=1-j%2;
   var point=s==0?gun.TransformPoint(support):gun.position;
   float limit=(arms[s].position-elbows[s].position).magnitude+(elbows[s].position-hands[s].position).magnitude-.014f;
   var delta=point-arms[s].position;
   gun.position+=Vector3.ClampMagnitude(delta,limit)-delta;
   float depth=Vector3.Dot(gun.position-chest.position,hero.forward);
   gun.position+=hero.forward*Max(0,(spec[slot].feed==Feed.Pistol?.19f:.249f)-depth);
  }
 }
}
