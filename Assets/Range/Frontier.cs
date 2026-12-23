using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
public partial class Frontier:MonoBehaviour{
 Transform hero;CharacterController feet;Camera lens;Vector3 velocity;
 float yaw,pitch,vy,ads,kick,delay,flash;bool eyes,first,paused;
 void Start(){
  Basin();
  lens=GetComponent<Camera>();lens.nearClipPlane=.025f;lens.farClipPlane=3500;
  RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=.00088f;
  RenderSettings.fogColor=new(.71f,.78f,.8f);
  if(RenderSettings.sun){RenderSettings.sun.shadows=LightShadows.Soft;RenderSettings.sun.shadowStrength=.75f;}
  hero=new GameObject("Arjun | Scout").transform;hero.gameObject.layer=2;
  hero.position=new(0,land.SampleHeight(Vector3.zero)+.14f,0);
  feet=hero.gameObject.AddComponent<CharacterController>();feet.radius=.31f;feet.height=1.79f;feet.center=Vector3.up*.9f;feet.stepOffset=.32f;feet.slopeLimit=48;
  Scout();Equip();MakeSounds();Yard();Stock();Atmosphere();People();Plan();foreach(var car in fleet)CarLod(car);Lock();
 }
 void Lock(){Cursor.lockState=paused?CursorLockMode.None:CursorLockMode.Locked;Cursor.visible=paused;}
 void OnDisable(){if(paused||wheelOpen||bagOpen)Time.timeScale=1;Cursor.lockState=CursorLockMode.None;Cursor.visible=true;}
 void Update(){
  var k=Keyboard.current;var m=Mouse.current;if(k==null||m==null||!hero)return;
  bool choosing=!paused&&WheelInput(k,m);
  if(choosing&&!wheelOpen)return;
  if(!choosing&&k.mKey.wasPressedThisFrame&&ride==null){
   atlas=!atlas;paused=atlas;Time.timeScale=paused?0:1;Lock();return;
  }
  if(k.escapeKey.wasPressedThisFrame){atlas=false;paused=!paused;Time.timeScale=paused?0:1;Lock();}
  if(paused)return;
  float dt=Time.deltaTime;
  Stream();prompt="";UpdatePost(k,dt);Gates(dt);Forecast(k,dt);ParkedDamage(dt);if(glass)glass.SetFloat("_Rain",rainfall);Residents(k,dt);
  if(ride==null){
   if(k.f1Key.wasPressedThisFrame)ResetAt(0);
   if(k.f2Key.wasPressedThisFrame)ResetAt(20);
   if(k.f6Key.wasPressedThisFrame)ResetAt(40);
   if(k.f3Key.wasPressedThisFrame)ResetAt(30);
   if(k.f5Key.wasPressedThisFrame){
    ResetAt(0);
    var spot=Pad(0,true);spot.x=MainX(spot.z)+4.7f;spot.y=land.SampleHeight(spot)+.11f;
    if(!Physics.CheckCapsule(spot+Vector3.up*.33f,spot+Vector3.up*1.52f,.32f,~4,QueryTriggerInteraction.Ignore)){
     feet.enabled=false;hero.position=spot;feet.enabled=true;yaw=90;pitch=first?33:19;view=eyes?1:0;
    }
   }
  }
  Encounters(dt,k.f4Key.wasPressedThisFrame);
  if(choosing){pulse.enabled=trail.enabled=false;return;}
  if(ride!=null){Drive(k,m,dt);return;}
  if(!carried){VisitDoor(k,dt);if(Interact(k))return;}
  if(k.bKey.wasPressedThisFrame)view=(view+1)%3;
  eyes=view==1;
  var look=m.delta.ReadValue()*lookSpeed*Lerp(1,.48f,ads);
  yaw+=look.x;if(!overhead)pitch=Clamp(pitch-look.y,-73,76);
  hero.rotation=Quaternion.Euler(0,yaw,0);
  var input=new Vector3((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),0,(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0));
  bool aiming=m.rightButton.isPressed&&!loading&&slot<16&&!carried;
  Stance(k,dt);
  float speed=stance>.63f?.83f:stance>.12f?1.37f:stun>0?.45f:aiming?1.64f:k.leftShiftKey.isPressed?5.7f:2.25f;
  velocity=Vector3.MoveTowards(velocity,hero.TransformDirection(Vector3.ClampMagnitude(input,1))*speed,dt*(feet.isGrounded?23:6));
  if(feet.isGrounded)vy=stance<.1f&&k.spaceKey.wasPressedThisFrame?5.7f:-2;
  vy=Max(-23,vy-16*dt);
  var move=velocity+Vector3.up*vy;var end=hero.position+move*dt;
  if(Abs(end.x)>worldSize*.5f-1)move.x=0;if(Abs(end.z)>worldSize*.5f-1)move.z=0;
  if((feet.Move(move*dt)&CollisionFlags.Above)!=0)vy=Min(vy,0);
  var v=feet.velocity;v.y=0;Pose(dt,v.magnitude,input.z<0);Plant(dt,v);Footfall(v);
  ads=MoveTowards(ads,aiming?1:0,dt*6);
  Recover(dt);
  var q=Quaternion.Euler(pitch-kick,yaw+recoil.y,recoil.y*.29f);
  Vector3 eye=hero.position+Vector3.up*(1.627f-stance+.013f*Sin(phase*PI*4)*Clamp01(pace/3));
  Vector3 offset=q*new Vector3(.52f,.21f,-Lerp(3.45f,1.72f,ads));
  if(Physics.SphereCast(eye,.15f,offset.normalized,out var hit,offset.magnitude,~4,QueryTriggerInteraction.Ignore))offset=offset.normalized*Max(0,hit.distance-.1f);
  first=eyes||offset.magnitude<(first?.9f:.63f);
  transform.SetPositionAndRotation(first?eye:eye+offset,q);lens.fieldOfView=Lerp(first?72:65,OpticZoom(),ads);
  body.shadowCastingMode=first?UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly:UnityEngine.Rendering.ShadowCastingMode.On;
  if(overhead){
   first=false;body.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.On;
   var high=Quaternion.Euler(77,yaw,0);
   transform.SetPositionAndRotation(hero.position+Vector3.up*1.12f+hero.forward*6-high*Vector3.forward*13,high);
   lens.fieldOfView=aiming?48:65;
  }
  if(PickupWeapon(k))return;if(!Carry(k,m,q))Combat(k,m,dt,q);
 }
 void OnGUI(){
  if(!hero||spec==null)return;
  if(atlas){DrawAtlas();return;}
  if(wheelOpen||bagOpen){DrawKit();return;}
  var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold,fontSize=Clamp(Screen.width/82,14,25)};
  float x=Screen.width*.5f,y=Screen.height*.5f;
  if(paused){style.fontSize=Clamp(Screen.height/24,12,20);GUI.Box(new(x-300,y-150,600,300),"");GUI.Label(new(x-295,y-142,590,284),"FRONTIER   /   PAUSED\n\nWASD   Move     Shift   Run     Space   Jump\nB   Camera     Q   Wheel     I   Inventory     C   Crouch     Ctrl   Crawl     G   Seat\nLMB   Fire     RMB   Aim     R   Reload\nH   Bare hands    V   Melee    Z   Drop weapon\nF   Pick up / Place    LMB   Throw    X   Drop\nI   Cabin     J   Siren     T   Tipper     RMB   Look\nL   Lights     F7   Rain     F8   Advance 4 hours\nM   Atlas    F9   People     F10   Outfits     Esc   Resume",style);return;}
  YardHud(style);
  GUI.Label(new Rect(Screen.width-151,8,142,44),((int)hour).ToString("00")+" : "+((int)(hour%1*60)).ToString("00"),style);
  if(ride!=null){
   var a=ride.state;
   string status=a.fire?"ENGINE FIRE   /   Exit":a.stalled?"STALLED   /   R ignition":a.heat>.75f?"OVERHEATING":a.engine>.35f?"ENGINE DAMAGE":"";
   GUI.Box(new(Screen.width-320,58,310,54),"");
   GUI.Label(new(Screen.width-320,58,310,54),"Fuel "+RoundToInt(a.fuel*100)+"%   /   "+RoundToInt(20+95*a.heat)+" C   /   H Horn\n"+status,style);return;
  }
  for(int j=-1;j<=1;j+=2){GUI.DrawTexture(new(x+j*9-3,y,6,2),Texture2D.whiteTexture);GUI.DrawTexture(new(x,y+j*9-3,2,6),Texture2D.whiteTexture);}
  if(carried)return;
  ScopeHud(x,y);
  var rect=new Rect(Screen.width-309,Screen.height-85,298,72);
  GUI.Box(rect,"");GUI.Label(rect,spec[slot].title+(slot<16?"   "+rounds[slot]+" / "+spec[slot].capacity:"")+"\n"+(loading?"RELOADING":"B   View     Q   Wheel     R   Reload"),style);
 }
}

