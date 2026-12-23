using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
public partial class Frontier{
 void Strike(RaycastHit h,int damage){
  Vector3 force=(h.point-chest.position).normalized;
  if(ImpactCar(h,damage))return;
  foreach(var r in people)if(r.root==h.transform&&r.health>0){
   r.health-=damage;r.down=18;
   Burst(h.point,h.normal,0x782121,12,.36f);return;
  }
  foreach(var a in subjects)if(h.transform==a.root&&a.hits>0){
   Wound(a,h,damage,force,-1);
   return;
  }
  if(h.rigidbody&&!h.rigidbody.isKinematic)h.rigidbody.AddForceAtPosition(force*Min(damage*.17f,18),h.point,ForceMode.Impulse);
  Burst(h.point,h.normal,0xc89760,7,.24f);
 }
 void Wound(Subject a,RaycastHit h,int damage,Vector3 force,int region){
   int zone=LocateStrike(a,ref h,damage,force,region);
   a.hits-=zone==1?damage*2:zone>=2?CeilToInt(damage*.28f):damage;
   Burst(h.point,h.normal+Vector3.up*.4f,0x801625,damage>65?28:15,.46f);
   sfx.PlayOneShot(thud,.51f);
   if(a.hits>0){
    Constrain(a,a.root.position+Vector3.ProjectOnPlane(force,Vector3.up)*Clamp(damage*.006f,.05f,.61f));
    a.wait=Max(.2f,a.wait);a.wind=0;
   }
   if(a.hits<=0){
    Collapse(a,h.point,force,damage);
    a.root.gameObject.SetActive(false);a.ring.gameObject.SetActive(false);a.wind=0;a.revive=9;
   }
 }
 // Vertex groups follow the animated skin rather than splitting a corpse at death.
 void EnsureZones(Subject a){
  if(a.zones==null){
   a.zones=new byte[a.original.vertexCount];
   var b=a.original.bounds;
   var rest=a.original.vertices;
   for(int i=0;i<a.original.vertexCount;i++){
    var p=rest[i]-b.center;
    int side=p.x>0?1:0;
    a.zones[i]=(byte)(p.y>b.size.y*.29f?1:p.y<-b.size.y*.22f?4+side:
      Abs(p.x)>b.size.x*.32f?2+side:0);
   }
  }
 }
 int LocateStrike(Subject a,ref RaycastHit h,int power,Vector3 force,int region){
  if(a.motion==null||a.id>=40)return 0;
  var body=a.motion.body;var t=body.transform;
  EnsureZones(a);
  if(region>=0&&(region<2||a.trauma[region]+power<102)){
   if(region>=2)a.trauma[region]+=power;
   return region;
  }
  var pose=new Mesh();body.BakeMesh(pose);
  var vertices=pose.vertices;
  int zone=region;
  if(zone<0){
  Vector3 local=t.InverseTransformPoint(h.point);
  var ray=t.InverseTransformDirection(force);
  float best=float.PositiveInfinity;int index=0;zone=0;
  for(int i=0;i<vertices.Length;i++){
   if((a.lost&(1<<a.zones[i]))!=0)continue;
   var v=vertices[i]-local;
   float along=Max(0,Vector3.Dot(v,ray));
   float d=(v-ray*along).sqrMagnitude+.012f*along*along;
   if(d<best){best=d;zone=a.zones[i];index=i;}
  }
  h.point=t.TransformPoint(vertices[index]);
  }
  if(zone>=2&&slot!=20&&(a.trauma[zone]+=power)>=102){
   if(!a.cut){a.cut=Instantiate(a.original);body.sharedMesh=a.cut;}
   bool used=false;Bounds bounds=new();
   for(int sub=0;sub<pose.subMeshCount;sub++){
    var tris=a.cut.GetTriangles(sub);var keep=new List<int>();var remove=new List<int>();
    for(int i=0;i<tris.Length;i+=3){
     int n=0;for(int j=0;j<3;j++)if(a.zones[tris[i+j]]==zone)n++;
     for(int j=0;j<3;j++){
      int id=tris[i+j];
      if(n<2){keep.Add(id);continue;}
      remove.Add(id);
      if(used)bounds.Encapsulate(vertices[id]);else{used=true;bounds=new Bounds(vertices[id],Vector3.zero);}
     }
    }
    a.cut.SetTriangles(keep,sub,false);pose.SetTriangles(remove,sub,false);
   }
   if(used){
    a.surface=a.cut.triangles;
    a.lost|=1<<zone;
    if(!a.fragments)a.fragments=new GameObject("Detached parts");
    var piece=Group("Limb",t.position,a.fragments.transform);
    piece.rotation=t.rotation;piece.localScale=t.lossyScale;
    piece.gameObject.AddComponent<Remains>().meshes.Add(pose);
    piece.gameObject.AddComponent<MeshFilter>().sharedMesh=pose;
    piece.gameObject.AddComponent<MeshRenderer>().sharedMaterials=body.sharedMaterials;
    Solid(piece,bounds.center,Vector3.Max(Vector3.one*.08f,bounds.size*.8f));
    var rb=piece.gameObject.AddComponent<Rigidbody>();rb.mass=2;
    rb.AddForceAtPosition(force*5+Vector3.up*2,h.point,ForceMode.Impulse);
    Burst(h.point,force,0x781424,21,.53f);return zone;
   }
  }
  Destroy(pose);return zone;
 }
 // Drive one continuous surface with a jointed physics rig.

