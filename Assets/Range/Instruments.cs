using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
public partial class Frontier {
 AudioSource siren;
 readonly Material[] warning=new Material[2];
 void Tipper(Car c,float tail){
  var t=c.root;
  float w=c.width-.02f,d=c.length+tail-.135f;
  var bed=c.tipper=Group("Hydraulic body",new(0,1.03f,-c.length+.025f),t);
  void Sheet(Vector3 p,Vector3 size,int color){
   Piece(bed,"Steel plate",p,size,color);
   Solid(bed,p,size);
  }
  Sheet(new(0,0,d/2),new(2*w,.092f,d),steel);
  Sheet(new(0,.44f,d),new(2*w,.88f,.082f),0xad6a25);
  for(int side=-1;side<=1;side+=2){
   Sheet(new(side*w,.38f,d/2),new(.079f,.76f,d),0xce8b34);
   for(int i=0;i<6;i++)Piece(bed,"Gusset",new(side*(w+.04f),.39f,d*(i+.5f)/6),new(.064f,.8f,.093f),0x9b5a24);
   Piece(bed,"Cap",new(side*w,.773f,d*.5f),new(.145f,.072f,d+.1f),steel);
  }
  Pack(bed);
  var h=Mount(c,"Tailgate",default,new(0,1.35f,-c.length),new(90,0,0));
  h.pivot.SetParent(bed,false);h.pivot.localPosition=new(0,.78f,0);
  Piece(h.pivot,"Drop gate",new(0,-.37f,0),new(1.93f*w,.74f,.089f),0xc6802b);
  for(int i=-2;i<=2;i++)Piece(h.pivot,"Rib",new(i*.36f,-.37f,-.06f),new(.09f,.704f,.055f),steel);
  c.ram=Piece(t,"Hydraulic ram",default,new(.14f,.14f,1),0x93a0a2);
  MoveBed(c,0);
 }
 void MoveBed(Car c,float dt){
  c.tilt=MoveTowards(c.tilt,c.raised?1:0,dt*.29f);
  c.tipper.localRotation=Quaternion.Euler(-47*SmoothStep(0,1,c.tilt),0,0);
  var a=c.root.TransformPoint(new(0,.57f,-c.length+1.25f));
  var b=c.tipper.TransformPoint(new(0,0,2.25f));
  c.ram.SetPositionAndRotation((a+b)/2,Quaternion.LookRotation(b-a));
  c.ram.localScale=new(.164f,.164f,Vector3.Distance(a,b));
 }
 Light Bulb(Transform t,Vector3 p,Color tint,float radius,float power){
  var light=Group("Lamp",p,t).gameObject.AddComponent<Light>();
  light.type=LightType.Point;light.range=radius;light.color=tint;light.intensity=power;light.enabled=false;
  return light;
 }
 void Instruments(Car c){
  var root=c.root;
  var dash=Group("Instrumentation",c.wheel.localPosition+(c.bike?new Vector3(0,.062f,.048f):new Vector3(-.257f,.068f,.061f)),root);
  dash.localRotation=Quaternion.Euler(c.bike?37:21,0,0);
  if(c.bike)dash.localScale=Vector3.one*.71f;
  var trim=Group("Cluster",default,dash);
  Piece(trim,"Binnacle",default,new(.287f,.155f,.063f),dark);
  Piece(trim,"LCD",new(.052f,0,-.034f),new(.14f,.091f,.011f),0x172726);
  var gauge=new Vector3(-.073f,0,-.038f);
  for(int i=-6;i<=6;i++){
   var q=Quaternion.Euler(0,0,i*21);
   Piece(trim,"Scale",gauge+q*Vector3.up*.049f,new(.005f,.013f,.005f),i<-3?0xcc4837:0xc1d2c5).localRotation=q;
  }
  Pack(trim);
  c.needle=Group("Speed",gauge+Vector3.back*.005f,dash);
  Piece(c.needle,"Pointer",Vector3.up*.022f,new(.005f,.048f,.006f),0xe4873d);
  var screen=Group("Odometer",new(.052f,0,-.043f),dash);
  var text=c.display=screen.gameObject.AddComponent<TextMesh>();text.fontSize=42;text.characterSize=.0058f;
  text.anchor=TextAnchor.MiddleCenter;text.alignment=TextAlignment.Center;text.color=new(.63f,.98f,.82f);
  text.text="0 km/h\n0.00 km";
  screen.GetComponent<MeshRenderer>().shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
  if(c.bike)return;
  var ceiling=new Vector3(0,c.top-.081f,c.seats[0].z);
  if(!c.name.StartsWith("Open Scout")){
   Piece(root,"Map lamp",ceiling,new(.19f,.043f,.101f),0xcac2ad);
   c.dome=Bulb(root,ceiling-Vector3.up*.09f,new(1,.84f,.64f),2.3f,.94f);
  }
  if(c.bus){
   var rack=Group("Fare console",new(-.13f,1.08f,c.front-.27f),root);
   Piece(rack,"Reader",default,new(.19f,.194f,.11f),dark);
   Piece(rack,"Tap",new(0,.023f,-.06f),new(.134f,.084f,.016f),0x669e88);
   foreach(var p in c.seats)Piece(rack,"Stop button",p-rack.localPosition+new Vector3(Sign(p.x)*.51f,.56f,.41f),new(.062f,.09f,.061f),0xce562e);
   Pack(rack);
  }
  if(!(c.name.StartsWith("AMBULANCE")||c.name.StartsWith("POLICE")||c.name.StartsWith("FIRETRUCK")||c.name.StartsWith("Rescue")||c.name.StartsWith("Field Command")))return;
  c.beacons=new Light[2];c.strobes=new Renderer[2];
  var bar=Group("Light bar",new(0,c.top+.104f,c.seats[0].z),root);
  Piece(bar,"Mount",default,new(1.29f,.091f,.29f),dark);
  for(int j=0;j<2;j++){
   var tint=j==0?new Color(1,.024f,.011f):new Color(.043f,.22f,1);
   if(!warning[j]){
    warning[j]=new Material(brakeLight);warning[j].SetColor("_EmissionColor",tint*4);warning[j].color=tint;
    subjectMaterials.Add(warning[j]);
   }
   var p=new Vector3((j==0?-1:1)*.351f,.093f,0);
   c.strobes[j]=Piece(bar,"Strobe",p,new(.545f,.129f,.254f),steel).GetComponent<Renderer>();
   c.beacons[j]=Bulb(bar,p+Vector3.up*.097f,tint,8,17);
  }
  var radio=Group("Dispatch",new(0,1.17f,c.front-.246f),root);
  Piece(radio,"Handset",default,new(.078f,.155f,.057f),dark);
  for(int j=0;j<4;j++)Piece(radio,"Speaker",new(0,j*.017f,-.032f),new(.053f,.006f,.007f),steel);
  Piece(radio,"Whip",new(.021f,.124f,0),new(.008f,.105f,.008f),dark);
  Pack(radio);
 }
 void ServiceLights(Car c){
  bool near=(transform.position-c.root.position).sqrMagnitude<3600;
  if(c.dome)c.dome.enabled=near&&Energized(c)&&(c.interior||c.panels[0].open);
  if(c.beacons==null)return;
  if(ride!=c)c.alarm=false;
  for(int j=0;j<2;j++){
   bool on=c.alarm&&near&&Energized(c)&&(FloorToInt(Time.time*5)%2)==j&&Repeat(Time.time*10,1)<.73f;
   if(on==c.beacons[j].enabled)continue;
   c.beacons[j].enabled=on;c.strobes[j].sharedMaterial=on?warning[j]:paints[steel];
  }
 }
 void AccessoryControls(Car c,Keyboard k,float dt,bool driver){
  if(c.dome&&k.iKey.wasPressedThisFrame)c.interior=!c.interior;
  if(c.beacons!=null&&driver&&k.jKey.wasPressedThisFrame)c.alarm=!c.alarm;
  if(c.tipper){
   if(driver&&k.tKey.wasPressedThisFrame&&c.rb.linearVelocity.sqrMagnitude<.34f){
    c.raised=!c.raised;c.panels[c.panels.Count-1].open=c.raised;
   }
   MoveBed(c,dt);
   if(c.tilt>0){c.brake=true;c.pedal=0;}
  }
  c.needle.localRotation=Quaternion.Euler(0,0,126-Clamp01(Abs(c.speed)*3.6f/130)*252);
  if(Time.time>c.nextDial){
   c.nextDial=Time.time+.14f;
   c.display.text=(c.speed<-.2f?"R":c.gear.ToString())+"  "+RoundToInt(Abs(c.speed)*3.6f)+" km/h\n"+(c.distance/1000).ToString("F2")+" km";
  }
 }
}
