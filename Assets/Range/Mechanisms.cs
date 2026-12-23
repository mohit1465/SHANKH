using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
public partial class Frontier{
 sealed class Condition {
  public float engine,gearbox,radiator,fuelTank,wire,heat,fuel=1,oil=1,coolant=1,pipeWear,run,emit,scrape;
  public bool stalled,fire,wrecked;public float burning,smoulder;
  public Light firelight;
  public Vector3 inertia,previous;
  public Transform lever,pipe,fan,block,shaft,rpmNeedle,antenna,crate,heatWave,exhaustWave;
  public Vector3 cargo;
  public readonly Transform[] belts=new Transform[2],mirrors=new Transform[2],wipers=new Transform[2],bumpers=new Transform[2],flaps=new Transform[2],springs=new Transform[4];
  public readonly float[] flat=new float[4],rubber=new float[4],rim=new float[4],spring=new float[4],radius=new float[4],bumper=new float[2],mirror=new float[2];
  public float wipe,bladeLength,glassWidth;
  public Quaternion glassTilt;
  public Vector3 glassOrigin;
  public int crashes;
  public float power=>stalled||fuel<=0?0:Clamp01(1-.74f*engine-.32f*Max(0,heat-.65f)-.24f*gearbox);
 }
 bool Energized(Car c)=>c.state.wire<.35f||c.state.wire<.97f&&PerlinNoise(Time.time*15,6)>.44f*c.state.wire;
 // Measure the windscreen in car space. Both blades and the rain mask use the same plane.
 void GlazingPlane(Car c){
  var a=c.state;
  a.glassTilt=Quaternion.identity;
  a.glassOrigin=new(0,1.113f,c.front);
  a.glassWidth=c.width*.9f;
  float reach=c.top-1.174f;
  if(c.imported){
   float area=0;
   foreach(var pane in c.panes){
    if(pane.parent!=c.shell)continue;
    var v=pane.GetComponent<MeshFilter>().sharedMesh.vertices;
    for(int j=0;j<v.Length;j+=3){
     var normal=Vector3.Cross(v[j+1]-v[j],v[j+2]-v[j]);
     if(Abs(normal.z)<=area||((v[j]+v[j+1]+v[j+2])/3).z<c.front-.19f)continue;
     area=Abs(normal.z);
     normal/=normal.z;
     var bounds=new Bounds(v[j],Vector3.zero);
     foreach(var p in v)if(Abs(Vector3.Dot(p-v[j],normal))<.022f)bounds.Encapsulate(p);
     a.glassTilt=Quaternion.AngleAxis(-Atan(normal.y)*Rad2Deg,Vector3.right);
     float low=bounds.min.y+.026f;
     a.glassOrigin=new(0,low,v[j].z+(v[j].y-low)*normal.y);
     a.glassWidth=bounds.extents.x;
     reach=bounds.size.y*Sqrt(1+normal.y*normal.y)-.071f;
    }
   }
  }
  a.bladeLength=Clamp(Min(reach,a.glassWidth*.77f),.23f,.83f);
 }
 void Mechanisms(Car c){
  var a=c.state;var t=c.root;float l=c.length,w=c.width;
  a.pipe=Group("Tailpipe",new(w*.53f,.362f,c.bike?-.58f:-l+.54f),t);
  Piece(a.pipe,"Silencer",new(0,0,-.19f),new(.13f,.121f,.393f),steel);
  Piece(a.pipe,"Tip",new(0,0,-.484f),new(.081f,.077f,.29f),iron);
  Piece(a.pipe,"Outlet",new(0,0,-.636f),new(.059f,.054f,.01f),dark);
  Pack(a.pipe);
  a.heatWave=Group("Shimmer",new(0,1.35f,l-.47f),t);
  var sheet=GameObject.CreatePrimitive(PrimitiveType.Quad);
  sheet.GetComponent<Collider>().enabled=false;Destroy(sheet.GetComponent<Collider>());
  sheet.transform.SetParent(a.heatWave,false);
  sheet.transform.localScale=new(1.54f,.94f,1);
  var r=sheet.GetComponent<Renderer>();r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
  if(!thermal){thermal=new Material(Resources.Load<Shader>("HeatWave"));subjectMaterials.Add(thermal);}
  r.sharedMaterial=thermal;a.heatWave.gameObject.SetActive(false);
  a.exhaustWave=Instantiate(a.heatWave,t);
  a.exhaustWave.localPosition=a.pipe.localPosition+new Vector3(0,.18f,-.96f);
  a.exhaustWave.localScale=Vector3.one*.46f;
  if(c.bike)return;
  GlazingPlane(c);
  var dial=c.needle.parent;
  var dialRoot=Group("Tachometer",new(-.182f,0,0),dial);
  Piece(dialRoot,"Rim",default,new(.118f,.12f,.057f),dark);
  for(int i=-4;i<=4;i++){
   var rot=Quaternion.Euler(0,0,i*31);
   Piece(dialRoot,"Tick",rot*Vector3.up*.045f-Vector3.forward*.034f,new(.006f,.014f,.006f),i<-2?0xd14d37:0xd3c793).localRotation=rot;
  }
  Pack(dialRoot);a.rpmNeedle=Group("RPM",new(0,0,-.04f),dialRoot);
  Piece(a.rpmNeedle,"Pointer",new(0,.02f,0),new(.005f,.043f,.006f),0xe9be60);
  a.lever=Group("Gear lever",new(.074f,.774f,c.front-.391f),t);
  Piece(a.lever,"Shift",new(0,.107f,0),new(.042f,.23f,.044f),iron);
  Piece(a.lever,"Knob",new(0,.236f,0),new(.082f,.071f,.084f),dark);
  a.block=t.Find(c.imported?"Power unit":"Engine");
  a.shaft=Group("Drive shaft",new(0,.256f,0),t);
  Piece(a.shaft,"Shaft",default,new(.093f,.084f,l*1.2f),steel);
  Piece(a.shaft,"Coupling",new(.046f,0,-l*.47f),new(.035f,.109f,.149f),cement);
  a.fan=Group("Radiator fan",new(0,.84f,l-.178f),t);
  for(int j=0;j<5;j++){
   var rot=Quaternion.Euler(0,0,j*72);
   Piece(a.fan,"Blade",rot*Vector3.up*.103f,new(.069f,.162f,.031f),iron).localRotation=rot;
  }
  Pack(a.fan);
  a.antenna=Group("Whip",new(-w*.51f,c.top-.045f,c.rear+.243f),t);
  Piece(a.antenna,"Antenna",new(0,.467f,0),new(.018f,.951f,.018f),dark);
  for(int j=0;j<2;j++){
   int s=j==0?1:-1;
   var mount=c.panels[j].pivot;
   a.mirrors[j]=Group("Wing mirror",new(.074f*s,.578f,-.099f),mount);
   Piece(a.mirrors[j],"Casing",new(s*.098f,0,0),new(.204f,.131f,.091f),dark);
   Piece(a.mirrors[j],"Silver",new(s*.104f,0,-.053f),new(.156f,.09f,.009f),0x73929a);
   a.bumpers[j]=Group("Impact bar",new(0,.465f,(l+.031f)*s),t);
   Piece(a.bumpers[j],"Bumper",default,new(w*1.92f,.157f,.173f),steel);
   for(int side=-1;side<=1;side+=2)Piece(a.bumpers[j],"Overrider",new(.59f*w*side,0,s*.092f),new(.134f,.22f,.094f),dark);
   Pack(a.bumpers[j]);
   var foot=a.glassOrigin+a.glassTilt*new Vector3((j==0?.09f:-.84f)*a.glassWidth,0,.032f);
   var arm=a.wipers[j]=Group("Wiper",foot,t);
   arm.localRotation=a.glassTilt*Quaternion.AngleAxis(4,Vector3.forward);
   arm.gameObject.SetActive(!c.name.StartsWith("Open Scout"));
   Piece(arm,"Blade",new(.56f*a.bladeLength,0,0),new(.88f*a.bladeLength,.021f,.021f),dark);
   Piece(arm,"Joint",new(.18f*a.bladeLength,-.012f,.012f),new(.36f*a.bladeLength,.029f,.023f),iron);
   var chair=c.seats[j];a.belts[j]=Group("Seat belt",chair+new Vector3(s*.27f,.622f,-.13f),t);
   Piece(a.belts[j],"Webbing",new(0,-.287f,0),new(.052f,.593f,.018f),dark);
   var rear=c.tyres[2+j].localPosition;
   a.flaps[j]=Group("Mud flap",new(rear.x,.409f,rear.z-rear.y-.044f),t);
   Piece(a.flaps[j],"Rubber",new(0,-.145f,0),new(.26f,.28f,.034f),dark);
  }
  for(int i=0;i<4;i++){
   var p=c.tyres[i].localPosition;
   var spring=a.springs[i]=Group("Coil",new(.78f*p.x,p.y+.09f,p.z),t);
   for(int j=0;j<6;j++)Piece(spring,"Turn",new(0,.043f*j,0),new(.114f,.019f,.117f),iron,j%2==0?7:-7);
   Pack(spring);
  }
  if(c.name.StartsWith("Farm Pickup")||c.name.StartsWith("TRUCK FLAT")){
   a.cargo=new(0,1.21f,-l+.99f);a.crate=Group("Field case",a.cargo,t);
   Piece(a.crate,"Trunk",default,new(.793f,.386f,.573f),0x797247);
   for(int i=-1;i<=1;i+=2)Piece(a.crate,"Strap",new(i*.27f,0,0),new(.062f,.404f,.589f),iron);
  }
 }
 Material thermal;
 void AnimateCar(Car c,Keyboard k,float dt,bool driver){
  var a=c.state;float t=Time.time;
  if(driver&&k.hKey.wasPressedThisFrame&&Energized(c))sfx.PlayOneShot(horn,.34f);
  if(driver&&k.rKey.wasPressedThisFrame&&Energized(c)&&a.engine<.97f&&a.heat<.94f&&a.fuel>0)a.stalled=false;
  bool running=driver&&a.power>0;
  if(!running)c.pedal=0;
  a.heatWave.gameObject.SetActive(running&&(a.heat>.72f||c.rpm>3700));
  a.heatWave.rotation=transform.rotation;
  a.exhaustWave.gameObject.SetActive(running&&a.pipe.gameObject.activeSelf&&c.rpm>3200);
  a.exhaustWave.rotation=transform.rotation;
  if(a.pipe)a.pipe.localRotation=Quaternion.Euler(-a.pipeWear*29+(running?Sin(c.roll)*2:0),0,0);
  if(c.bike)return;
  float rev=running?c.rpm:0;
  a.rpmNeedle.localRotation=Quaternion.Euler(0,0,124-rev*.041f);
  a.shaft.Rotate(0,0,c.wheels[2].enabled?c.wheels[2].rpm*dt*6:0);
  a.fan.Rotate(0,0,dt*rev*1.22f);
  a.lever.localRotation=Quaternion.Slerp(a.lever.localRotation,Quaternion.Euler(c.shift>0?0:c.speed<-.1f?21:c.gear%2==0?14:-14,0,8-((c.gear-1)/2)*8),dt*16);
  if(a.block)a.block.localRotation=Quaternion.Euler(0,0,running?Sin(c.roll)*(.57f+a.engine):0);
  a.antenna.localRotation=Quaternion.Euler(-Abs(c.speed)*1.15f-a.inertia.z*7,0,12*a.inertia.x+Sin(t*8)*c.shock*21);
  if(a.crate)a.crate.localPosition=Vector3.Lerp(a.crate.localPosition,a.cargo-Vector3.Scale(a.inertia,new(.38f,0,.36f)),dt*6);
  if((rainfall>.08f&&Energized(c))||a.wipe>0){
   a.wipe+=dt*(.42f+rainfall*.81f);
   if(a.wipe>=1)a.wipe=0;
  }
  for(int j=0;j<2;j++){
   int s=j==0?1:-1;
   if(j==0&&ride==c){
    Shader.SetGlobalMatrix("_CabinSpace",Matrix4x4.TRS(a.glassOrigin,a.glassTilt,Vector3.one).inverse*c.root.worldToLocalMatrix);
    Shader.SetGlobalVector("_WipeRange",new(a.glassWidth,a.bladeLength,0,a.wipe>0?.07f+1.34f*Sin(PI*a.wipe):0));
   }
   a.wipers[j].localRotation=a.glassTilt*Quaternion.AngleAxis(4+77*Sin(PI*a.wipe),Vector3.forward);
   if(a.mirrors[j])a.mirrors[j].localRotation=Quaternion.Euler(0,Sin(c.roll)*.75f,-s*a.mirror[j]*70+Sin(t*23)*c.shock*13);
   a.flaps[j].localRotation=Quaternion.Euler(Abs(c.speed)*1.2f+Sin(t*13)*c.shock*22,0,0);
   a.belts[j].localRotation=Quaternion.Euler(seat==j?-24:-4,0,(seat==j?-37*s:0)+a.inertia.x*6);
  }
 }
}
