using UnityEngine;
using static UnityEngine.Mathf;
public partial class Frontier {
 public int worldSize=6144;
 static readonly Vector2[] posts={
  new(-2310,-1960),new(-1060,-1960),new(1110,-1960),new(2270,-1960),
  new(-2360,-688),new(-870,-688),new(1510,-688),new(2490,-688),
  new(-2430,1130),new(-810,1130),new(928,1130),new(2290,1130)
 };
 static readonly string[] sectors={"Sultanpur","Kanjhawala","Mundka","Najafgarh","Tikri","Nangloi","Wazirpur","Azadpur","Narela","Alipur","Burari","Yamuna"};
 static float BasinHeight(float x,float z){
  float h=Hill(x,z);
  if(z>220&&z<760){
   float distance=Min(Abs(x-895),Min(Abs(x+1510),Abs(x-1470)));
   if(distance<224){
    float blend=1-Rim((distance-179)/45);
    h=Lerp(h,52+.002f*z+2*Sin(z*.003f),blend*(1-Rim((Abs(z-CrossZ(x))-38)/39)));
   }
  }
  if(z>300&&z<370&&Abs(x+735)<355)h=Lerp(h,51,Rim((z-305)/28));
  if(z>1040&&z<1220&&Abs(x)<2600)h=Lerp(h,56+5*Sin(x*.003f),1-Rim((Abs(z-1092)-9)/78));
  for(int j=0;j<posts.Length;j++){
   var site=posts[j];
   float d=Max(Abs(site.x-x),Abs(site.y-z));
   if(d<95)return Lerp(site.y>0?56+5*Sin(site.x*.003f):Hill(site.x,site.y),h,Rim((d-54)/41));
  }
  return h;
 }
 void Basin(){

  worldSize=6144;
  if(!land){Build(_=>{});return;}
  var td=Landscape(worldSize);
  land.transform.position=new(-3072,0,-3072);
  land.heightmapPixelError=8;land.basemapDistance=350;
  land.terrainData=td;land.GetComponent<TerrainCollider>().terrainData=td;
  for(int i=0;i<4;i++){
   var road=GameObject.Find((i<2?"North road":"Farm road")+(i%2==1?" | markings":""));
   if(!road)continue;
   var m=RoadMesh(land,i>=2,i%2==1);generated.Add(m);
   road.GetComponent<MeshFilter>().sharedMesh=m;
   if(i%2==0){
    road.GetComponent<MeshCollider>().sharedMesh=m;
    var mat=road.GetComponent<MeshRenderer>().material;subjectMaterials.Add(mat);
    mat.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");mat.SetFloat("_Smoothness",0);
    mat.color=new(.35f,.37f,.38f);
   }
  }
  Physics.SyncTransforms();
 }

