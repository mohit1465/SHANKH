using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using static UnityEngine.Mathf;
public partial class Frontier{
 readonly int[] powerPerHit={37,28,89,23,112,43,31,54,76,47,83,32,139,27,52,35};
 readonly float[] kickScale={1,.88f,1.13f,.67f,1.19f,.9f,.84f,1.24f,.94f,1.05f,.78f,.73f,1.34f,.71f,1.16f,.98f};
 readonly int[] optics=new int[16],parts=new int[16],stock={1,1,1,1,2,2,2};
 readonly string[] mods={"Reflex","Holo 2x","Scout 4x","Range 8x","Suppressor","Grip","Fast action"};
 readonly Dictionary<Rigidbody,int> loose=new();
 bool wheelOpen,bagOpen;
 int highlight;
 Vector2 stick;
 bool Equipped(int i)=>slot<16&&(i<4?optics[slot]==i+1:(parts[slot]&(1<<i))!=0);
 float OpticZoom()=>slot>=16||optics[slot]==0?spec[slot].zoom:optics[slot] switch{1=>46,2=>32,3=>18,_=>9};
 void FitMods(Gun g){
  if(optics[slot]>0){
   float depth=.055f*optics[slot];
   Piece(gun,"Rail",new(0,.139f,.024f),new(.052f,.049f,.14f),steel);
   Piece(gun,"Optic",new(0,.181f,.025f),new(.069f,.068f,depth),dark);
   Piece(gun,"Lens",new(0,.181f,.022f-depth*.5f),new(.051f,.045f,.009f),0x527278);
  }
  if(Equipped(4))Piece(gun,"Suppressor",new(0,.083f,g.length+.074f),new(.055f,.055f,.161f),steel);
  if(Equipped(5))Piece(gun,"Foregrip",new(0,-.012f,g.length*.61f),new(.043f,.144f,.054f),dark);
  if(Equipped(6))Piece(gun,"Action",new(.039f,.067f,.062f),new(.011f,.039f,.105f),0xc69851);
 }
 void TogglePart(int i){
  if(slot>=16)return;
  bool remove=Equipped(i);
  if(!remove&&stock[i]==0)return;
  stock[i]+=remove?1:-1;
  if(i<4){
   if(!remove&&optics[slot]>0)stock[optics[slot]-1]++;
   optics[slot]=remove?0:i+1;
  }else parts[slot]^=1<<i;
  SelectGun(slot);
 }
 void DropMod(int i){
  if(stock[i]==0)return;
  var t=Group(mods[i],hero.position+Vector3.up+hero.forward*.92f+hero.right*((i-3)*.21f));
  Piece(t,"Case",default,new(.17f,.088f,.28f),steel);
  Piece(t,"Mark",new(0,.047f,0),new(.12f,.02f,.05f),0xffb649);
  t.gameObject.AddComponent<BoxCollider>().size=new(.17f,.103f,.28f);
  loose.Add(t.gameObject.AddComponent<Rigidbody>(),i);stock[i]--;
 }
 bool WheelInput(Keyboard k,Mouse m){
  if(ride!=null||carried)return false;
  if(!wheelOpen&&(k.iKey.wasPressedThisFrame||bagOpen&&k.escapeKey.wasPressedThisFrame)){
   bagOpen=!bagOpen;Time.timeScale=bagOpen?0:1;
   Cursor.visible=bagOpen;Cursor.lockState=bagOpen?CursorLockMode.None:CursorLockMode.Locked;
   return true;
  }
  if(bagOpen)return true;
  return WheelSelection(k.qKey.isPressed,k.escapeKey.wasPressedThisFrame,m.delta.ReadValue());
 }
 bool WheelSelection(bool held,bool cancel,Vector2 delta){
  if(!wheelOpen&&held){
   wheelOpen=true;Time.timeScale=.13f;stick=default;highlight=slot;
  }
  if(!wheelOpen)return false;
  stick=Vector2.ClampMagnitude(stick+delta,150);
  if(stick.magnitude>23){
   int count=stick.magnitude>85?16:5;
   highlight=RoundToInt(Repeat(Atan2(stick.x,stick.y)/(PI*2),1)*count)%count+(count==5?16:0);
  }
  if(!held||cancel){
   wheelOpen=false;Time.timeScale=1;
   if(!cancel&&!missing.Contains(highlight))SelectGun(highlight);
  }
  return true;
 }
 void Ink(Rect r,Color color){
  var old=GUI.color;GUI.color=color;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=old;
 }
 void DrawKit(){
  float x=Screen.width*.5f,y=Screen.height*.5f;
  float scale=Min(x/480,y/354);
  var old=GUI.matrix;GUIUtility.ScaleAroundPivot(Vector2.one*scale,new(x,y));
  Color darkInk=new(.045f,.079f,.083f,.96f),gold=new(.95f,.62f,.18f);
  var text=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=15,fontStyle=FontStyle.Bold};
  if(wheelOpen){
   Ink(new(x-620,y-420,1240,840),new(0,0,0,.46f));
   for(int i=0;i<spec.Length;i++){
    float a=PI*2*(i<16?i/16f:(i-16)/5f),radius=i<16?275:129;
    var r=new Rect(x+Sin(a)*radius-58,y-Cos(a)*radius-21,116,42);
    Ink(r,darkInk);Ink(new(r.x,r.y,116,3),highlight==i?gold:Color.gray);
    text.normal.textColor=missing.Contains(i)?Color.gray:highlight==i?gold:Color.white;
    GUI.Label(r,spec[i].title+(i<16?"\n"+rounds[i]+" / "+spec[i].capacity:""),text);
   }
   text.normal.textColor=gold;
   GUI.Label(new(x-89,y-39,178,78),spec[highlight].title+"\nRELEASE Q",text);
   Ink(new(x+stick.x*1.72f-4,y-stick.y*1.72f-4,8,8),gold);
  }else{
   Ink(new(x-394,y-259,788,518),darkInk);Ink(new(x-394,y-259,788,4),gold);
   GUI.Label(new(x-360,y-238,720,38),"DRSS   /   FIELD INVENTORY                         I   CLOSE",text);
   for(int i=0;i<spec.Length;i++){
    var r=new Rect(x-373+i%3*118,y-170+i/3*52,113,48);
    GUI.enabled=!missing.Contains(i);GUI.backgroundColor=slot==i?gold:Color.white;
    if(GUI.Button(r,spec[i].title+(i<16?"\n"+rounds[i]+" / "+spec[i].capacity:"")))SelectGun(i);
   }
   GUI.backgroundColor=Color.white;
   for(int i=0;i<mods.Length;i++){
    float z=y-170+i*52;
    GUI.enabled=slot<16&&(stock[i]>0||Equipped(i));
    if(GUI.Button(new(x+20,z,252,44),mods[i]+"   ×"+stock[i]+(Equipped(i)?"   REMOVE":"   FIT")))TogglePart(i);
    GUI.enabled=stock[i]>0;if(GUI.Button(new(x+282,z,83,44),"DROP"))DropMod(i);
   }
   GUI.enabled=true;
   GUI.Label(new(x-364,y+207,728,31),slot<16?spec[slot].title+"    /    DMG "+powerPerHit[slot]+"     RPM "+RoundToInt(60/spec[slot].interval*(Equipped(6)?1/.86f:1))+"     FOV "+OpticZoom():spec[slot].title,text);
  }
  GUI.matrix=old;
 }
 void ScopeHud(float x,float y){
  if(ads<.88f||slot>=16||optics[slot]==0)return;
  int level=optics[slot];var red=new Color(1,.25f,.11f);
  Ink(new(x-2,y-2,4,4),red);
  if(level<2)return;
  float r=y*.78f;
  for(int j=0;j<128;j++){
   float a=PI*2*j/128;
   Ink(new(x+Cos(a)*(level==2?27:r)-2,y+Sin(a)*(level==2?27:r)-2,4,4),Color.black);
  }
  if(level<3)return;
  for(int j=-8;j<=8;j++)if(j!=0){
   Ink(new(x+j*14,y-4,1,9),Color.black);Ink(new(x-4,y+j*14,9,1),Color.black);
  }
  for(int i=0;i<180;i++){
   float yy=(i+.5f)*2*y/180-y,dx=Sqrt(Max(0,r*r-yy*yy));
   Ink(new(0,y+yy-y/180,x-dx,y/90+1),Color.black);Ink(new(x+dx,y+yy-y/180,x-dx,y/90+1),Color.black);
  }
 }
}