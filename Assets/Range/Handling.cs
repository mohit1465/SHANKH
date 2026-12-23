using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
public partial class Frontier{
 readonly Key[] shortcuts={Key.Digit1,Key.Digit2,Key.Digit3,Key.Digit4,Key.Digit5,Key.Digit6,Key.Digit7,Key.Digit8,Key.Digit9,Key.Digit0,Key.Minus,Key.Equals};
 Vector2 recoil,impulse;
 void Recover(float dt){
  float rate=ads>.5f?16:12;
  float decay=Exp(-rate*dt);
  Vector2 slope=impulse+rate*recoil;
  recoil=(recoil+slope*dt)*decay;
  impulse=(impulse-slope*(rate*dt))*decay;
  kick=Clamp(recoil.x,0,6);
 }
 void Combat(Keyboard k,Mouse mouse,float dt,Quaternion q){
  if(!gun.gameObject.activeSelf)gun.gameObject.SetActive(true);
  if(Inventory(k,mouse,dt,q)){NormalShadow();return;}
  var g=spec[slot];bool shell=g.feed==Feed.Tube;
  if(k.rKey.wasPressedThisFrame&&!loading&&rounds[slot]<g.capacity){progress=0;loading=true;}
  if(loading&&shell&&rounds[slot]>0&&mouse.leftButton.wasPressedThisFrame)loading=false;
  if(loading){
   float prev=progress;progress+=dt/g.cycle;
   if(prev<.17f&&progress>=.17f)sfx.PlayOneShot(release,.26f);
   if(prev<.77f&&progress>=.77f){rounds[slot]=shell?rounds[slot]+1:g.capacity;sfx.PlayOneShot(latch,.42f);}
   if(!shell&&prev<.81f&&progress>=.81f)sfx.PlayOneShot(boltSound,.26f);
   if(progress>=1){progress=0;loading=shell&&rounds[slot]<g.capacity;}
  }
  float f=loading?progress:0;
  float Ramp(float a,float b)=>SmoothStep(0,1,InverseLerp(a,b,f));
  float reach=Ramp(0,.14f)*(1-Ramp(.82f,1)),pull=Ramp(.15f,.44f)*(1-Ramp(.51f,.77f)),lift=Sin(PI*f);
  Vector3 socket=Socket(g);
  Vector3 outDir=g.feed switch{Feed.Top=>Vector3.up,Feed.Cell=>Vector3.left,Feed.Tube=>Vector3.back,_=>Vector3.down};
  var path=socket+outDir*(shell?.095f:.14f)*pull+new Vector3(-.11f,-.105f,.032f)*pull*pull;
  if(!shell&&loading){
   float exchange=Ramp(.36f,.485f)*(1-Ramp(.49f,.595f));
   path+=new Vector3(-.095f,-.133f,.035f)*exchange;
   if(prevRelease<.43f&&f>=.43f)Eject(insert);
  }
  prevRelease=f;
  if(shell)path=Vector3.Lerp(new(-.19f,-.185f,.082f),socket,Ramp(.32f,.77f));
  insert.gameObject.SetActive(shell?loading&&f>.22f&&f<.77f:!loading||f<.435f||f>.505f);
  insert.localPosition=path;insert.localRotation=Quaternion.Euler(0,pull*16,g.roll*pull*.52f);
  float rack=Sin(PI*InverseLerp(.8f,.98f,f));
  slide.localPosition=new(0,.103f,.045f-rack*.083f-kick*.018f);
  var aimRay=lens.ViewportPointToRay(new(.5f,.5f,0));
  var target=Physics.Raycast(aimRay,out var hit,600,~260)?hit.point:aimRay.GetPoint(600);
  if(overhead){
   target=hero.position+Vector3.up*1.12f+hero.forward*120;
   if(Physics.Raycast(chest.position,target-chest.position,out var topHit,120,~260))target=topHit.point;
  }
  if(Vector3.Dot(target-chest.position,hero.forward)<.1f)target=chest.position+q*Vector3.forward*40;
  var axis=first?q:Quaternion.LookRotation((target-chest.position).normalized);
  if(!first)axis=Quaternion.Euler(Clamp(DeltaAngle(0,axis.eulerAngles.x),-49,51),yaw+Clamp(DeltaAngle(yaw,axis.eulerAngles.y),-29,29),0);
  gun.rotation=axis*Quaternion.Euler(-lift*21-kick*2,-lift*11,lift*g.roll);
  float scale=1;
  if(first){
   if(Physics.SphereCast(transform.position,.13f,transform.forward,out var stop,1.42f,~260))scale=Clamp(stop.distance/1.42f,.18f,1);
   var local=Vector3.Lerp(new(.145f,-.173f,.505f),new(0,g.zoom<35?-.232f:-.153f,.52f),ads);
   gun.position=transform.position+q*(local+new Vector3(.008f*Sin(phase*PI*2)*Clamp01(pace/2),lift*.041f,-kick*.015f))*scale;
  }else{
   gun.position=chest.position+hero.right*.127f+Vector3.up*Lerp(-.038f,.125f,ads)+axis*Vector3.forward*(.268f-lift*.059f-kick*.019f);
  }
  gun.localScale=Vector3.one*scale;
  var hold=g.feed==Feed.Pistol?new Vector3(-.046f,-.012f,.028f):new Vector3(-.025f,.029f,Min(.268f,g.length*.54f));
  var support=Vector3.Lerp(hold,path+Vector3.left*.026f,reach);
  if(!shell)support=Vector3.Lerp(support,slide.localPosition+new Vector3(-.038f,.02f,0),rack);
  if(!first)FitGrip(support);
  var lh=gun.TransformPoint(support);
  left.gameObject.SetActive(first);right.gameObject.SetActive(first);
  if(first){
   bool pistol=g.feed==Feed.Pistol;
   Vector3 seatGrip=pistol?new(-.036f,-.028f,.016f):new(0,.067f,Clamp(g.length*.49f,.168f,.29f));
   Quaternion under=Quaternion.Euler(pistol?0:-90,0,0);
   var magazineGrip=g.feed switch{
    Feed.Drum=>new Vector3(-.059f,-.033f,0),
    Feed.Box=>new Vector3(0,-.042f,0),
    Feed.Pistol=>new Vector3(0,-.036f,0),
    Feed.Top=>new Vector3(-.017f,.012f,-.051f),
    _=>Vector3.zero
   };
   var contact=Vector3.Lerp(seatGrip,path+magazineGrip,reach);
   if(!shell)contact=Vector3.Lerp(contact,slide.localPosition,rack);
   ShadowPose(contact,axis,reach);
   BindView(0,gun.TransformPoint(contact),gun.rotation*Quaternion.Slerp(under,Quaternion.identity,Max(reach,rack)),scale);
   BindView(1,gun.TransformPoint(new(0,-.012f,0)),gun.rotation*Quaternion.Euler(-12,0,0),scale);
  }else{
   NormalShadow();
   Reach(0,lh,gun.rotation);Reach(1,gun.position,gun.rotation);
  }
  delay-=dt;flash-=dt;
  bool trigger=g.interval<.14f?mouse.leftButton.isPressed:mouse.leftButton.wasPressedThisFrame;
  if(trigger&&delay<=0&&!loading&&rounds[slot]>0){
   Shot(g);rounds[slot]--;delay=g.interval*(Equipped(6)?.86f:1);float strength=(shell?102:g.zoom<35?92:g.feed==Feed.Pistol?60:g.feed==Feed.Drum?42:35)*Lerp(1,.65f,ads);
   strength*=kickScale[slot]*(Equipped(5)?.67f:1);
   foreach(var a in subjects)if(a.hits>0&&(a.root.position-hero.position).sqrMagnitude<(Equipped(4)?64:1800))a.alert=5;
   impulse+=new Vector2(strength,Random.Range(-.24f,.32f)*strength);flash=Equipped(4)?.009f:.045f;
   var tip=gun.TransformPoint(new(0,.083f,g.length));
   var origin=first?transform.position:chest.position;
   Ray shot=overhead?new Ray(origin,target-origin):aimRay;
   target=FireAt(shot,origin,powerPerHit[slot]);
   Burst(tip,gun.forward,0xffc155,5,.065f);
   pulse.transform.position=tip;trail.SetPosition(0,tip);trail.SetPosition(1,target);
  }
  pulse.enabled=trail.enabled=flash>0;
 }
}

