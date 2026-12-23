using UnityEngine;
using static UnityEngine.Mathf;
public partial class Frontier{
 AudioClip horn,rattle,blow;
 ParticleSystem fumes;
 void Separate(Car c,Transform part,Vector3 kick){
  if(!part||!part.gameObject.activeSelf)return;
  var copy=Instantiate(part,part.position,part.rotation);
  copy.localScale=part.lossyScale;
  foreach(var col in copy.GetComponentsInChildren<Collider>())col.enabled=false;
  foreach(var tr in copy.GetComponentsInChildren<Transform>())tr.gameObject.layer=0;
  Bounds bounds=new();bool firstPoint=true;
  foreach(var f in copy.GetComponentsInChildren<MeshFilter>()){
   var b=f.sharedMesh.bounds;
   for(int j=0;j<8;j++){
    Vector3 p=b.center+Vector3.Scale(b.extents,new Vector3((j&1)==0?-1:1,(j&2)==0?-1:1,(j&4)==0?-1:1));
    p=copy.InverseTransformPoint(f.transform.TransformPoint(p));
    if(firstPoint){bounds=new Bounds(p,Vector3.zero);firstPoint=false;}else bounds.Encapsulate(p);
   }
  }
  Solid(copy,bounds.center,Vector3.Max(bounds.size*.87f,Vector3.one*.067f));
  var rb=copy.gameObject.AddComponent<Rigidbody>();rb.mass=14;
  rb.linearVelocity=c.rb.GetPointVelocity(part.position)+kick+Vector3.up;
  rb.angularVelocity=Random.insideUnitSphere*5;Destroy(copy.gameObject,23);
  part.gameObject.SetActive(false);
  foreach(var pair in c.proxies)if(pair.panel==part)pair.copy.gameObject.SetActive(false);
 }
 void Scrape(Car c,Collision collision){
  if(ride!=c||c.state.scrape>Time.time||collision.relativeVelocity.sqrMagnitude<48||collision.collider is TerrainCollider)return;
  var contact=collision.GetContact(0);
  if(contact.normal.y>.58f&&c.root.up.y>.45f)return;
  if(collision.impulse.magnitude<c.rb.mass*.036f)return;
  c.state.scrape=Time.time+.137f;
  Burst(contact.point,contact.normal-c.rb.linearVelocity*.085f,0xffb34b,6,.25f);
 }
 void Scar(Car c,Vector3 p,Vector3 n,int tint,float radius){
  var mark=Piece(c.root,"Scuff",default,new(radius,.012f+radius*.13f,.012f),tint);
  mark.SetPositionAndRotation(p+n*.01f,Quaternion.LookRotation(n)*Quaternion.Euler(0,0,Random.Range(-27,27)));
  Destroy(mark.gameObject,40);
 }
 void CrashAt(Car c,Vector3 p,Vector3 n,float speed){
  var a=c.state;a.crashes++;
  float damage=Clamp((speed-4)/27,.035f,1.22f);
  var t=c.root;var q=t.InverseTransformPoint(p);float z=q.z/c.length;
  int side=q.x>0?0:1,which=z>=0?0:1;
  Dent(c,p,n,speed);
  if(speed>11)foreach(var pane in c.panes){
   if(!pane.gameObject.activeInHierarchy)continue;
   var col=pane.GetComponent<BoxCollider>();
   if(col.bounds.SqrDistance(p)<Min(1.7f,speed*.051f))BreakWindow(col,col.ClosestPoint(p));
  }
  Burst(p,n,0xc49558,9,.27f);Burst(p,n,0x54504b,15,.6f);
  for(int j=0;j<3;j++)Scar(c,p+Random.insideUnitSphere*.081f,-n,0x514943,.09f+damage*.23f);
  if((p-hero.position).sqrMagnitude<900)sfx.PlayOneShot(crash,.69f*Clamp01(speed/16));
  if(q.y>c.top*.86f&&!c.bike)return;
  if(Abs(z)>.71f){
   if(a.bumpers[which]){
    float b=a.bumper[which]+=damage;
    var bar=a.bumpers[which];
    bar.localRotation=Quaternion.Euler(21*b,0,Sign(q.x)*14*b);
    bar.localPosition-=Vector3.up*Min(.16f,.13f*damage);
    for(int i=0;i<3;i++)Piece(bar,"Split",new(Clamp(q.x,-.74f,.74f)+i*.034f,0,(which==0?1:-1)*.092f),new(.016f,.15f,.018f),dark,0).localRotation=Quaternion.Euler(0,0,21-i*16);
    if(b>=1)Separate(c,bar,-n*2);
   }
   if(z>0){
    a.engine=Clamp01(a.engine+damage*.79f);a.radiator=Clamp01(a.radiator+damage*1.07f);
    a.wire=Clamp01(a.wire+damage*.56f);a.gearbox=Clamp01(a.gearbox+damage*.36f);
   }else{
    a.fuelTank=Clamp01(a.fuelTank+damage*.86f);
    a.pipeWear=Clamp01(a.pipeWear+damage);
    if(a.pipeWear>=1)Separate(c,a.pipe,-n);
   }
  }else if(q.y<.66f)a.gearbox=Clamp01(a.gearbox+damage*.72f);
  if(!c.bike&&Abs(q.x)>c.width*.61f&&Abs(q.z-c.front)<1.11f){
   a.mirror[side]+=damage*1.32f;
   if(a.mirror[side]>=.8f)Separate(c,a.mirrors[side],-n*2);
  }
  if(!c.bike)foreach(var h in c.panels){
   if(h.gone||h.title=="Window")continue;
   bool near=h.seat>=0?Sign(h.handle.x)==Sign(q.x)&&Abs(q.z-h.handle.z)<.64f&&Abs(q.x)>c.width*.52f:
     h.title=="Bonnet"?z>.68f:z<-.74f;
   if(!near)continue;
   h.wear+=damage;
   if(h.wear>.49f){h.open=true;h.rate=2.4f;}
   if(h.wear>=1.19f){h.gone=true;Separate(c,h.pivot,-n*1.25f);}
  }
  for(int j=0;j<c.wheels.Length;j++){
   float distance=Vector3.Distance(c.hubs[j].position,p);
   if(distance>1.12f||a.rim[j]>=1)continue;
   float hit=damage*Lerp(1.41f,.29f,distance/1.12f);
   if(a.rubber[j]<.76f&&a.rubber[j]+hit>=.76f)sfx.PlayOneShot(blow,.47f);
   a.rubber[j]=Clamp01(a.rubber[j]+hit);a.spring[j]=Clamp01(a.spring[j]+hit*.88f);
   a.rim[j]=Clamp01(a.rim[j]+hit*.74f);
   if(a.rim[j]>=1){
    c.wheels[j].enabled=false;Separate(c,c.hubs[j],-n*2);
    if(a.springs[j])a.springs[j].gameObject.SetActive(false);
   }
  }
 }
 void Gas(Vector3 position,Vector3 direction,Color tint,float size,float duration){
  var e=new ParticleSystem.EmitParams{position=position+Random.insideUnitSphere*.064f,
   velocity=direction+Random.insideUnitSphere*.17f,startSize=size*Random.Range(.68f,1.34f),
   startLifetime=duration*Random.Range(.68f,1.21f),startColor=tint};
  fumes.Emit(e,1);
 }
 void Puddle(Vector3 origin,int tint){
  if(!Physics.Raycast(origin,Vector3.down,out var h,1.81f,~(4|1<<9),QueryTriggerInteraction.Ignore))return;
  var t=Piece(null,"Leak",h.point+h.normal*.009f,new(Random.Range(.11f,.32f),Random.Range(.14f,.38f),.009f),tint);
  t.rotation=Quaternion.FromToRotation(Vector3.forward,h.normal)*Quaternion.Euler(0,0,Random.Range(0,360));Destroy(t.gameObject,13);
 }
 float parkedTime;
 void ParkedDamage(float dt){
  if((parkedTime+=dt)<.2f)return;
  foreach(var c in fleet)
   if(c.rb.isKinematic&&(c.state.crashes>0||c.state.engine>0||c.state.smoulder>0))EngineStep(c,parkedTime,false);
  parkedTime=0;
 }
 void EngineStep(Car c,float dt,bool braking){
  var a=c.state;var t=c.root;
  float throttle=Abs(c.pedal),speed=Abs(c.speed);
  bool live=!c.rb.isKinematic&&seat==0&&!leaving&&a.power>0;
  if(live)a.run+=dt;
  a.oil=Max(0,a.oil-dt*Max(0,a.engine-.35f)*.044f);
  a.coolant=Max(0,a.coolant-dt*Max(0,a.radiator-.23f)*.098f);
  a.fuel=Max(0,a.fuel-dt*(Max(0,a.fuelTank-.27f)*.028f+(live?.00015f+throttle*.00027f:0)));
  float goal=live?.36f+throttle*.14f+.63f*(1-a.coolant)+.44f*(1-a.oil)+.22f*a.engine:.15f;
  a.heat=MoveTowards(a.heat,goal,dt*(goal>a.heat?.052f:.025f));
  if(a.heat>.94f&&a.engine>.67f&&a.fuel>.01f)a.fire=true;
  if(a.engine>=.97f||a.heat>1||a.wire>=.98f||a.fuel<=0||a.fire)a.stalled=true;
  if(a.fire&&!a.wrecked&&(a.burning+=dt)>4.4f){
   a.wrecked=true;a.engine=a.wire=1;a.fuel=0;a.fire=false;a.smoulder=45;
   var center=t.position+Vector3.up;
   Burst(center,Vector3.up,0xfa7825,80,1.1f);
   for(int i=0;i<26;i++)Gas(center,Random.insideUnitSphere*4+Vector3.up*3,new(1,.38f,.05f,.89f),1,1.4f);
   float dist=Vector3.Distance(center,hero.position);
   if(dist<55)sfx.PlayOneShot(blow,Clamp01(1-dist/55));
   hp-=Max(0,1-dist/7)*85;
   foreach(var mob in subjects)if(mob.hits>0&&mob.root.gameObject.activeInHierarchy&&(mob.root.position-center).sqrMagnitude<49)
    Wound(mob,new RaycastHit{point=mob.root.position+Vector3.up},115,(mob.root.position-center).normalized,0);
   foreach(var pane in c.panes)if(pane&&pane.gameObject.activeSelf)BreakWindow(pane.GetComponent<Collider>(),pane.position);
  }
  a.smoulder=Max(0,a.smoulder-dt);
  if(a.fire){
   a.fuel=Max(0,a.fuel-dt*.045f);
   if(a.fuel<=0)a.fire=false;
  }
  if((a.emit-=dt)>0)return;
  float distanceSq=(t.position-hero.position).sqrMagnitude;
  if(a.fire&&!a.firelight)a.firelight=Bulb(t,new(0,1.68f,c.length-.47f),new(1,.32f,.064f),6,8);
  if(a.firelight){
   a.firelight.enabled=a.fire&&distanceSq<3600;
   if(a.firelight.enabled)a.firelight.intensity=6+4*Sin(Time.time*16);
  }
  if(distanceSq>14400)return;
  a.emit=.084f;
  var motor=t.TransformPoint(new(0,1.18f,c.length-.47f));
  if(!a.wrecked&&a.engine>.31f||a.smoulder>0||a.fire||a.heat>.77f)Gas(motor,Vector3.up*1.07f,new(.21f,.206f,.2f,.58f),.43f,1.71f);
  if(a.radiator>.31f&&a.coolant>0&&a.heat>.22f)Gas(motor+t.forward*.24f,Vector3.up*1.66f,new(.82f,.85f,.85f,.36f),.34f,1.14f);
  if(a.fire){
   for(int i=0;i<4;i++)Gas(motor+Random.insideUnitSphere*.27f,Vector3.up*2,new(1,.19f+.15f*i,.03f,.85f),.36f,.42f);

  }
  if(live&&a.pipe.gameObject.activeSelf){
   var tail=a.pipe.TransformPoint(new(0,0,-.69f));
   bool cold=a.run<4||hour<6||hour>20;
   Gas(tail,-t.forward*.64f+Vector3.up*.38f,a.engine>.4f?new(.17f,.16f,.15f,.38f):new(.72f,.76f,.8f,cold?.24f:.062f),cold?.18f:.11f,.96f);
   if(a.engine>.39f&&c.shift>0&&throttle>0&&Random.value<.18f){
    Burst(tail,-t.forward,0xe97d34,4,.116f);sfx.PlayOneShot(blow,.17f);
   }
   if(a.pipeWear>.27f&&Random.value<.077f)sfx.PlayOneShot(rattle,.075f);
  }
  if(Random.value<.16f){
   if(a.radiator>.23f&&a.coolant>0)Puddle(motor,0x426c66);
   if(a.engine>.35f&&a.oil>0)Puddle(motor-t.forward*.49f,0x292622);
   if(a.fuelTank>.27f&&a.fuel>0)Puddle(t.position-t.forward*c.length*.62f+t.up*.52f,0x5d4e33);
  }
  if(c.rb.isKinematic)return;
  for(int j=0;j<c.wheels.Length;j++){
   if(!c.wheels[j].enabled||!c.wheels[j].GetGroundHit(out var hit))continue;
   if(wet>.3f&&speed>4)Gas(hit.point,Vector3.up-t.forward*1.7f,new(.6f,.67f,.71f,.26f),.19f,.38f);
   else if(speed>2&&Abs(hit.forwardSlip)>.52f)Gas(hit.point,Vector3.up*.86f,new(.68f,.66f,.62f,.4f),.29f,.86f);
   if(braking&&speed>7)Gas(hit.point,Vector3.up*.58f,new(.42f,.31f,.225f,.34f),.19f,.43f);
   if(speed>6&&hit.collider is TerrainCollider&&Random.value<.026f)
    Scar(c,c.hubs[j].position+t.up*.34f+t.right*Sign(c.hubs[j].localPosition.x)*.115f,t.right*Sign(c.hubs[j].localPosition.x),0x75563d,.26f);
  }
 }
}
