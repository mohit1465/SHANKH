using UnityEngine;
using static UnityEngine.Mathf;
public partial class Frontier{
 readonly Transform[] cuffs=new Transform[2],forearms=new Transform[2],upperSleeves=new Transform[2];
 Transform Sleeve(int sign){
  int i=sign<0?0:1;
  var palm=Group(sign<0?"Support glove":"Trigger glove",default);
  const int leather=0x483e34,trim=0x726450;
  Piece(palm,"Palm",new(sign*.046f,-.015f,-.017f),new(.037f,.097f,.092f),leather);
  Piece(palm,"Heel",new(sign*.024f,-.036f,-.059f),new(.078f,.068f,.047f),dark);
  for(int j=0;j<4;j++){
   float y=.023f-j*.023f;
   bool trigger=sign>0&&j==0;
   Piece(palm,"Knuckle",new(sign*.044f,y,.027f),new(.036f,.022f,.052f),dark);
   Piece(palm,"Finger",new(sign*.011f,y,trigger?.068f:.05f),new(.064f,.021f,.022f),leather).localRotation=Quaternion.Euler(0,sign*(trigger?27:5),0);
   Piece(palm,"Tip",new(-sign*.023f,y,trigger?.066f:.037f),new(.022f,.02f,.032f),dark);
   Piece(palm,"Pad",new(sign*.064f,y,.005f),new(.009f,.015f,.032f),trim);
  }
  Piece(palm,"Thumb",new(-sign*.036f,.012f,-.028f),new(.031f,.034f,.084f),leather,-22);
  Pack(palm);
  forearms[i]=Piece(palm,"Forearm",default,Vector3.one,0x525e50);
  upperSleeves[i]=Piece(palm,"Sleeve",default,Vector3.one,0x424d43);
  cuffs[i]=Piece(palm,"Wrist",default,Vector3.one,dark);
  foreach(var r in palm.GetComponentsInChildren<Renderer>())r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
  return palm;
 }
 void BindView(int i,Vector3 point,Quaternion rot,float scale){
  int sign=i==0?-1:1;
  Transform glove=i==0?left:right;
  glove.localScale=Vector3.one*scale;
  glove.SetPositionAndRotation(point,rot);
  var wrist=glove.TransformPoint(new(sign*.025f,-.034f,-.068f));
  var shoulder=transform.TransformPoint(new Vector3(sign*.233f,-.286f,-.103f)*scale);
  var aim=wrist-shoulder;
  var pole=Vector3.ProjectOnPlane(transform.right*sign*.69f-transform.up,aim).normalized;
  float half=aim.magnitude*.5f;
  var elbow=shoulder+aim*.5f+pole*Sqrt(Max(.0025f*scale*scale,.34f*.34f*scale*scale-half*half));
  void Segment(Transform t,Vector3 a,Vector3 b,float width){
   t.SetPositionAndRotation((a+b)*.5f,Quaternion.LookRotation(b-a,transform.up));
   t.localScale=new(width,width,(a-b).magnitude/scale+.02f);
  }
  Segment(upperSleeves[i],shoulder,elbow,.145f);
  Segment(forearms[i],elbow,wrist,.108f);
  Segment(cuffs[i],Vector3.Lerp(wrist,elbow,.15f),wrist,.119f);
 }

 Transform shadowGun,shadowInsert,shadowSlide;
 Renderer[] weaponRenderers;
 void ShadowPose(Vector3 contact,Quaternion axis,float reach){
  if(!shadowGun){
   shadowGun=Instantiate(gun);shadowGun.name="World pose | "+gun.name;
   shadowInsert=shadowGun.Find("Feed");shadowSlide=shadowGun.Find("Bolt");
   foreach(var r in shadowGun.GetComponentsInChildren<Renderer>(true))r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
   weaponRenderers=gun.GetComponentsInChildren<Renderer>(true);
  }
  shadowGun.gameObject.SetActive(true);
  foreach(var r in weaponRenderers)r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
  var viewGun=gun;gun=shadowGun;
  gun.localScale=Vector3.one;
  gun.SetPositionAndRotation(chest.position+hero.right*.115f+Vector3.up*Lerp(.016f,.127f,ads)+axis*Vector3.forward*(.271f-.054f*reach),viewGun.rotation);
  FitGrip(contact);
  shadowInsert.gameObject.SetActive(insert.gameObject.activeSelf);
  shadowInsert.SetLocalPositionAndRotation(insert.localPosition,insert.localRotation);
  shadowSlide.localPosition=slide.localPosition;
  Reach(0,gun.TransformPoint(contact),gun.rotation);Reach(1,gun.position,gun.rotation);
  gun=viewGun;
 }
 void NormalShadow(){
  if(!shadowGun||!shadowGun.gameObject.activeSelf)return;
  shadowGun.gameObject.SetActive(false);
  foreach(var r in weaponRenderers)if(r)r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.On;
 }
}
