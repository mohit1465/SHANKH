using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
public partial class Frontier{
 readonly string[] angles={"Chase","Cabin","Overhead","Bonnet","Left track","Rear view"};
 void Gates(float dt){
  foreach(var car in fleet)foreach(var h in car.panels){
   if(h.gone||car.bike||h.title=="Window")continue;
   // Damped hinges respond to inertia once the latch is damaged.
   float goal=h.open?1:0;
   if(h.wear>.44f&&ride==car&&enter>=1&&!leaving)
    goal=Clamp01(goal*.52f+.18f+h.wear*.2f+car.state.inertia.x*Sign(h.handle.x)*.46f);
   if(h.fraction==goal&&h.rate==0)continue;
   float step=Min(dt,.06f);
   float remaining=step;
   while(remaining>.00001f){
    float t=Min(.012f,remaining);remaining-=t;
    h.rate+=((goal-h.fraction)*118-h.rate*(18-10*h.wear))*t;
    h.fraction=Clamp01(h.fraction+h.rate*t);
   }
   if(Abs(goal-h.fraction)<.001f&&Abs(h.rate)<.03f){
    if(goal==0&&h.fraction>0&&(car.root.position-hero.position).sqrMagnitude<36)sfx.PlayOneShot(latch,.22f);
    h.fraction=goal;h.rate=0;
   }
   h.pivot.localRotation=Quaternion.Euler(h.angles*h.fraction+Vector3.forward*(h.wear*Sign(h.handle.x)*7*h.fraction));
  }
 }
 bool Interact(Keyboard k){
  float near=2.2f;Car found=null;Hinge panel=null;
  foreach(var c in fleet){
   if((hero.position-c.root.position).sqrMagnitude>36)continue;
   foreach(var h in c.panels){
    if(h.gone&&h.seat<0||c.bus&&h.title=="Window")continue;
    float d=Vector3.Distance(hero.position+Vector3.up,c.root.TransformPoint(h.handle));
    if(d<near){near=d;found=c;panel=h;}
   }
  }
  if(found==null)return false;
  if(found.bike)prompt=found.name+"    G  "+panel.title;
  else prompt=found.name+"    E  "+(panel.open?"Close ":"Open ")+panel.title+(panel.seat>=0?"    G  "+(panel.seat==0?"Drive":"Seat "+(panel.seat+1)):"");
  if(!found.bike&&!panel.gone&&k.eKey.wasPressedThisFrame)panel.open=!panel.open;
  if(panel.seat<0||!k.gKey.wasPressedThisFrame)return false;
  if(hour<6||hour>18||rainfall>.55f)found.lamps=true;
  stance=0;crouched=false;feet.height=1.79f;feet.center=Vector3.up*.895f;threshold=hero.position;seat=boardingDoor=panel.seat;ride=found;enter=0;leaving=false;panel.open=true;
  foreach(var shape in found.root.GetComponentsInChildren<Collider>())shape.gameObject.layer=9;
  NormalShadow();feet.enabled=false;loading=false;velocity=Vector3.zero;camMode=0;orbit=cabinPitch=0;ads=kick=vy=0;recoil=impulse=default;
  pulse.enabled=trail.enabled=false;gun.gameObject.SetActive(false);left.gameObject.SetActive(false);right.gameObject.SetActive(false);
  return true;
 }
 int boardingDoor;float cabinPitch;
 bool ClearExit(Car c,Hinge h,out Vector3 p){
  var side=Sign(h.handle.x);
  p=c.root.TransformPoint(new(side*(c.width+1.08f),0,h.handle.z));
  if(!Physics.Raycast(p+Vector3.up*.86f,Vector3.down,out var ground,2.1f,~4,QueryTriggerInteraction.Ignore)||ground.normal.y<.67f)return false;
  p=ground.point+Vector3.up*.07f;
  return !Physics.CheckCapsule(p+Vector3.up*.35f,p+Vector3.up*1.54f,.315f,~4,QueryTriggerInteraction.Ignore);
 }
 void NextSeat(Car c){
  seat=(seat+1)%c.seats.Count;
  boardingDoor=!c.bus?seat:seat==0?0:seat>=c.seats.Count/2?c.seats.Count-1:1;
 }
 void Drive(Keyboard k,Mouse m,float dt){
  var c=ride;var t=c.root;var door=c.panels[boardingDoor];
  if(c.seats.Count>1&&enter>=1&&!leaving&&Abs(c.speed)<.65f&&k.tabKey.wasPressedThisFrame){
   NextSeat(c);
   door=c.panels[boardingDoor];
  }
  var chair=c.seats[seat];
  if(k.bKey.wasPressedThisFrame){camMode=(camMode+1)%angles.Length;orbit=cabinPitch=0;}
  if(!c.bike&&!door.gone&&k.eKey.wasPressedThisFrame&&enter>=1&&!leaving)door.open=!door.open;
  bool blockedExit=false;
  if(k.gKey.wasPressedThisFrame&&enter>=1&&!leaving&&Abs(c.speed)<.65f){
   if(!ClearExit(c,door,out var p)){
    blockedExit=true;
    foreach(var alternate in c.panels){
     if(alternate.seat<0||alternate.title=="Window"||!ClearExit(c,alternate,out p))continue;
     boardingDoor=alternate.seat;door=alternate;blockedExit=false;break;
    }
   }
   if(!blockedExit){threshold=p;door.open=true;leaving=true;}
  }
  if(enter<1||leaving){
   if(c.bike||door.gone||door.fraction>.65f)enter=MoveTowards(enter,leaving?0:1,dt*1.43f);
   if(!leaving&&enter==1)door.open=false;
   if(leaving&&enter<=0){
    hero.position=threshold;hero.rotation=t.rotation;yaw=t.eulerAngles.y;pitch=8;door.open=false;ride=null;
    if(!c.rb.isKinematic)ParkCar(c);RestoreLayers(c);feet.enabled=true;body.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.On;
    ResetFeet();left.gameObject.SetActive(false);right.gameObject.SetActive(false);return;
   }
  }
  bool driver=seat==0&&enter==1&&!leaving;
  c.pedal=driver?(k.wKey.isPressed?1:k.sKey.isPressed?-1:0):0;
  c.turn=MoveTowards(c.turn,driver?(k.aKey.isPressed?-1:k.dKey.isPressed?1:0):0,dt*2.45f);
  steer=c.rb.isKinematic?c.turn:Clamp(c.lockAngle/32,-1,1);c.brake=k.spaceKey.isPressed||!driver;
  AccessoryControls(c,k,dt,driver);
  AnimateCar(c,k,dt,driver);
  if(k.lKey.wasPressedThisFrame)c.lamps=!c.lamps;
  if(Abs(c.speed)>2)foreach(var hatch in c.panels)if(hatch.wear<.45f)hatch.open=false;
  if(driver&&c.rb.isKinematic)WakeCar(c);
  if(!driver&&!c.rb.isKinematic&&c.rb.linearVelocity.magnitude<.25f)ParkCar(c);
  c.wheel.localRotation=c.bike?Quaternion.Euler(0,steer*25,0):Quaternion.Euler(12,0,-steer*62);
  float u=SmoothStep(0,1,enter);
  Pose(dt,0,false);
  hero.rotation=t.rotation*Quaternion.Euler(0,Sign(chair.x)*78*Sin(u*PI),0);
  hero.position=Vector3.Lerp(threshold,t.TransformPoint(chair-Vector3.up*.84f),u)+Vector3.up*(.14f*Sin(u*PI));
  joints[2].localRotation*=Quaternion.Euler(-c.state.inertia.z*9*u,0,c.state.inertia.x*11*u);
  for(int j=0;j<2;j++){
   int index=33+4*j;float sign=j==0?-1:1;
   joints[index].rotation=Quaternion.Slerp(joints[index].rotation,t.rotation*Quaternion.Euler(-83,0,sign*(c.bike?31:7)),u);
   joints[index+1].rotation=Quaternion.Slerp(joints[index+1].rotation,t.rotation*Quaternion.Euler(-18,0,0),u);
   joints[index+2].rotation=t.rotation;
   Vector3 hand=seat==0?c.wheel.TransformPoint(new((c.bike?.32f:.172f)*sign,c.bike?0:.035f,0)):t.TransformPoint(chair+new Vector3(sign*.137f,.173f,.26f));
   Reach(j,Vector3.Lerp(hands[j].position,hand,u),t.rotation);
  }
  float shake=.0017f+.014f*c.shock+.004f*Clamp01(c.slip);
  float bobble=shake*Sin(c.roll*1.8f);
  if(m.rightButton.isPressed){
   var delta=m.delta.ReadValue();
   orbit=DeltaAngle(0,orbit+delta.x*.16f);
   if(camMode==1)orbit=Clamp(orbit,-119,119);
   cabinPitch=Clamp(cabinPitch-delta.y*.155f,camMode==1?-47:-11,camMode==1?53:32);
  }else{
   float follow=1-Exp(-dt*6);
   orbit=Lerp(orbit,0,follow);cabinPitch=Lerp(cabinPitch,0,follow);
  }
  Vector3 focus=t.position+Vector3.up*1.08f;
  bool inside=camMode==1&&u>.95f;
  body.shadowCastingMode=inside?UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly:UnityEngine.Rendering.ShadowCastingMode.On;
  if(inside||camMode==3){
   var p=inside?chair+new Vector3(seat>=2?-Sign(chair.x)*.113f:0,(c.bike?.793f:Min(.793f,c.top-chair.y-.166f))+bobble,c.imported?.046f:.102f):new Vector3(0,1.41f,c.length-.99f);
   transform.SetPositionAndRotation(t.TransformPoint(p),t.rotation*Quaternion.Euler((inside?6:4)+cabinPitch,orbit+(inside&&seat>=2?-Sign(chair.x)*16:0),0));
  }else{
   var off=camMode switch{2=>new Vector3(0,15,-.3f),4=>new Vector3(-6,1.2f,-2),5=>new Vector3(0,2,c.length+4.5f),_=>new Vector3(0,c.top+1,-Max(5,c.length+4.5f))};
   off=Quaternion.Euler(camMode==2?0:cabinPitch,c.heading+orbit,0)*off;

   if(Physics.SphereCast(focus,.18f,off.normalized,out var wall,off.magnitude,~(4|1<<9),QueryTriggerInteraction.Ignore))
    off=off.normalized*Max(1.1f,wall.distance-.21f);

   transform.position=focus+off;transform.LookAt(focus);
  }
  lens.fieldOfView=inside?78:62;
  left.gameObject.SetActive(inside);right.gameObject.SetActive(inside);
  if(inside)for(int i=0;i<2;i++){
   float side=i==0?-1:1;
   var target=seat==0?c.wheel.TransformPoint(new(side*(c.bike?.32f:.17f),0,0)):t.TransformPoint(chair+new Vector3(side*.137f,.173f,.26f));
   BindView(i,target,c.wheel.rotation*Quaternion.Euler(0,0,c.bike?90:0),1);
  }
  if(blockedExit){prompt="Exit blocked   /   Move to clear ground";return;}
  prompt=c.name+"   /   "+angles[camMode]+"   /   "+(seat==0?RoundToInt(Abs(c.speed)*3.6f)+" km/h":"Seat "+(seat+1))+(c.seats.Count>1?"   Tab  Seat":"")+ "\nB View   RMB Look   L Lamps   G Exit"+(c.bike?"":"   E Door   I Cabin")+(c.beacons!=null?"   J Siren":"")+(c.tipper?"   T Tip bed":"");
 }
}
