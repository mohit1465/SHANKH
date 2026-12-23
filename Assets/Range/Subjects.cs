using static UnityEngine.Mathf;
using UnityEngine;
using System.Collections.Generic;
using System.IO;

public partial class Frontier {
 sealed class Hostile{
  public SkinnedMeshRenderer body;public float phase,period;
  public int previous,blend;
  public void Animate(float dt){
   phase+=dt;
   int frames=body.sharedMesh.blendShapeCount+1;
   float x=Repeat(phase/period,1)*frames;int a=(int)x%frames,b=(a+1)%frames;
   if(previous>0)body.SetBlendShapeWeight(previous-1,0);
   if(blend>0)body.SetBlendShapeWeight(blend-1,0);
   float f=x-Floor(x);
   if(a>0)body.SetBlendShapeWeight(a-1,100*(1-f));
   if(b>0)body.SetBlendShapeWeight(b-1,100*f);
   previous=a;blend=b;
  }
 }
 readonly Dictionary<int,Pose[]> carryFrames=new();
 readonly List<Material> subjectMaterials=new();
 readonly Dictionary<int,Transform> archive=new();
 readonly Dictionary<int,float> lengths=new();
 readonly List<Mesh> generated=new();
 Transform Field(int id,Transform parent,Vector3 point,float scale,float yaw=0){
  if(!archive.TryGetValue(id,out var temp)){
   temp=archive[id]=Group("Field "+id,default);temp.gameObject.SetActive(false);
   using var r=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Subjects/"+id).bytes));
   int parts=r.ReadInt32(),frames=r.ReadInt32();lengths[id]=r.ReadSingle();
   Vector3 V()=>new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
   var p=new List<Vector3>();var n=new List<Vector3>();var uv=new List<Vector2>();
   var sets=new Dictionary<int,List<int>>();var mats=new Dictionary<int,Material>();
   for(int j=0;j<parts;j++){
    int k=r.ReadInt32(),texture=r.ReadInt32(),count=r.ReadInt32(),indices=r.ReadInt32();
    var c=V();int offset=p.Count;
    if(!sets.ContainsKey(k)){
     sets[k]=new List<int>();
     var m=mats[k]=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.enableInstancing=true;
     m.name=texture==-2?"Outfit":texture==-3?"Pants":"Base";subjectMaterials.Add(m);
     if(texture>=0)m.mainTexture=Resources.Load<Texture2D>("Subjects/"+id+"_"+texture);
     Color raw=new Color(c.x,c.y,c.z).gamma;
     float chroma=id==9||id==12||id==30||id==39?.28f:id>=112&&id<=124?.19f:.09f;
     m.color=Color.Lerp(raw,new Color(raw.grayscale,raw.grayscale,raw.grayscale),chroma)*new Color(1,.981f,.932f);
     m.SetFloat("_Smoothness",.085f);m.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");m.SetFloat("_Cull",0);
    }
    for(int i=0;i<count;i++){p.Add(V());n.Add(V());uv.Add(new Vector2(r.ReadSingle(),r.ReadSingle()));}
    for(int i=0;i<indices;i++)sets[k].Add(offset+r.ReadInt32());
   }
   Vector3 Proportions(Vector3 pos){
    if(id>=204&&id<=222){
     float cap=SmoothStep(0,1,InverseLerp(1.4f,1.59f,pos.y));
     pos.x*=1-.09f*cap;pos.z*=1-.08f*cap;
     return pos;
    }
    if(id<300)return pos;
    float head=SmoothStep(0,1,InverseLerp(1.31f,1.48f,pos.y));
    pos.x*=1-.31f*head;pos.z*=1-.28f*head;
    pos.y=pos.y*1.08f-Max(0,pos.y-1.32f)*.30f;
    return pos;
   }
   for(int i=0;i<p.Count;i++)p[i]=Proportions(p[i]);
   var mesh=new Mesh{name="Field "+id};generated.Add(mesh);
   mesh.SetVertices(p);mesh.SetNormals(n);mesh.SetUVs(0,uv);
   var body=new List<Material>();mesh.subMeshCount=sets.Count;
   foreach(var pair in sets){
    mesh.SetTriangles(pair.Value,body.Count,false);body.Add(mats[pair.Key]);
   }
   mesh.RecalculateBounds();Renderer renderer;
   if(frames>1){
    var delta=new Vector3[p.Count];var norms=new Vector3[p.Count];
    for(int f=1;f<frames;f++){
     for(int i=0;i<delta.Length;i++){delta[i]=Proportions(V())-p[i];norms[i]=V()-n[i];}
     mesh.AddBlendShapeFrame("Pose"+f,100,delta,norms,null);
    }
    var sk=temp.gameObject.AddComponent<SkinnedMeshRenderer>();sk.sharedMesh=mesh;sk.localBounds=new Bounds(Vector3.up,Vector3.one*4);renderer=sk;
   }else{
    temp.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;renderer=temp.gameObject.AddComponent<MeshRenderer>();
   }
   renderer.sharedMaterials=body.ToArray();
   if(id>=306&&id<=322){
    var sockets=carryFrames[id]=new Pose[frames];
    for(int j=0;j<frames;j++)sockets[j]=new Pose(Proportions(V()),new Quaternion(r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle()));
   }
  }
  var t=Instantiate(temp,parent,false);t.localPosition=point;t.localRotation=Quaternion.Euler(0,yaw,0);t.localScale=Vector3.one*scale;t.gameObject.SetActive(true);return t;
 }
}