 public float lookSpeed=.11f;
 public Terrain land;
 public Material asphalt;
 public static float MainX(float z)=>145*Sin(z*.0026f)+36*Sin(z*.006f);
 public static float CrossZ(float x)=>425+127*Sin(x*.0023f);
 static float Rim(float v)=>SmoothStep(0,1,Clamp01(v));
 static float Hill(float x,float z){
  float n=PerlinNoise(13+x*.0018f,39+z*.0018f),rough=PerlinNoise(15+x*.009f,71+z*.009f);
  float ridge=Rim((z-740+175*Sin(x*.004f))/940)+.36f*Rim((-x-1170)/800);
  float h=35+38*n+3*rough+ridge*(32+176*n+59*rough);
  h=Lerp(h,51,1-Rim((Max(Abs(x+735)-355,Abs(z-430)-320))/190));
  h=Lerp(h,55,1-Rim((Sqrt((x-895)*(x-895)+(z-535)*(z-535))-170)/173));
  h=Lerp(h,49+.003f*x+.002f*z,.88f*(1-Rim((Max(Abs(x-670)-450,Abs(z+650)-350))/210)));
  float road=Min(Abs(x-MainX(z)),Abs(z-CrossZ(x)));
  return Lerp(52+.002f*z+2*Sin(z*.003f),h,Rim((road-12)/103));
 }
 public static TerrainData Landscape(int size){
  var data=new TerrainData{heightmapResolution=1025,size=new(size,512,size)};
  var heights=new float[1025,1025];
  for(int i=0;i<=1024;i++)for(int j=0;j<=1024;j++)heights[i,j]=BasinHeight((j/1024f-.5f)*size,(i/1024f-.5f)*size)/512;
  data.SetHeights(0,0,heights);data.alphamapResolution=512;
  TerrainLayer Layer(string n,float tile,Color tint)=>new TerrainLayer{name=n+((int)tile).ToString(),diffuseTexture=Resources.Load<Texture2D>(n),tileSize=new(tile,tile),diffuseRemapMax=tint,smoothness=.05f};
  data.terrainLayers=new[]{Layer("aerial_grass_rock",13,new(.8f,.86f,.7f)),Layer("rocky_terrain_02",17,new(.8f,.75f,.67f)),Layer("aerial_grass_rock",8,new(1,.73f,.36f))};
  var splat=new float[512,512,3];
  for(int i=0;i<512;i++)for(int j=0;j<512;j++){
   float x=(j/511f-.5f)*size,z=(i/511f-.5f)*size;
   float stone=Max(Rim((data.GetSteepness(j/511f,i/511f)-12)/23),1-Rim((Min(Abs(x-MainX(z)),Abs(z-CrossZ(x)))-6)/4));
   float field=Rim((x-115)/120)*Rim((-z-180)/180)*Rim((1320-x)/220)*Rim((z+1200)/260)*(.56f+.4f*Sin(Floor(x/85)*7));
   splat[i,j,0]=(1-stone)*(1-field);splat[i,j,1]=stone;splat[i,j,2]=field*(1-stone);
  }
  data.SetAlphamaps(0,0,splat);return data;
 }
 public static Mesh RoadMesh(Terrain terrain,bool cross,bool stripes){
  var v=new System.Collections.Generic.List<Vector3>();var ix=new System.Collections.Generic.List<int>();var uv=new System.Collections.Generic.List<Vector2>();
  int half=(int)terrain.terrainData.size.x/2;
  for(int i=-half;i<half;i+=2){
   if(cross&&Abs(i-MainX(CrossZ(i)))<7&&stripes)continue;
   void Lane(float left,float right){
    int k=v.Count;
    for(int j=0;j<4;j++){
     float along=i+(j/2)*2,side=(j%2==0?left:right);
     var p=cross?new Vector3(along,0,CrossZ(along)-side):new Vector3(MainX(along)+side,0,along);
     p.y=terrain.SampleHeight(p)+(cross?.084f:.05f)+(stripes?.018f:0);
     v.Add(p);uv.Add(new(side*.24f,along*.19f));
    }
    ix.AddRange(new[]{k,k+2,k+1,k+1,k+2,k+3});
   }
   float w=cross?4.4f:6;
   if(!stripes)Lane(-w,w);
   else if(Abs(i-(cross?MainX(CrossZ(i)):CrossZ(MainX(i))))>10){
    Lane(-w+.23f,-w+.33f);Lane(w-.33f,w-.23f);if(i%10==0||i%10==2)Lane(-.068f,.068f);
   }
  }
  var mesh=new Mesh{name=stripes?"Paint":"Asphalt"};mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(ix,0);mesh.RecalculateNormals();return mesh;
 }
 public void Build(System.Action<Object> save){
  var td=Landscape(worldSize);foreach(var l in td.terrainLayers)save(l);save(td);
  land=Terrain.CreateTerrainGameObject(td).GetComponent<Terrain>();land.name="NCR | Editable land";land.transform.position=new(-worldSize/2,0,-worldSize/2);
  var soil=new Material(Shader.Find("Universal Render Pipeline/Terrain/Lit")){name="Soil"};save(soil);land.materialTemplate=soil;
  asphalt=new Material(Shader.Find("Universal Render Pipeline/Lit")){name="Bitumen",mainTexture=Resources.Load<Texture2D>("asphalt_02"),color=new(.43f,.45f,.49f)};
  asphalt.SetFloat("_Smoothness",.17f);save(asphalt);
  var line=new Material(asphalt){name="Worn ochre",mainTexture=null,color=new(.75f,.64f,.42f)};save(line);
  for(int i=0;i<4;i++){
   var r=new GameObject((i<2?"North road":"Farm road")+(i%2==1?" | markings":""));
   var mesh=RoadMesh(land,i>=2,i%2==1);save(mesh);r.AddComponent<MeshFilter>().sharedMesh=mesh;
   r.AddComponent<MeshRenderer>().sharedMaterial=i%2==1?line:asphalt;
   if(i%2==0)r.AddComponent<MeshCollider>().sharedMesh=mesh;
  }
  foreach(var zone in new[]{("City",-735,430),("Village",895,535),("Fields",670,-650),("Forest ridge",180,1450),("Open plain",-770,-680)}){
   var p=new Vector3(zone.Item2,0,zone.Item3);p.y=land.SampleHeight(p);new GameObject(zone.Item1+" | Reserve").transform.position=p;
  }
  transform.position=new(0,land.SampleHeight(Vector3.zero)+3,-4);transform.rotation=Quaternion.Euler(9,18,0);
 }
}


