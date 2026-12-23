using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
public partial class Frontier {
 Mesh sample;
 readonly List<Vector3> samplePoints=new(14000);

 // Detailed collision only on a shot, and only for subjects near the sight line.
 Vector3 FireAt(Ray ray,Vector3 origin,int damage){
  if(!sample){sample=new Mesh();generated.Add(sample);}
  bool obstruction=Physics.Raycast(ray,out var world,600,~260,QueryTriggerInteraction.Collide);
  float nearest=obstruction?world.distance:600;
  Subject victim=null;
  int region=0;
  Vector3 normal=default;
  for(int i=0;i<20;i++){
   var a=subjects[i];
   if(a.hits<=0||!a.root.gameObject.activeInHierarchy)continue;
   var skin=a.motion.body;
   if(!skin.bounds.IntersectRay(ray,out float distance)||distance>nearest)continue;
   skin.BakeMesh(sample);sample.GetVertices(samplePoints);
   var t=skin.transform;
   Vector3 start=t.InverseTransformPoint(ray.origin),dir=t.InverseTransformVector(ray.direction);
   var tri=a.surface;
   for(int j=0;j<tri.Length;j+=3){
    int x=tri[j],y=tri[j+1],z=tri[j+2];
    Vector3 p=samplePoints[x],u=samplePoints[y]-p,v=samplePoints[z]-p;
    var cross=Vector3.Cross(dir,v);
    float det=Vector3.Dot(u,cross);
    if(Abs(det)<.00000001f)continue;
    var diff=start-p;
    float b=Vector3.Dot(diff,cross)/det;
    if(b<0||b>1)continue;
    var q=Vector3.Cross(diff,u);
    float c=Vector3.Dot(dir,q)/det;
    if(c<0||c+b>1)continue;
    float depth=Vector3.Dot(v,q)/det;
    if(depth<=0||depth>=nearest)continue;
    nearest=depth;victim=a;
    int left=a.zones[x],right=a.zones[y],last=a.zones[z];
    region=left==right||left==last?left:right==last?right:
      1-b-c>Max(b,c)?left:b>c?right:last;
    normal=t.TransformDirection(Vector3.Cross(u,v).normalized)*Sign(det);
   }
  }
  Vector3 point=ray.GetPoint(nearest);
  if(!first&&!overhead&&Vector3.Dot(point-origin,hero.forward)<.1f){
   point=origin+transform.forward*40;victim=null;obstruction=false;
  }
  if(Physics.Raycast(origin,point-origin,out var cover,Max(0,Vector3.Distance(point,origin)-.015f),~260,QueryTriggerInteraction.Collide)){
   Strike(cover,damage);return cover.point;
  }
  if(victim!=null){
   Wound(victim,new RaycastHit{point=point,normal=normal},damage,(point-origin).normalized,region);
  }else if(obstruction)Strike(world,damage);
  return point;
 }
}
