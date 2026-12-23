using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
public partial class Frontier {
 // All coordinates supplied to a batch are local to its lot.
 sealed class Lot {
  public Transform root;
  public System.Random random;
  readonly List<Vector3> points=new(),collision=new();
  readonly List<int> faces=new(),solid=new(),far=new();
  readonly bool facade;
  readonly List<Color32> colors=new();
  public Lot(Transform root,int seed){this.root=root;facade=root.name.StartsWith("Block ")||root.name.StartsWith("Hamlet ");random=new System.Random(seed);}
  public float R(float a,float b)=>Lerp(a,b,(float)random.NextDouble());
  public int Pick(params int[] set)=>set[random.Next(set.Length)];
  public float Ground(Terrain land,float x,float z)=>land.SampleHeight(root.TransformPoint(new(x,0,z)))-root.position.y;
  static Color32 Dye(int color){
   Color c=new Color32((byte)(color>>16),(byte)(color>>8),(byte)color,255);
   return c.linear;
  }
  public void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int dye,bool hard=false){
   void Quad(List<Vector3> v,List<int> f){
    int i=v.Count;v.Add(a);v.Add(b);v.Add(c);v.Add(d);
    f.Add(i);f.Add(i+1);f.Add(i+2);
    if(c!=d){f.Add(i);f.Add(i+2);f.Add(i+3);}
   }
   if(facade&&(hard||(a-b).sqrMagnitude*(c-b).sqrMagnitude>.32f)){
    int k=points.Count;
    far.Add(k);far.Add(k+1);far.Add(k+2);
    if(c!=d){far.Add(k);far.Add(k+2);far.Add(k+3);}
   }
   Quad(points,faces);var tint=Dye(dye);if(dye==0x4a4c4c)tint.a=0;for(int i=0;i<4;i++)colors.Add(tint);
   if(hard)Quad(collision,solid);
  }
  public void Box(Vector3 p,Vector3 size,int dye,bool hard=false,float roll=0,float pitch=0,float yaw=0){
   var q=Quaternion.Euler(pitch,yaw,roll);
   var r=q*Vector3.right*size.x*.5f;var u=q*Vector3.up*size.y*.5f;var f=q*Vector3.forward*size.z*.5f;
   void Side(Vector3 n,Vector3 x,Vector3 y)=>Face(p+n-x-y,p+n+x-y,p+n+x+y,p+n-x+y,dye,hard);
   Side(f,r,u);Side(-f,-r,u);Side(r,-f,u);Side(-r,f,u);Side(u,r,-f);Side(-u,r,f);
  }
  public void Pole(Vector3 a,Vector3 b,float baseRadius,float endRadius,int dye,int count=6,bool hard=false){
   var q=Quaternion.FromToRotation(Vector3.up,(b-a).normalized);
   Vector3 Axis(int i)=>q*new Vector3(Cos(i*2*PI/count),0,Sin(i*2*PI/count));
   var x=Axis(0);
   for(int i=1;i<=count;i++){
    var y=Axis(i);
    Face(a+baseRadius*x,b+endRadius*x,b+endRadius*y,a+baseRadius*y,dye,hard);
    if(endRadius>0)Face(b,b+y*endRadius,b+x*endRadius,b+x*endRadius,dye,hard);
    x=y;
   }
  }
  public void Rock(Vector3 p,Vector3 size,int dye,bool hard=false){
   Vector3 top=p+Vector3.Scale(size,new(R(-.25f,.25f),1,R(-.28f,.28f))),bottom=p-Vector3.up*size.y;
   float phase=R(0,6);
   Vector3 Ring(int i)=>p+Vector3.Scale(size,new(Cos(phase+i*PI/3)*R(.73f,1.12f),R(-.22f,.34f),Sin(phase+i*PI/3)*R(.79f,1)));
   var first=Ring(0);var a=first;
   for(int i=1;i<=6;i++){
    var b=i==6?first:Ring(i);
    Face(top,b,a,a,dye,hard);Face(bottom,a,b,b,dye,hard);a=b;
   }
  }
  public void Finish(Material mat){
   Mesh Build(List<Vector3> v,List<int> ix){
    var m=new Mesh{name=root.name};
    if(v.Count>65534)m.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
    m.SetVertices(v);m.SetTriangles(ix,0);return m;
   }
   var owner=root.gameObject.AddComponent<Remains>();
   if(points.Count>0){
    var m=Build(points,faces);m.SetColors(colors);m.RecalculateNormals();m.UploadMeshData(true);owner.meshes.Add(m);
    root.gameObject.AddComponent<MeshFilter>().sharedMesh=m;
    var near=root.gameObject.AddComponent<MeshRenderer>();near.sharedMaterial=mat;
    if(facade&&far.Count>0){
     var child=new GameObject("Street silhouette");child.transform.SetParent(root,false);
     var low=Build(points,far);low.SetColors(colors);low.RecalculateNormals();low.UploadMeshData(true);owner.meshes.Add(low);
     child.AddComponent<MeshFilter>().sharedMesh=low;
     var distant=child.AddComponent<MeshRenderer>();distant.sharedMaterial=mat;
     distant.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
     var lod=root.gameObject.AddComponent<LODGroup>();
     lod.SetLODs(new[]{new LOD(.14f,new Renderer[]{near}),new LOD(.015f,new Renderer[]{distant})});lod.RecalculateBounds();
    }
   }
   if(collision.Count>0){
    var m=Build(collision,solid);owner.meshes.Add(m);root.gameObject.AddComponent<MeshCollider>().sharedMesh=m;
   }
  }
 }
}
