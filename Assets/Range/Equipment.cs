using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using static UnityEngine.Mathf;
public partial class Frontier{
 readonly Dictionary<Rigidbody,int> dropped=new();
 readonly HashSet<int> missing=new();
 float swing,prevRelease;bool struck,alternate;
 void BuildTool(int i){
  if(i==20)return;
  Piece(gun,"Haft",new(0,.095f,0),new(.045f,.42f,.043f),i==17?0x803024:0x654630);
  for(int j=0;j<5;j++)Piece(gun,"Wrap",new(0,-.055f+.024f*j,0),new(.051f,.018f,.049f),dark);
  switch(i){
   case 16:
    Piece(gun,"Poll",new(0,.283f,.024f),new(.068f,.083f,.163f),steel);
    Piece(gun,"Edge",new(0,.262f,.117f),new(.026f,.154f,.066f),0xa3adb1,16);break;
   case 17:
    Piece(gun,"Bend",new(0,.32f,.04f),new(.043f,.053f,.121f),0x803024,-17);
    Piece(gun,"Hook",new(0,.271f,.101f),new(.043f,.105f,.043f),steel,-24);break;
   case 18:
    Piece(gun,"Blade",new(0,.303f,0),new(.018f,.43f,.082f),0x98a2a7,6);
    Piece(gun,"Point",new(0,.533f,.039f),new(.018f,.081f,.06f),0x98a2a7,22);break;
   case 19:Piece(gun,"Maul",new(0,.31f,0),new(.121f,.108f,.254f),steel);break;
  }
 }
 void Eject(Transform feed){
  var e=Instantiate(feed,feed.position,feed.rotation);e.gameObject.SetActive(true);
  e.localScale=Vector3.one;
  var box=e.gameObject.AddComponent<BoxCollider>();box.size=new(.057f,.122f,.069f);
  var rb=e.gameObject.AddComponent<Rigidbody>();rb.mass=.21f;rb.linearVelocity=-hero.right*1.6f;rb.angularVelocity=hero.forward*7;
  Physics.IgnoreCollision(box,feet);Destroy(e.gameObject,3);
 }
 bool PickupWeapon(Keyboard k){
  if(carried||dropped.Count+loose.Count==0)return false;
  var ray=lens.ViewportPointToRay(new(.5f,.5f,0));
  if(!Physics.Raycast(ray,out var h,24,~4,QueryTriggerInteraction.Ignore)||!h.rigidbody||Vector3.Distance(hero.position,h.point)>3)return false;
  if(loose.TryGetValue(h.rigidbody,out int item)){
   prompt="F    Collect "+mods[item];
   if(!k.fKey.wasPressedThisFrame)return false;
   stock[item]++;loose.Remove(h.rigidbody);Destroy(h.rigidbody.gameObject);return true;
  }
  if(!dropped.TryGetValue(h.rigidbody,out int index))return false;
  prompt="F    Recover "+spec[index].title;
  if(!k.fKey.wasPressedThisFrame)return false;
  dropped.Remove(h.rigidbody);missing.Remove(index);Destroy(h.rigidbody.gameObject);SelectGun(index);return true;
 }
 bool Inventory(Keyboard k,Mouse m,float dt,Quaternion q){
  if(k.zKey.wasPressedThisFrame&&slot!=20&&!loading){
   Vector3 p=hero.position+Vector3.up*1.14f+hero.forward*.79f;
   if(Physics.Linecast(chest.position,p,~4,QueryTriggerInteraction.Ignore)){prompt="Clear space to drop";return false;}
   // Loose accessories are separate pickups, with no inventory duplication.
   if(slot<16){
    for(int part=0;part<mods.Length;part++)if(Equipped(part)){
     if(part<4)optics[slot]=0;else parts[slot]&=~(1<<part);
     stock[part]++;DropMod(part);
    }
    foreach(Transform item in gun)if(item.name=="Suppressor"||item.name=="Foregrip"||item.name=="Action"||item.name=="Rail"||item.name=="Optic"||item.name=="Lens")item.gameObject.SetActive(false);
   }
   NormalShadow();gun.SetPositionAndRotation(p,Quaternion.Euler(0,yaw,90));gun.localScale=Vector3.one;
   var box=gun.gameObject.AddComponent<BoxCollider>();
   box.center=slot>=16?new(0,.2f,0):new(0,.043f,spec[slot].length*.5f-.13f);
   box.size=slot>=16?new(.094f,.66f,.172f):new(.133f,.202f,spec[slot].length+.34f);
   var rb=gun.gameObject.AddComponent<Rigidbody>();rb.mass=2.3f;rb.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
   rb.linearVelocity=hero.forward*1.4f;dropped.Add(rb,slot);missing.Add(slot);gun=null;SelectGun(20);
  }
  int choice=slot;float scroll=m.scroll.ReadValue().y;
  if(scroll!=0){
   do choice=(choice+(scroll<0?-1:1)+spec.Length)%spec.Length;while(missing.Contains(choice));
  }
  for(int i=0;i<shortcuts.Length;i++)if(k[shortcuts[i]].wasPressedThisFrame)choice=i;
  if(k.hKey.wasPressedThisFrame)choice=20;
  if(k.vKey.wasPressedThisFrame){
   choice=slot>=16&&slot<19?slot+1:16;
   for(int i=0;i<4&&missing.Contains(choice);i++)choice=16+(choice-15)%4;
  }
  if(choice!=slot&&!missing.Contains(choice))SelectGun(choice);
  if(slot<16)return false;
  delay-=dt;
  if(m.leftButton.wasPressedThisFrame&&delay<=0){
   swing=1;delay=spec[slot].interval;struck=false;alternate=!alternate;sfx.PlayOneShot(swish,.57f);
  }
  swing=Max(0,swing-dt/spec[slot].interval);
  float push=Sin(PI*swing);bool fists=slot==20;
  if(fists&&swing<=0){
   left.gameObject.SetActive(false);right.gameObject.SetActive(false);
   float stride=Sin(phase*PI*2)*Clamp01(pace/2.8f);
   for(int i=0;i<2;i++){
    int side=i==0?-1:1;
    var arm=arms[i];float swingZ=side*stride*.19f;
    var wrist=arm.position+hero.rotation*new Vector3(side*.073f,-.574f+.062f*Abs(stride),.036f+swingZ);
    Solve(arm,elbows[i],hands[i],wrist,hero.rotation*new Vector3(side*.25f,0,-1));
    hands[i].rotation=hero.rotation*Quaternion.Euler(80,side*12,side*8);
   }
   return true;
  }
  var axis=overhead?hero.rotation:q;
  var origin=first?transform.position:chest.position;
  var main=origin+axis*new Vector3(.209f-.17f*push,first?-.207f:0,.304f+.24f*push);
  var off=origin+axis*new Vector3(-.184f+(alternate?.11f*push:0),first?-.19f:0,.33f+(alternate?.27f*push:0));
  if(fists&&alternate)main=origin+axis*new Vector3(.21f,first?-.207f:0,.33f);
  gun.SetPositionAndRotation(main,axis*Quaternion.Euler(18+push*56,-12*push,20-push*49));
  left.gameObject.SetActive(first);right.gameObject.SetActive(first);
  Reach(0,off,axis);Reach(1,main,gun.rotation);
  if(first){BindView(0,off,axis,1);BindView(1,main,gun.rotation,1);}
  if(!struck&&swing>0&&swing<.62f){
   struck=true;
   if(Physics.SphereCast(origin,.16f,axis*Vector3.forward,out var hit,fists?1.31f:1.96f,~4,QueryTriggerInteraction.Collide))
    Strike(hit,fists?21:slot==19?107:slot==16?83:59);
  }
  return true;
 }
}
