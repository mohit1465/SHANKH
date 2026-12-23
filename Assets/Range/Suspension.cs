using UnityEngine;
using static UnityEngine.Mathf;
public partial class Frontier{
 void Suspension(Car c){
  var rb=c.rb=c.root.gameObject.AddComponent<Rigidbody>();rb.isKinematic=true;
  rb.mass=c.bike?234:c.bus?5160:c.length>3?2690:1420;
  rb.interpolation=RigidbodyInterpolation.Interpolate;rb.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
  rb.centerOfMass=new(0,c.bike?.54f:c.bus?.91f:c.length>3?.79f:.63f,0);rb.angularDamping=.67f;
  c.wheelbase=Abs(c.tyres[0].localPosition.z-c.tyres[c.bike?1:2].localPosition.z);
  c.track=c.bike?0:Abs(c.tyres[0].localPosition.x-c.tyres[1].localPosition.x);
  c.wheels=new WheelCollider[c.bike?2:4];
  for(int j=0;j<c.wheels.Length;j++){
   var p=c.tyres[j].localPosition;
   var hub=c.hubs[j]=Group("Contact patch",p,c.root);
   c.tyres[j].SetParent(hub,true);
   var wheel=c.wheels[j]=Group("Suspension",p+Vector3.up*.145f,c.root).gameObject.AddComponent<WheelCollider>();
   wheel.enabled=false;wheel.radius=c.state.radius[j]=Max(.21f,p.y);
   wheel.suspensionDistance=c.bus?.37f:.29f;wheel.forceAppPointDistance=c.bike?.37f:.185f;
   wheel.wheelDampingRate=.65f;wheel.mass=c.bike?12:c.bus?72:c.length>3?51:28;
   float load=rb.mass/c.wheels.Length;
   wheel.suspensionSpring=new JointSpring{spring=load*139,damper=load*14,targetPosition=1-.216f/wheel.suspensionDistance};
  }
  var sensor=c.root.gameObject.AddComponent<CrashSensor>();sensor.impact=hit=>Impact(c,hit);sensor.scrape=hit=>Scrape(c,hit);
 }
 void RestoreLayers(Car c){
  foreach(var col in c.root.GetComponentsInChildren<Collider>())col.gameObject.layer=0;
 }
 void WakeCar(Car c){
  foreach(var pair in c.proxies)if(pair.copy)pair.copy.gameObject.SetActive(false);
  foreach(var box in c.transit)if(box&&box.transform.IsChildOf(c.root))box.enabled=true;
  c.state.previous=Vector3.zero;c.state.run=0;c.rb.isKinematic=false;
  for(int j=0;j<c.wheels.Length;j++)c.wheels[j].enabled=c.state.rim[j]<1;
  c.wheels[0].ConfigureVehicleSubsteps(6,6,3);c.rb.WakeUp();
 }
 void ParkCar(Car c){
  c.rb.linearVelocity=Vector3.zero;c.rb.angularVelocity=Vector3.zero;c.rb.isKinematic=true;c.speed=0;
  c.state.heatWave.gameObject.SetActive(false);c.state.exhaustWave.gameObject.SetActive(false);
  foreach(var w in c.wheels)w.enabled=false;
  foreach(var box in c.transit)if(box&&box.transform.IsChildOf(c.root))box.enabled=false;
  foreach(var pair in c.proxies)if(pair.panel&&pair.panel.IsChildOf(c.root)){pair.copy.SetPositionAndRotation(pair.panel.position,pair.panel.rotation);pair.copy.gameObject.SetActive(pair.panel.gameObject.activeInHierarchy);}
 }
 void FixedUpdate(){
  var c=ride;if(c==null||!c.rb||c.rb.isKinematic)return;
  float dt=Time.fixedDeltaTime;
  var rb=c.rb;var t=c.root;
  var a=c.state;
  var acceleration=t.InverseTransformDirection(rb.linearVelocity-a.previous)/dt;
  a.previous=rb.linearVelocity;
  a.inertia=Vector3.Lerp(a.inertia,Vector3.ClampMagnitude(acceleration*.082f,1),dt*8);
  var local=t.InverseTransformDirection(rb.linearVelocity);
  c.speed=local.z;c.heading=t.eulerAngles.y;
  float speed=Abs(c.speed);
  c.distance+=new Vector2(local.x,local.z).magnitude*dt;
  float limit=c.pedal<0?7:c.bus?15:c.bike?30:c.length>3?18:25;
  bool braking=c.brake||c.pedal*c.speed<-.55f||Max(Abs(t.position.x),Abs(t.position.z))>worldSize*.5f-12;
  int driven=c.wheels.Length/2;
  float axle=0;
  for(int j=driven;j<c.wheels.Length;j++)if(c.wheels[j].enabled)axle+=Abs(c.wheels[j].rpm)/driven;
  c.shift=Max(0,c.shift-dt);
  float ratio=c.bike?19:c.bus?25:c.length>3?22:17;
  float revs=axle*ratio*Pow(.69f,c.gear-1);
  if(c.shift==0&&a.gearbox<.86f){
   int previous=c.gear;
   if(c.pedal<0&&speed<7.2f)c.gear=1;
   else if(revs>4300&&c.gear<5&&c.pedal>=0)c.gear++;
   else if(revs<2100&&c.gear>1)c.gear--;
   if(previous!=c.gear)c.shift=.29f+a.gearbox*.63f;
  }
  c.rpm=Lerp(c.rpm,Clamp(revs+Abs(c.pedal)*410,850,5900),dt*10);
  float enginePull=Lerp(1,.37f,(c.gear-1)/4f)*(.8f+.27f*Sin(PI*c.rpm/6000));
  enginePull*=1-SmoothStep(0,1,InverseLerp(5100,5820,c.rpm));
  enginePull*=1-SmoothStep(0,1,InverseLerp(limit*.84f,limit,speed));
  if(c.shift>0)enginePull*=.13f+.87f*Clamp01(1-c.shift/.29f);
  enginePull*=a.power;
  float drift=Atan2(local.x,Max(3,speed))*Rad2Deg;
  float correction=Clamp(drift*.48f,-12,12)*InverseLerp(3,9,c.speed);
  float steerTarget=c.turn*Lerp(c.bus?32:30,6,InverseLerp(1,19,speed))+correction;
  c.lockAngle=MoveTowards(c.lockAngle,steerTarget,dt*72);
  if(speed>4){
   float safeAngle=Rad2Deg*Atan(c.wheelbase*8.9f/(speed*speed));
   c.lockAngle=Clamp(c.lockAngle,-Max(4,safeAngle),Max(4,safeAngle));
  }
  float radius=c.wheelbase/Tan(Max(.01f,Abs(c.lockAngle))*Deg2Rad);
  float peak=0;
  for(int j=0;j<c.wheels.Length;j++){
   var w=c.wheels[j];bool front=j<driven;
   if(!w.enabled){c.travel[j]=0;continue;}
   // A puncture bleeds down. A blowout collapses immediately.
   a.flat[j]=a.rubber[j]>=.76f?1:MoveTowards(a.flat[j],a.rubber[j]>.2f?.86f:0,dt*a.rubber[j]*.29f);
   float flat=SmoothStep(0,1,a.flat[j]);
   w.radius=a.radius[j]*(1-.28f*flat);
   if(a.spring[j]>0){
    var spring=w.suspensionSpring;float wear=a.spring[j];
    spring.spring=rb.mass/c.wheels.Length*139*(1-.87f*wear);
    spring.damper=rb.mass/c.wheels.Length*14*(1-.78f*wear);
    w.suspensionSpring=spring;w.suspensionDistance=(c.bus?.37f:.29f)*(1-.51f*wear);
   }
   float side=Sign(w.transform.localPosition.x)*Sign(c.lockAngle);
   w.steerAngle=front?Sign(c.lockAngle)*Rad2Deg*Atan2(c.wheelbase,Max(.5f,radius-side*c.track*.5f)):0;
   w.steerAngle+=a.rim[j]*(j%2==0?8:-8);
   w.motorTorque=braking||front?0:c.pedal*rb.mass*w.radius*(c.bus?3.1f:5.5f)*enginePull/driven;
   float brakeForce=braking?(front?5.3f:3.9f):c.pedal==0?.32f:0;
   w.brakeTorque=rb.mass*w.radius*(brakeForce+.29f*flat)/driven;
   bool contact=w.GetGroundHit(out var hit);
   float load=contact?Clamp(hit.force*c.wheels.Length/(rb.mass*9.81f),0,2.7f):0;
   c.load[j]=Lerp(c.load[j],load,dt*18);
   if(contact)peak=Max(peak,Max(Abs(hit.sidewaysSlip),Abs(hit.forwardSlip)));
   float grip=(1-.29f*wet)*(1-.75f*flat-.13f*a.rim[j])*Lerp(.82f,1.08f,Clamp01(c.load[j]*.76f));
   var lat=w.sidewaysFriction;lat.stiffness=1.29f*grip;w.sidewaysFriction=lat;
   var lon=w.forwardFriction;lon.stiffness=1.17f*grip;w.forwardFriction=lon;
   w.GetWorldPose(out var p,out var rot);
   float displacement=Vector3.Dot(w.transform.position-p,t.up);
   c.travel[j]=contact?Clamp01(1-displacement/w.suspensionDistance):0;
   var hub=c.hubs[j];
   float squash=Min(.024f,c.load[j]*.012f);
   hub.SetPositionAndRotation(p-t.up*(w.radius*squash),t.rotation*Quaternion.Euler(0,w.steerAngle,0));
   hub.localScale=new(1+squash*.55f+flat*.07f,1-squash-.28f*flat,1);
   if(a.springs[j])a.springs[j].localScale=new(1,1.4f-.86f*c.travel[j],1);
   c.tyres[j].localRotation=Quaternion.Inverse(hub.rotation)*rot*Quaternion.Euler(0,0,a.rim[j]*9);
  }
  EngineStep(c,dt,braking);
  c.slip=Lerp(c.slip,peak,dt*10);
  if(!c.bike){
   for(int j=0;j<4;j+=2){
    if(c.travel[j]==0||c.travel[j+1]==0)continue;
    var bar=t.up*((c.travel[j]-c.travel[j+1])*rb.mass*1.12f);
    rb.AddForceAtPosition(bar,c.hubs[j].position);rb.AddForceAtPosition(-bar,c.hubs[j+1].position);
   }
  }else if((c.travel[0]+c.travel[1])>0&&t.up.y>.18f){
   float targetLean=-c.turn*Clamp(speed*1.32f,0,23);
   float bank=Vector3.SignedAngle(Vector3.up,t.up,t.forward);
   float rate=Vector3.Dot(rb.angularVelocity,t.forward);
   rb.AddTorque(t.forward*((targetLean-bank)*2.1f-rate*14),ForceMode.Acceleration);
  }
  // Off-centre engine mounts excite the sprung body. Keep this well below road forces.
  float mount=Sin(c.roll)*(.023f+Abs(c.pedal)*.046f);
  rb.AddForceAtPosition(t.up*mount,t.TransformPoint(new Vector3(.27f,.54f,c.wheelbase*.31f)),ForceMode.Acceleration);
  c.shock=MoveTowards(c.shock,0,dt*2);
  c.roll+=dt*c.rpm*.105f;
  if(speed>1)rb.AddForce(-rb.linearVelocity*(.003f*speed),ForceMode.Acceleration);
 }
 void Impact(Car c,Collision collision){
  if(collision.contactCount==0||Time.time<c.damageTime||collision.rigidbody&&collision.rigidbody.mass<45)return;
  var hit=collision.GetContact(0);float speed=0;
  for(int i=0;i<collision.contactCount;i++){
   var q=collision.GetContact(i);
   float closing=Abs(Vector3.Dot(q.normal,collision.relativeVelocity));
   if(closing>speed){speed=closing;hit=q;}
  }
  // Horizontal speed across a road seam is not impact speed.
  if(speed<5.2f||collision.impulse.magnitude<c.rb.mass*.65f)return;
  if(hit.normal.y>.65f&&c.root.up.y>.62f&&speed<6.4f)return;
  c.shock=Clamp01(speed/14);c.damageTime=Time.time+.37f;
  CrashAt(c,hit.point,hit.normal,speed);
 }
 void Dent(Car c,Vector3 point,Vector3 normal,float speed){
  foreach(var filter in c.root.GetComponentsInChildren<MeshFilter>()){
   if(filter.name=="Distant body"||filter.transform.IsChildOf(c.wheel)||filter.transform.name=="Wheel"||filter.transform.name=="Tyre")continue;
   var render=filter.GetComponent<MeshRenderer>();
   if(!render||render.sharedMaterial==glass||render.sharedMaterial==thermal||render.bounds.SqrDistance(point)>1.2f||!filter.sharedMesh.isReadable)continue;
   var mesh=filter.sharedMesh;
   if(!mesh.name.EndsWith(" dent")){
    mesh=Instantiate(mesh);mesh.name+=" dent";generated.Add(mesh);filter.sharedMesh=mesh;
   }
   var v=mesh.vertices;var t=filter.transform;
   for(int i=0;i<v.Length;i++){
    var world=t.TransformPoint(v[i]);float weight=Clamp01(1-Vector3.Distance(world,point)/1.16f);
    v[i]=t.InverseTransformPoint(world+normal*(weight*weight*Min(.37f,.023f*speed)));
   }
   mesh.vertices=v;mesh.RecalculateNormals();mesh.RecalculateBounds();
  }
  foreach(var pair in c.proxies)if(pair.panel&&pair.panel.IsChildOf(c.root))pair.copy.GetComponent<MeshCollider>().sharedMesh=pair.panel.GetComponent<MeshFilter>().sharedMesh;
 }
}
