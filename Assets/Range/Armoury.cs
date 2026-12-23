using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
public partial class Frontier{
 enum Feed{Pistol,Box,Drum,Tube,Top,Cell}
 struct Gun{
  public string title;public int capacity,tone;public float length,interval,cycle,zoom,roll;public Feed feed;
  public Gun(string name,int n,float l,float rate,float reload,float fov,float angle,Feed type,int color){
   title=name;capacity=n;length=l;interval=rate;cycle=reload;zoom=fov;roll=angle;feed=type;tone=color;
  }
 }
 readonly Gun[] spec={
  new("Patrol",30,.56f,.105f,1.74f,43,31,Feed.Box,0x526351),
  new("Kestrel",15,.23f,.18f,1.23f,49,-28,Feed.Pistol,0x48525a),
  new("Breach",6,.65f,.77f,.64f,50,54,Feed.Tube,0x975537),
  new("Swift",25,.34f,.069f,1.36f,48,-36,Feed.Box,0x526675),
  new("Ridge",8,.79f,.86f,2.27f,21,19,Feed.Box,0x957250),
  new("Monsoon",48,.63f,.115f,2.78f,44,-48,Feed.Drum,0x736d49),
  new("Darter",32,.43f,.085f,1.82f,41,57,Feed.Top,0x3f5855),
  new("Marshal",9,.301f,.31f,1.58f,44,-17,Feed.Pistol,0x936541),
  new("Rescue",4,.455f,.53f,.51f,52,68,Feed.Tube,0x955037),
  new("Relay",18,.515f,.195f,2.02f,36,-55,Feed.Cell,0x51676a),
  new("Vigil",20,.705f,.28f,2.08f,29,41,Feed.Box,0x777d58),
  new("Bison",36,.39f,.093f,2.14f,46,-61,Feed.Drum,0x594d48),
  new("Ranger",5,.86f,.99f,2.32f,18,34,Feed.Box,0x724730),
  new("Viper",24,.365f,.079f,1.49f,49,-39,Feed.Cell,0x2b4149),
  new("Bulwark",64,.72f,.116f,3.15f,41,52,Feed.Drum,0x475539),
  new("Falcon",12,.293f,.213f,1.54f,47,-33,Feed.Pistol,0x465059),
  new("Hatchet",0,0,.73f,0,61,0,Feed.Box,0x664631),
  new("Crowbar",0,0,.61f,0,61,0,Feed.Box,0x923724),
  new("Machete",0,0,.48f,0,61,0,Feed.Box,steel),
  new("Hammer",0,0,.88f,0,61,0,Feed.Box,steel),
  new("Bare hands",0,0,.36f,0,62,0,Feed.Box,0)};
 int slot;int[] rounds;bool loading;float progress;
 Transform gun,insert,slide,left,right;Light pulse;LineRenderer trail;
 readonly System.Collections.Generic.Dictionary<int,Material> paints=new();
 Mesh bevel;
 Transform Piece(Transform parent,string title,Vector3 pos,Vector3 size,int dye,float angle=0){
  if(!bevel){
   var v=new System.Collections.Generic.List<Vector3>();
   Vector3 P(int i,float z)=>new(Sign(Cos((i+.5f)*PI/4))*Min(.5f,Abs(Cos((i+.5f)*PI/4))*.82f),Sign(Sin((i+.5f)*PI/4))*Min(.5f,Abs(Sin((i+.5f)*PI/4))*.82f),z);
   for(int i=0;i<8;i++){
    var a=P(i,-.5f);var b=P(i+1,-.5f);var c=P(i,.5f);var d=P(i+1,.5f);
    v.AddRange(new[]{a,b,c,c,b,d,Vector3.forward*.5f,c,d,Vector3.back*.5f,b,a});
   }
   int[] ix=new int[v.Count];for(int i=0;i<ix.Length;i++)ix[i]=i;
   bevel=new Mesh{name="Chamfer",vertices=v.ToArray(),triangles=ix};bevel.RecalculateNormals();
  }
  if(!paints.TryGetValue(dye,out var mat)){
   mat=paints[dye]=new Material(Shader.Find("Universal Render Pipeline/Lit")){color=new Color32((byte)(dye>>16),(byte)(dye>>8),(byte)dye,255),enableInstancing=true};mat.SetFloat("_Smoothness",.115f);mat.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
  }
  var t=new GameObject(title).transform;t.SetParent(parent,false);t.localPosition=pos;t.localScale=size;t.localRotation=Quaternion.Euler(angle,0,0);
  t.gameObject.AddComponent<MeshFilter>().sharedMesh=bevel;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=mat;return t;
 }
 const int dark=0x232931,steel=0x485058;
 void Equip(){
  rounds=new int[spec.Length];for(int i=0;i<rounds.Length;i++)rounds[i]=spec[i].capacity;
  pulse=new GameObject("Flash").AddComponent<Light>();pulse.color=new(1,.64f,.22f);pulse.range=3;pulse.intensity=5;pulse.enabled=false;
  trail=new GameObject("Tracer").AddComponent<LineRenderer>();trail.positionCount=2;trail.widthMultiplier=.009f;trail.sharedMaterial=new Material(Shader.Find("Universal Render Pipeline/Unlit")){color=new(1,.76f,.32f)};trail.enabled=false;
  left=Sleeve(-1);right=Sleeve(1);SelectGun(0);
 }
 Vector3 Socket(Gun g)=>g.feed switch{Feed.Pistol=>new(0,-.067f,0),Feed.Top=>new(0,.133f,.102f),Feed.Tube=>new(0,.038f,.107f),Feed.Cell=>new(-.062f,.064f,.11f),_=>new(0,-.029f,.106f)};
 void SelectGun(int i){
  if(shadowGun){shadowGun.gameObject.SetActive(false);Destroy(shadowGun.gameObject);shadowGun=null;}
  if(gun){gun.gameObject.SetActive(false);Destroy(gun.gameObject);}
  prevRelease=kick=0;impulse=recoil=default;
  swing=0;flash=0;trail.enabled=pulse.enabled=false;slot=i;loading=false;progress=0;delay=.16f;
  var g=spec[i];gun=new GameObject(g.title).transform;float l=g.length;
  if(i>=16){BuildTool(i);return;}
  bool pistol=g.feed==Feed.Pistol;
  Piece(gun,"Grip",new(0,-.015f,0),new(.055f,.162f,.079f),g.tone,-12);
  Piece(gun,"Receiver",new(0,.072f,pistol?.062f:.021f),new(.076f,.081f,pistol?.246f:.316f),dark);
  slide=Piece(gun,"Bolt",new(0,.103f,.045f),new(.079f,.046f,pistol?.21f:.28f),steel);
  Piece(gun,"Barrel",new(0,.083f,l/2),new(.036f,.036f,l),dark);
  Piece(gun,"Crown",new(0,.083f,l-.024f),new(.048f,.048f,.051f),steel);
  Piece(gun,"Bore",new(0,.083f,l+.002f),new(.024f,.024f,.004f),0x101316);
  if(!pistol){
   Piece(gun,"Stock",new(0,.06f,-.157f),new(.065f,.084f,.162f),g.tone,-6);
   Piece(gun,"Pad",new(0,.042f,-.233f),new(.079f,.146f,.041f),dark);
   float end=l*.76f;
   Piece(gun,"Fore-end",new(0,.066f,(end+.141f)/2),new(.074f,.072f,end-.141f),g.tone);
   for(int j=0;j<5;j++)Piece(gun,"Rib",new(0,.064f,Lerp(.152f,end-.012f,j/4f)),new(.079f,.078f,.009f),dark);
   if(g.feed==Feed.Tube)Piece(gun,"Tube",new(0,.036f,l*.53f),new(.038f,.038f,l*.79f),steel);
  }
  FitMods(g);
  if(g.zoom<35&&optics[i]==0){
   Piece(gun,"Mount",new(0,.134f,0),new(.04f,.064f,.13f),dark);
   Piece(gun,"Sight",new(0,.179f,0),new(.073f,.073f,.275f),steel);
   Piece(gun,"Glass",new(0,.179f,-.139f),new(.053f,.053f,.006f),0x243f42);
  }else Piece(gun,"Front post",new(0,.113f,l-.064f),new(.013f,.066f,.019f),steel);
  if(i==12){
   Piece(gun,"Bolt handle",new(.063f,.098f,-.053f),new(.095f,.035f,.04f),steel);
   Piece(gun,"Brake",new(0,.082f,l-.052f),new(.082f,.069f,.089f),dark);
  }
  if(i==13||i==15)Piece(gun,"Can",new(0,.083f,l-.058f),new(.06f,.06f,.125f),steel);
  if(i==14)for(int side=-1;side<=1;side+=2)Piece(gun,"Folded stand",new(side*.055f,.021f,.391f),new(.026f,.026f,.321f),steel);
  insert=new GameObject("Feed").transform;insert.SetParent(gun,false);
  Vector3 size=g.feed switch{Feed.Pistol=>new(.039f,.116f,.055f),Feed.Drum=>new(.162f,.161f,.096f),Feed.Top=>new(.063f,.049f,.227f),Feed.Tube=>new(.028f,.028f,.068f),Feed.Cell=>new(.054f,.068f,.114f),_=>new(.048f,.17f,.075f)};
  Piece(insert,"Carrier",default,size,g.feed==Feed.Tube?0xb04124:steel);
  Piece(insert,"Band",new(0,0,-size.z*.41f),new(size.x*1.06f,size.y*1.03f,.011f),g.feed==Feed.Tube?0xc99943:g.tone);
 }
}

