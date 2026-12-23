using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
public partial class Frontier{
 readonly Dictionary<Collider,(Car car,int index)> tyreHits=new();
 readonly Dictionary<Collider,float> fractures=new();
 bool ImpactCar(RaycastHit h,int damage){
  var col=h.collider;
  if(glazing.Contains(col)){
   fractures.TryGetValue(col,out float old);
   float wear=fractures[col]=old+damage/97f;
   if(wear>=1)return BreakWindow(col,h.point);
   var p=Vector3.Scale(col.transform.InverseTransformPoint(h.point),col.transform.lossyScale);
   var block=new MaterialPropertyBlock();
   block.SetVector("_Fracture",new(p.x,p.y,p.z,wear));
   col.GetComponent<Renderer>().SetPropertyBlock(block);
   Burst(h.point,h.normal,0xb8d1d4,6,.22f);return true;
  }
  if(tyreHits.TryGetValue(col,out var tyre)){
   var state=tyre.car.state;int j=tyre.index;
   float last=state.rubber[j];state.rubber[j]=Clamp01(last+damage/83f);
   if(last<.76f&&state.rubber[j]>=.76f)sfx.PlayOneShot(blow,.34f);
   if(tyre.car.rb.isKinematic){
    float flat=Clamp01(state.rubber[j]/.76f);
    state.flat[j]=flat;
    tyre.car.hubs[j].localScale=new(1+.07f*flat,1-.28f*flat,1);
    tyre.car.hubs[j].position-=tyre.car.root.up*state.radius[j]*.28f*(flat-Clamp01(last/.76f));
   }
   Burst(h.point,h.normal,0x302e29,9,.29f);return true;
  }
  foreach(var c in fleet){
   bool found=col.transform.IsChildOf(c.root);
   if(!found)foreach(var pair in c.proxies)if(pair.copy==col.transform){found=true;break;}
   if(!found)continue;
   var a=c.state;
   var p=c.root.InverseTransformPoint(h.point);
   Scar(c,h.point,h.normal,0x2e2623,.072f);
   Burst(h.point,h.normal,0xe3a056,8,.21f);
   if(a.wrecked)return true;
   a.engine=Clamp01(a.engine+damage/(p.z>c.length*.48f?410f:1440f));
   if(p.z<-c.length*.6f)a.fuelTank=Clamp01(a.fuelTank+damage/415f);
   if(a.engine>.83f&&a.fuel>.05f)a.fire=true;
   return true;
  }
  return false;
 }
 void Sentry(Resident r,float dt){
  r.burstDelay-=dt;
  var start=r.root.position+Vector3.up*1.36f;
  Subject target=null;
  float closest=38;Vector3 aim=default;
  for(int i=44;i<subjects.Length;i++){
   var a=subjects[i];if(a.hits<=0||!a.root.gameObject.activeInHierarchy)continue;
   var delta=a.root.position+Vector3.up*(a.legs!=null?.58f:1.09f)-start;
   float d=delta.magnitude;
   if(d>=closest)continue;
   if(Physics.Raycast(start,delta,out var hit,d,~0,QueryTriggerInteraction.Ignore)&&!hit.transform.IsChildOf(a.root))continue;
   target=a;closest=d;aim=delta;
  }
  if(target==null)return;
  r.root.rotation=Quaternion.RotateTowards(r.root.rotation,Quaternion.LookRotation(Vector3.ProjectOnPlane(aim,Vector3.up)),dt*510);
  if(r.burstDelay>0||Vector3.Dot(aim.normalized,r.root.forward)<.91f)return;
  var muzzle=start+aim.normalized*.58f;
  Burst(muzzle,aim.normalized,0xffaa44,4,.051f);
  sfx.PlayOneShot(reports[3,Random.Range(0,3)],.18f*Clamp01(1-Vector3.Distance(hero.position,start)/54));
  Wound(target,new RaycastHit{point=start+aim,normal=-aim.normalized},26,aim.normalized,0);
  r.burstDelay=--r.magazine%3==0?.91f:.18f;
  if(r.magazine==0){r.magazine=18;r.burstDelay=2.35f;}
 }
}