 void Collapse(Subject a,Vector3 point,Vector3 direction,int power){
  var corpse=a.corpse=new GameObject("Remains | "+a.name);
  var store=corpse.AddComponent<Remains>();
  var parts=new Transform[7];var bodies=new Rigidbody[7];var limits=new Bounds[7];
  var root=a.root;
  bool horizontal=a.id>=40||a.id==4||a.motion==null;
  Bounds ext=new();bool started=false;
  var source=new List<(Mesh mesh,Material[] mats,Vector3[] v)>();
  foreach(var renderer in a.model.GetComponentsInChildren<Renderer>()){
   Mesh mesh;
   if(renderer is SkinnedMeshRenderer skin){mesh=new Mesh();skin.BakeMesh(mesh);store.meshes.Add(mesh);}
   else if(renderer.TryGetComponent<MeshFilter>(out var mf))mesh=mf.sharedMesh;
   else continue;
   var v=mesh.vertices;var matrix=root.worldToLocalMatrix*renderer.localToWorldMatrix;
   for(int j=0;j<v.Length;j++){
    v[j]=matrix.MultiplyPoint3x4(v[j]);
    if(!started){ext=new Bounds(v[j],Vector3.zero);started=true;}else ext.Encapsulate(v[j]);
   }
   source.Add((mesh,renderer.sharedMaterials,v));
  }
  int Region(Vector3 p){
   Vector3 u=ext.size;var d=p-ext.center;
   float y=d.y/u.y,x=d.x/u.x,z=d.z/u.z;
   if(horizontal){
    if(z>.28f&&y>-.13f)return 1;
    if(y<-.09f||Abs(x)>.31f)return (z>0?2:4)+(x>0?1:0);
    return z<-.29f?6:0;
   }
   if(y>.28f&&Abs(x)<.275f)return 1;
   if(y<-.06f)return x<0?4:5;
   if(Abs(x)>.235f||z>.26f)return x<0?2:3;
   return 0;
  }
  for(int k=0;k<7;k++){parts[k]=Group("Segment "+k,root.position,corpse.transform);parts[k].rotation=root.rotation;}
  bool[] used=new bool[7];
  var skins=new List<(Mesh mesh,Material[] mats,BoneWeight[] weights)>();
  foreach(var src in source){
   var weights=new BoneWeight[src.v.Length];
   var valid=new bool[weights.Length];
   foreach(int id in src.mesh.triangles)valid[id]=true;
   for(int id=0;id<weights.Length;id++){
    if(!valid[id]){weights[id]=new BoneWeight{boneIndex0=0,weight0=1};continue;}
    var p=src.v[id];
    int k=Region(p);
    if(a.zones!=null&&src.v.Length==a.zones.Length)k=a.zones[id];
    if(used[k])limits[k].Encapsulate(p);else{limits[k]=new Bounds(p,Vector3.zero);used[k]=true;}
    weights[id]=new BoneWeight{boneIndex0=k,weight0=1};
   }
   var skin=Instantiate(src.mesh);store.meshes.Add(skin);
   skin.vertices=src.v;skin.RecalculateNormals();skin.RecalculateBounds();
   skins.Add((skin,src.mats,weights));
  }
  if(!used[0]){used[0]=true;limits[0]=new Bounds(ext.center,ext.size*.35f);}
  int nearest=0;float min=float.PositiveInfinity;
  var local=root.InverseTransformPoint(point);
  for(int k=0;k<7;k++)if(used[k]){
   var b=limits[k];var t=parts[k];float d=b.SqrDistance(local);
   if(d<min){nearest=k;min=d;}

   t.position=root.TransformPoint(b.center);
   Solid(t,default,Vector3.Max(Vector3.one*.072f,b.size*.65f));
   var rb=bodies[k]=t.gameObject.AddComponent<Rigidbody>();rb.mass=k==0?14:4;
   rb.linearVelocity=direction*2;rb.angularDamping=.7f;
   for(int j=0;j<k;j++)if(bodies[j])Physics.IgnoreCollision(t.GetComponent<Collider>(),parts[j].GetComponent<Collider>());
  }
  for(int k=1;k<7;k++)if(bodies[k]&&bodies[0]){

   var joint=parts[k].gameObject.AddComponent<CharacterJoint>();
   joint.anchor=limits[k].ClosestPoint(limits[0].center)-limits[k].center;
   joint.connectedBody=bodies[0];joint.enableProjection=true;
   joint.swing1Limit=new SoftJointLimit{limit=47};joint.swing2Limit=new SoftJointLimit{limit=28};
  }
  var surface=Group("Continuous skin",root.position,corpse.transform);surface.rotation=root.rotation;
  var binds=new Matrix4x4[7];
  for(int i=0;i<7;i++)binds[i]=parts[i].worldToLocalMatrix*surface.localToWorldMatrix;
  foreach(var skin in skins){
   skin.mesh.bindposes=binds;skin.mesh.boneWeights=skin.weights;
   var sm=Group("Body",default,surface).gameObject.AddComponent<SkinnedMeshRenderer>();
   sm.bones=parts;sm.rootBone=parts[0];sm.sharedMesh=skin.mesh;sm.sharedMaterials=skin.mats;
   sm.updateWhenOffscreen=true;
  }
  if(bodies[nearest])bodies[nearest].AddForceAtPosition((direction+Vector3.up*.3f)*Min(power*.25f,23),point,ForceMode.Impulse);
 }
}
