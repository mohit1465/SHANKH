using UnityEngine;
using System.IO;
using static UnityEngine.Mathf;
public partial class Frontier{
 readonly string[] coachwork="sedan sedan-sports hatchback-sports suv suv-luxury taxi police van truck truck-flat ambulance delivery delivery-flat firetruck garbage-truck".Split(' ');
 Material livery;
 Car Park(int n,string title,float w,float l,float roof){
  var c=fleet[n]=new Car{name=title+" "+(n+1).ToString("00"),width=w,length=l,top=roof,heading=-90};
  c.root=Group(c.name,Pad(n,false));c.root.rotation=Quaternion.Euler(0,-90,0);
  c.hull=c.root.gameObject.AddComponent<BoxCollider>();c.hull.center=Vector3.up*roof*.5f;c.hull.size=new(w*2,roof,l*2);
  LabelAt(c.root,c.name,new(0,roof+.47f,0),180);
  return c;
 }
 Hinge Mount(Car c,string title,Vector3 point,Vector3 handle,Vector3 turn){
  var h=new Hinge{title=title,handle=handle,angles=turn,pivot=Group(title,point,c.root)};
  c.panels.Add(h);return h;
 }
 void Steering(Car c){
  c.wheel=Group("Steering",c.seats[0]+new Vector3(0,.41f,.379f),c.root);
  for(int j=0;j<12;j++){
   var rot=Quaternion.Euler(0,0,j*30);
   Piece(c.wheel,"Rim",rot*Vector3.up*.18f,new(.104f,.028f,.033f),dark).localRotation=rot;
  }
  Piece(c.wheel,"Spoke",default,new(.35f,.05f,.034f),steel);Pack(c.wheel);
 }
 void Imported(int n,int id){
  using var r=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Fleet/"+coachwork[id]).bytes));
  float front=r.ReadSingle(),step=r.ReadSingle(),l=r.ReadSingle(),w=r.ReadSingle(),roof=r.ReadSingle();
  int rows=r.ReadInt32();
  var c=Park(n,coachwork[id].Replace('-',' ').ToUpperInvariant(),w,l,roof);
  c.imported=true;c.front=front;c.rear=front-rows*step;
  var t=c.root;var cabin=Group("Cabin",default,t);
  for(int j=0;j<rows;j++)for(int side=1;side>=-1;side-=2){
   float z=front-step*(j+.5f);
   var h=Mount(c,"Door",new(side*w,.65f,z+step*.5f),new(side*w,1,z),new(0,-side*68,0));
   h.seat=c.seats.Count;
   var p=new Vector3(side*w*.46f,id==13?1.14f:id==1?.578f:id==2?.557f:id==9?.885f:Min(roof-.968f,.769f),z);
   c.seats.Add(p);
   Piece(cabin,"Seat",p-Vector3.up*.056f,new(.55f,.125f,.5f),steel);
   Piece(cabin,"Back",p+new Vector3(0,.284f,-.248f),new(.54f,.65f,.109f),dark,-8);
  }
  var hood=Mount(c,"Bonnet",new(0,1,front),new(0,1,l),new(-62,0,0));
  bool hatch=id==10||id==11||id==14||id==7||id==3||id==4||id==2;
  bool drop=id==8||id==9||id==12;
  hatch|=id==13;
  float back=front-rows*step;
  var boot=Mount(c,drop?"Tailgate":hatch?"Hatch":"Boot",new(0,hatch?roof:1,hatch?-l:back),new(0,1,-l),new(hatch?85:66,0,0));
  Piece(t,"Power unit",new(0,.8f,(front+l)*.5f),new(w*.87f,.28f,(l-front)*.66f),steel);
  Pack(cabin);Steering(c);
  if(!livery){
   livery=new Material(Shader.Find("Universal Render Pipeline/Lit")){mainTexture=Resources.Load<Texture2D>("Fleet/Livery"),enableInstancing=true};
   livery.SetFloat("_Cull",0);livery.SetFloat("_Smoothness",.09f);livery.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");livery.color=new(.83f,.84f,.8f);
   subjectMaterials.Add(livery);
  }
  for(int j=0;j<7+rows*2;j++){
   int count=r.ReadInt32();if(count==0)continue;
   var v=new Vector3[count];var uv=new Vector2[count];int[] tri=new int[count];
   for(int k=0;k<count;k++){v[k]=new(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());uv[k]=new(r.ReadSingle(),r.ReadSingle());tri[k]=k;}
   Transform part;
   if(j==0)part=Group("Coachwork",default,t);
   else if(j<=4){
    Bounds bounds=new(v[0],Vector3.zero);foreach(var pt in v)bounds.Encapsulate(pt);
    part=c.tyres[j-1]=Group("Wheel",bounds.center,t);
   }else part=j==5?hood.pivot:j==6?boot.pivot:c.panels[j-7].pivot;
   if(j==5){
    float near=float.PositiveInfinity;
    foreach(var pt in v)near=Min(near,pt.z);
    float y=0;
    foreach(var pt in v)if(pt.z<near+.06f)y=Max(y,pt.y);
    part.localPosition=new Vector3(0,y,near);
   }
   if(j==6){
    var b=new Bounds(v[0],Vector3.zero);foreach(var vertex in v)b.Encapsulate(vertex);
    part.localPosition=new(0,drop?b.min.y:b.max.y,drop?b.min.z:b.max.z);
    boot.angles=new Vector3(drop?-93:hatch?78:58,0,0);
    boot.handle=new(0,Clamp(b.center.y,.78f,1.32f),b.min.z);
   }
   if(j>=7){
    var d=c.panels[j-7];
    float s=Sign(d.handle.x);
    part.localPosition=new(s*w*.94f,.65f,d.handle.z+.49f*step);
   }
   for(int k=0;k<count;k++)v[k]-=part.localPosition;
   var m=new Mesh{name=c.name+part.name,vertices=v,uv=uv,triangles=tri};m.RecalculateNormals();generated.Add(m);
   part.gameObject.AddComponent<MeshFilter>().sharedMesh=m;FinishPanel(c,part,m,j,uv);
  }
  CullCar(t);
 }
 void CullCar(Transform t){
  var lod=t.gameObject.AddComponent<LODGroup>();lod.SetLODs(new[]{new LOD(.026f,t.GetComponentsInChildren<Renderer>())});lod.RecalculateBounds();
 }
}
