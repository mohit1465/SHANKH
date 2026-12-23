using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
public partial class Frontier{
 readonly HashSet<Collider> glazing=new();
 void Window(Car c,Transform pane,Vector3 center,Vector3 size){
  var box=pane.gameObject.AddComponent<BoxCollider>();
  box.center=center;box.size=size;box.isTrigger=true;
  glazing.Add(box);c.panes.Add(pane);
 }
 bool BreakWindow(Collider col,Vector3 point){
  if(!glazing.Remove(col))return false;
  col.gameObject.SetActive(false);
  Burst(point,Vector3.up,0xb6dcde,27,.55f);
  sfx.PlayOneShot(blow,.18f);return true;
 }
 void Lining(Car c,Transform trim){
  float w=c.width,f=c.front,b=c.rear;
  float front=f+.036f,back=b-.038f;
  float floor=c.seats[0].y-.191f;
  void Panel(Vector3 p,Vector3 s,int shade)=>Piece(trim,"Liner",p,s,shade);
  Panel(new(0,floor,(front+back)/2),new(1.82f*w,.074f,front-back),dark);
  Panel(new(0,floor+.243f,front),new(w*1.76f,.48f,.087f),steel);
  Panel(new(0,floor+.281f,back),new(w*1.81f,.581f,.096f),dark);
  for(int side=-1;side<=1;side+=2){
   Panel(new(w*.87f*side,floor+.085f,(front+back)/2),new(.131f,.222f,front-back),steel);
   for(int axle=0;axle<2;axle++){
    var wheel=c.tyres[axle*2+(side<0?1:0)].localPosition;
    float radius=Max(.34f,wheel.y);
    float x=side*Min(Abs(wheel.x)-.126f,w*.78f);
    Panel(new(x,radius*1.39f,wheel.z),new(.122f,radius*1.61f,2.18f*radius),dark);
    for(int k=-2;k<=2;k++){
     float angle=k*33*Deg2Rad;
     Piece(trim,"Arch",new(x,radius+Cos(angle)*radius*1.25f,wheel.z+Sin(angle)*radius*1.25f),
      new(.21f,.061f,radius*.79f),steel,k*33);
    }
   }
  }
  if(c.imported&&c.name.StartsWith("SEDAN-SPORTS")){
   Panel(new(0,1.037f,front-.03f),new(1.35f,.15f,.213f),dark);
  }
  if(c.imported&&back>-c.length+.35f){
   float depth=c.length+back;
   Panel(new(0,.785f,-c.length+depth/2),new(w*1.6f,.075f,depth),dark);
   if(c.name.StartsWith("AMBULANCE")){
    Panel(new(-.423f,.994f,-c.length+depth*.5f),new(.6f,.41f,depth*.78f),steel);
    Panel(new(-.423f,1.235f,-c.length+depth*.5f),new(.63f,.1f,depth*.79f),0xb6c4aa);
    for(int j=0;j<3;j++)Panel(new(.598f,1.05f+j*.43f,-c.length+depth*.53f),new(.397f,.389f,depth*.73f),j%2==0?0x7e9898:0xced1bc);
   }
  }
  // Seal the windscreen edges on upright cabs. Leave the central view unobstructed.
  if(!c.imported&&!c.name.StartsWith("Open Scout")){
   for(int side=-1;side<=1;side+=2){
    Panel(new(side*w*.949f,(c.top+1.08f)/2,f),new(.115f,c.top-1.04f,.119f),dark);
    Panel(new(side*w*.94f,(c.top+1.08f)/2,b),new(.142f,c.top-1.04f,.119f),dark);
   }
   Panel(new(0,c.top-.06f,f),new(1.9f*w,.115f,.13f),dark);
   Panel(new(0,1.068f,f),new(1.9f*w,.114f,.135f),dark);
  }
  Panel(new(-.31f,1.026f,f-.11f),new(.48f,.162f,.15f),steel);
  for(int n=0;n<8;n++)Panel(new(-.46f+n*.043f,1.029f,f-.193f),new(.022f,.091f,.022f),dark);
  Panel(new(.021f,1.024f,f-.14f),new(.192f,.107f,.15f),dark);
  Panel(new(.021f,1.034f,f-.218f),new(.145f,.061f,.012f),0x426359);
  foreach(var p in c.seats){
   Panel(p-Vector3.up*.147f,new(.442f,.147f,.414f),dark);
   Panel(p+new Vector3(0,.341f,-.253f),new(.521f,.628f,.084f),steel);
   for(int j=0;j<3;j++)Panel(p+new Vector3(0,.19f+.121f*j,-.167f),new(.387f,.023f,.052f),dark);
  }
 }
 // One baked silhouette per material class beyond the interaction range.
 void CarLod(Car c){
  for(int j=0;j<c.wheels.Length;j++){
   var hit=c.hubs[j].gameObject.AddComponent<SphereCollider>();hit.radius=c.wheels[j].radius*.97f;hit.isTrigger=true;
   tyreHits[hit]=(c,j);
  }
  var near=c.root.GetComponentsInChildren<Renderer>();
  var far=new List<Renderer>();
  var paint=new List<CombineInstance>();var colors=new List<Color32>();
  var shell=new List<CombineInstance>();
  foreach(var r in near){
   if(!r.TryGetComponent<MeshFilter>(out var f)||!f.sharedMesh||r.sharedMaterial==thermal)continue;
   if(!f.sharedMesh.isReadable)continue;
   var m=r.sharedMaterial;
   if(m!=livery&&m!=glass&&!paints.ContainsValue(m))continue;
   var item=new CombineInstance{mesh=f.sharedMesh,transform=c.root.worldToLocalMatrix*f.transform.localToWorldMatrix};
   if(m==livery)shell.Add(item);
   else{
    if(r.bounds.size.sqrMagnitude<.072f)continue;
    paint.Add(item);Color32 color=m==glass?new Color(.035f,.071f,.083f):m.color.linear;
    for(int j=0;j<item.mesh.vertexCount;j++)colors.Add(color);
   }
  }
  void Bake(List<CombineInstance> parts,Material mat){
   if(parts.Count==0)return;
   var mesh=new Mesh{indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};generated.Add(mesh);
   mesh.CombineMeshes(parts.ToArray());if(mat==district&&colors.Count==mesh.vertexCount)mesh.SetColors(colors);
   var o=Group("Distant body",default,c.root).gameObject;
   o.AddComponent<MeshFilter>().sharedMesh=mesh;var r=o.AddComponent<MeshRenderer>();r.sharedMaterial=mat;far.Add(r);
  }
  Bake(paint,district);Bake(shell,livery);
  var group=c.root.GetComponent<LODGroup>();
  group.SetLODs(new[]{new LOD(Clamp(c.length*.057f,.082f,.28f),near),new LOD(.018f,far.ToArray())});
  group.RecalculateBounds();
 }
}