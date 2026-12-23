using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Mathf;
public partial class Frontier {
 bool atlas;
 readonly (string name,float x,float z)[] stops={
  ("DRSS   /   RANGE",0,-163),("BAWANA   /   CITY",-735,422),
  ("EAST VILLAGE",895,0),("WEST VILLAGE",-1510,0),("DAIRY",1470,0),
  ("FARMLAND",698,-688),("FOREST RIDGE",0,1460),("DISTRICT HOSPITAL",-785,0),("MUNICIPAL SCHOOL",-685,0)
 };
 Vector3 StopAt(int index){
  if(index>=7&&index<7+posts.Length){var b=posts[index-7];return new Vector3(b.x,0,b.y-32);}
  var s=stops[index>=7?index-posts.Length:index];
  return new Vector3(s.x==0?MainX(s.z):s.x,0,s.z==0?CrossZ(s.x):s.z);
 }
 void Visit(Vector3 p){
  if(ride!=null)return;
  ResetAt(0);
  p.y=land.SampleHeight(p)+.32f;feet.enabled=false;hero.position=p;feet.enabled=true;
  yaw=(Abs(p.x+785)<2||Abs(p.x+685)<2)&&Abs(p.z-CrossZ(p.x))<2?180:-12;pitch=7;Stream(true);Physics.SyncTransforms();
  atlas=false;paused=false;Time.timeScale=1;Lock();
 }
 void DrawAtlas(){
  float w=Screen.width,h=Screen.height;
  var bg=GUI.color;GUI.color=new Color(.054f,.082f,.091f,.94f);
  GUI.DrawTexture(new(0,0,w,h),Texture2D.whiteTexture);
  float span=Min(w*.61f,h*.8f);float left=w*.06f,top=h*.11f;
  Vector2 At(Vector3 p)=>new(left+span*(.5f+p.x/worldSize),top+span*(.5f-p.z/worldSize));
  GUI.color=new(.17f,.245f,.225f);GUI.DrawTexture(new(left,top,span,span),Texture2D.whiteTexture);
  foreach(var p in map){
   if(p.kind==Site.Wreck)continue;
   var point=At(p.p);
   GUI.color=p.kind switch{Site.Block=>new Color(.83f,.65f,.43f),Site.Grove=>new(.246f,.349f,.254f),Site.Crops=>new(.61f,.54f,.31f),_=>new(.68f,.72f,.63f)};
   float size=p.kind==Site.Crops?span*.018f:p.kind==Site.Grove?span*.013f:3;
   GUI.DrawTexture(new(point.x-size/2,point.y-size/2,size,size),Texture2D.whiteTexture);
  }
  GUI.color=new(.9f,.83f,.62f);
  for(int i=-worldSize/2;i<worldSize/2;i+=6){
   var a=At(new(MainX(i),0,i));var b=At(new(i,0,CrossZ(i)));
   GUI.DrawTexture(new(a.x,a.y,2,2),Texture2D.whiteTexture);GUI.DrawTexture(new(b.x,b.y,2,2),Texture2D.whiteTexture);
  }
  GUI.color=bg;
  for(int i=0;i<posts.Length;i++){
   var at=At(StopAt(7+i));
   if(GUI.Button(new Rect(at.x-16,at.y-12,32,24),("B"+(i+1))))Visit(StopAt(7+i));
  }
  var here=At(hero.position);GUI.color=Color.red;GUI.DrawTexture(new(here.x-4,here.y-4,9,9),Texture2D.whiteTexture);
  GUI.color=bg;float x=left+span+22;
  GUI.Label(new(x,top,w-x,34),"NCR    /    DISTRICTS   •   M   CLOSE");
  GUI.Label(new(x,top+span,w-x,30),"B1 - B12    /    DRSS posts");
  for(int i=0;i<stops.Length;i++){
   int stop=i<7?i:i+posts.Length;var q=At(StopAt(stop));
   GUI.Label(new(q.x+4,q.y-10,72,23),(i+1).ToString("00"));
   if(GUI.Button(new(x,top+34+i*(span-36)/stops.Length,w-x-24,(span-36)/stops.Length-4),(i+1).ToString("00")+"     "+stops[i].name))Visit(StopAt(stop));
  }
 }
}
