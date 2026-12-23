using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
public partial class Frontier{
 string prompt="";
 float hp=100;
 Transform Group(string title,Vector3 point,Transform parent=null){
  var t=new GameObject(title).transform;t.SetParent(parent,false);t.localPosition=point;return t;
 }
 void Solid(Transform parent,Vector3 p,Vector3 size){
  var c=parent.gameObject.AddComponent<BoxCollider>();c.center=p;c.size=size;
 }
 void Pack(Transform root){
  var sets=new Dictionary<Material,List<CombineInstance>>();
  for(int i=root.childCount-1;i>=0;i--){
   var t=root.GetChild(i);
   if(!t.TryGetComponent<MeshFilter>(out var mf)||t.childCount!=0||t.GetComponent<Collider>())continue;
   var m=t.GetComponent<MeshRenderer>().sharedMaterial;
   if(!sets.ContainsKey(m))sets[m]=new();
   sets[m].Add(new CombineInstance{mesh=mf.sharedMesh,transform=root.worldToLocalMatrix*t.localToWorldMatrix});
   t.gameObject.SetActive(false);t.SetParent(null,false);Destroy(t.gameObject);
  }
  foreach(var pair in sets){
   var mesh=new Mesh();mesh.CombineMeshes(pair.Value.ToArray());generated.Add(mesh);
   var t=Group("Trim",default,root);t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=pair.Key;
  }
 }
 Vector3 Pad(int i,bool west){
  if(!west&&i>=40){
   // Seeded roadside parking locations, independent of the proving ground fleet.
   float roadZ=new float[]{-2590,-1435,-869,-435,694,894,1560,2360}[i-40];
   var rng=new System.Random(WorldKey+i*107);
   roadZ+=rng.Next(-29,29);
   var location=new Vector3(MainX(roadZ)+((i%2==0)?1:-1)*9.25f,0,roadZ);
   location.y=land.SampleHeight(location)+.035f;
   return location;
  }
  if(!west&&i>=28){
   var post=posts[i-28];var seed=new System.Random(i*351+WorldKey);
   var spot=new Vector3(post.x+seed.Next(9,18)*(i%2==0?-1:1),0,post.y-seed.Next(28,32));
   spot.y=land.SampleHeight(spot)+.04f;
   return spot;
  }
  float z=-160+i*(west?8:10);
  var p=new Vector3(MainX(z)+(west?-14.6f:14),0,z);
  p.y=land.SampleHeight(p);return p;
 }
 Material typeInk;
 void WorldText(TextMesh text){
  var r=text.GetComponent<MeshRenderer>();
  if(!typeInk){
   typeInk=new Material(Resources.Load<Shader>("StreetType")){mainTexture=r.sharedMaterial.mainTexture};
   subjectMaterials.Add(typeInk);
  }
  r.sharedMaterial=typeInk;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 }
 void LabelAt(Transform t,string text,Vector3 p,float angle){
  var tag=Group("ID",p,t);tag.localRotation=Quaternion.Euler(0,angle,0);
  tags.Add(tag);
  var label=tag.gameObject.AddComponent<TextMesh>();label.fontSize=60;label.characterSize=.042f;label.anchor=TextAnchor.MiddleCenter;label.text=text;label.color=new(1,.85f,.47f);WorldText(label);
 }
 void Yard(){
  for(int i=0;i<subjects.Length;i++)Pen(i);
  for(int i=0;i<fleet.Length;i++){BuildCar(i);Outfit(fleet[i]);
   if(i>=40){
    var car=fleet[i];float z=car.root.position.z;
    car.heading=Atan2(MainX(z+3)-MainX(z),3)*Rad2Deg+(i%2==0?180:0);
    car.root.rotation=Quaternion.Euler(0,car.heading,0);
   }}
  ResetAt(0);
 }
 void ResetAt(int i){
  if(carried)ReleaseProp(hero.position+hero.forward+Vector3.up,Quaternion.identity,default);
  float z=-163+i*8;
  feet.enabled=false;var p=new Vector3(MainX(z),0,z);p.y=land.SampleHeight(p)+.15f;hero.position=p;feet.enabled=true;
  velocity=default;vy=0;yaw=Atan2(MainX(z+4)-p.x,4)*Rad2Deg;pitch=7;hp=100;
  ResetFeet();
 }
 void YardHud(GUIStyle style){
  int w=Screen.width,h=Screen.height;style.fontSize=Clamp(w/99,11,18);
  GUI.Box(new Rect(10,10,Min(w-172,830),42),"");
  GUI.Label(new Rect(10,10,Min(w-172,830),42),"HP "+CeilToInt(hp)+"    F1  Zombies    F2  Parasites    F3  Bosses    F4  Reset    F5  Props    F6  Feral    M  Atlas",style);
  if(prompt!=""){GUI.Box(new Rect(w*.08f,h-150,w*.84f,61),"");GUI.Label(new Rect(w*.08f,h-150,w*.84f,61),prompt,style);}
 }
}
