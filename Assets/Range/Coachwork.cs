using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
public partial class Frontier{
 readonly List<Transform> tags=new();
 Material glass,brakeLight,tailOff;
 Material Transparent(Color tint){
  var m=new Material(Shader.Find("Universal Render Pipeline/Lit")){color=tint};
  m.SetFloat("_Surface",1);m.SetFloat("_ZWrite",0);m.SetFloat("_SrcBlend",5);m.SetFloat("_DstBlend",10);m.SetFloat("_Cull",0);
  m.SetFloat("_Smoothness",.22f);m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");m.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
  m.SetOverrideTag("RenderType","Transparent");m.renderQueue=3000;m.SetShaderPassEnabled("ShadowCaster",false);subjectMaterials.Add(m);return m;
 }
 void FinishPanel(Car c,Transform t,Mesh mesh,int j,Vector2[] uv){
  if(!glass){glass=new Material(Resources.Load<Shader>("RainGlass"));subjectMaterials.Add(glass);}
  var solid=new List<int>();var panes=new List<int>();
  var v=mesh.vertices;
  for(int i=0;i<uv.Length;i+=3){
   var coord=(uv[i]+uv[i+1]+uv[i+2])/3;
   var center=(v[i]+v[i+1]+v[i+2])/3+t.localPosition;
   bool window=coord.x<.125f&&coord.y<.25f&&center.y>1&&!(j>0&&j<5);
   var list=window?panes:solid;
   list.Add(i);list.Add(i+1);list.Add(i+2);
  }
  var mr=t.gameObject.AddComponent<MeshRenderer>();
  if(panes.Count>0){
   mesh.SetTriangles(solid,0);mesh.RecalculateBounds();
   mr.sharedMaterial=livery;
   // Separate the glazing from painted geometry, so one broken pane leaves the other windows intact.
   var partitions=new List<int>[] {new(),new(),new(),new()};
   for(int i=0;i<panes.Count;i+=3){
    int k=panes[i];var mid=(v[k]+v[k+1]+v[k+2])/3+t.localPosition;
    int side=j>=7?0:mid.z>c.front-.19f?0:mid.z<c.rear-.14f?1:mid.x>0?2:3;
    for(int n=0;n<3;n++)partitions[side].Add(k+n);
   }
   foreach(var group in partitions){
    if(group.Count<3)continue;
    var pane=Group("Glass",default,t);
    var m=new Mesh{vertices=group.ConvertAll(k=>v[k]).ToArray()};
    var ids=new int[group.Count];for(int n=0;n<ids.Length;n++)ids[n]=n;
    m.triangles=ids;m.RecalculateBounds();generated.Add(m);
    pane.gameObject.AddComponent<MeshFilter>().sharedMesh=m;
    var window=pane.gameObject.AddComponent<MeshRenderer>();window.sharedMaterial=glass;
    window.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    Window(c,pane,m.bounds.center,Vector3.Max(m.bounds.size,new(.035f,.035f,.035f)));
   }
  }else mr.sharedMaterial=livery;
  if(j==0)c.shell=t;
  if(j==0||j==5||j==6){
   // Concave parked load surfaces stay outside the dynamic Rigidbody hierarchy.
   var proxy=Group("Parked panel | "+c.name,t.position);proxy.rotation=t.rotation;proxy.gameObject.layer=9;
   var col=proxy.gameObject.AddComponent<MeshCollider>();col.sharedMesh=mesh;
   c.proxies.Add((t,proxy));
  }
 }
 void Outfit(Car c){
  if(!glass){glass=new Material(Resources.Load<Shader>("RainGlass"));subjectMaterials.Add(glass);}
  var t=c.root;float w=c.width,l=c.length;
  c.hull.center=new(0,c.bike?.68f:.48f,0);
  c.hull.size=c.bike?new(.54f,.68f,l*1.68f):new(w*1.92f,.42f,l*1.97f);
  var trim=Group("Interior",default,t);
  if(!c.bike){
   float f=c.front,b=c.rear,h=c.top;
   float dash=c.imported?c.seats[0].y+.29f:1.03f;
   Lining(c,trim);
   void Part(string name,Vector3 p,Vector3 size,int dye,float pitch=0)=>Piece(trim,name,p,size,dye,pitch);
   Part("Carpet",new(0,.623f,(f+b)/2),new(1.91f*w,.055f,f-b),0x282928);
   Part("Dash",new(0,dash,f-.044f),new(w*1.74f,.225f,.244f),0x31343a,-8);
   Part("Console",new(0,.85f,f-.16f),new(.32f,.42f,.22f),dark);
   Part("Radio",new(0,1.05f,f-.182f),new(.25f,.081f,.022f),0x546f72);
   
   Part("Tunnel",new(0,.712f,f-.349f),new(.254f,.158f,.512f),dark);
   for(int j=-2;j<=2;j++)Part("Vent",new(-w*.47f+j*.056f,dash,f-.176f),new(.028f,.081f,.024f),steel);
   for(int j=-1;j<=1;j++)Part("Gauge",new(c.seats[0].x+j*.092f,dash+.085f,f-.184f),new(.07f,.057f,.024f),j==0?0x8bb9aa:0xd5a96e);
   if(c.imported)foreach(var p in c.seats){
    Part("Head restraint",p+new Vector3(0,.704f,-.248f),new(.31f,.215f,.119f),steel);
    Part("Seat insert",p+new Vector3(0,.311f,-.19f),new(.376f,.455f,.054f),0x555149,-8);
   }
   foreach(var d in c.panels){
    if(d.seat<0)continue;
    float s=Sign(d.handle.x),span=Abs(d.pivot.localPosition.z-d.handle.z)*2;
    var center=new Vector3(-s*.075f,.258f,-span*.5f);
    Piece(d.pivot,"Door card",center,new(.067f,.404f,span*.88f),0x343635);
    Piece(d.pivot,"Armrest",center+new Vector3(-s*.052f,.032f,0),new(.113f,.066f,span*.57f),steel);
    Piece(d.pivot,"Door pull",center+new Vector3(-s*.044f,.141f,.098f),new(.041f,.048f,.167f),0x858580);
    Solid(d.pivot,center,new(.127f,.452f,span*.94f));
    if(!c.imported)Pane(c,d.pivot,new(0,(h-.29f)/2,-span*.5f),new(.012f,h-1.065f,span*.98f));
   }
   if(!c.imported&&c.name.IndexOf("Open Scout")<0){
    Pane(c,t,new(0,(h+1.09f)/2,f),new(1.976f*w,h-1.066f,.014f));
    Pane(c,t,new(0,(h+1.09f)/2,b),new(1.976f*w,h-1.066f,.014f));
   }
   Solid(t,new(0,.84f,f),new(1.79f*w,.43f,.21f));
   if(!c.name.StartsWith("Open Scout"))Solid(t,new(0,h-.054f,(f+b)/2),new(1.66f*w,.09f,f-b));
   foreach(var d in c.panels)if(d.seat<0){
    if(c.imported){
     var box=d.pivot.gameObject.AddComponent<BoxCollider>();
     var bounds=d.pivot.GetComponent<MeshFilter>().sharedMesh.bounds;
     box.center=bounds.center;box.size=Vector3.Max(bounds.size,Vector3.one*.055f);
     c.transit.Add(box);box.enabled=false;
    }else foreach(Transform part in d.pivot)if(part.GetComponent<MeshFilter>())part.gameObject.AddComponent<BoxCollider>();
   }
   for(int side=-1;side<=1;side+=2){
    Part("Fog light",new(side*w*.53f,.563f,l+.058f),new(.155f,.067f,.052f),0xdfc999);
    Part("Rubber sill",new(side*w*.925f,.344f,(b+f)/2),new(.135f,.098f,f-b),dark);
    for(int j=0;j<3;j++)Part("Radiator fin",new(side*.184f,.927f,f+(l-f)*.5f+j*.061f),new(.323f,.047f,.025f),0x858681);
   }
   Part("Plate",new(0,.583f,-l-.029f),new(.448f,.126f,.024f),0xbcb89e);
  }
  Pack(trim);
  if(!brakeLight){
   brakeLight=new Material(Shader.Find("Universal Render Pipeline/Lit")){color=new(.84f,.04f,.015f)};
   brakeLight.EnableKeyword("_EMISSION");brakeLight.SetColor("_EmissionColor",new Color(2,.075f,.012f));
   subjectMaterials.Add(brakeLight);
  }
  for(int i=0;i<(c.bike?1:2);i++){
   var lensCover=Piece(t,"Brake lens",new(c.bike?0:(i==0?-1:1)*w*.67f,c.bike?.89f:.81f,c.bike?-.76f:-l-.066f),new(c.bike?.16f:.263f,.081f,.044f),0x721a14);
   c.tailLamps[i]=lensCover.GetComponent<MeshRenderer>();tailOff=c.tailLamps[i].sharedMaterial;
   var spot=Group("Low beam",new(c.bike?0:(i==0?-1:1)*w*.65f,c.bike?1:.87f,c.bike?.69f:l+.11f),t);
   var light=c.beams[i]=spot.gameObject.AddComponent<Light>();
   light.type=LightType.Spot;light.spotAngle=57;light.innerSpotAngle=21;light.range=34;light.intensity=36;light.color=new(1,.88f,.66f);
   spot.localRotation=Quaternion.Euler(7,0,0);light.enabled=false;
  }
  Instruments(c);Mechanisms(c);
  var lod=t.GetComponent<LODGroup>();lod.SetLODs(new[]{new LOD(.025f,t.GetComponentsInChildren<Renderer>())});lod.RecalculateBounds();
  Suspension(c);
 }
 void Pane(Car car,Transform parent,Vector3 center,Vector3 size){
  var pane=Piece(parent,"Laminated glass",center,size,dark).GetComponent<MeshRenderer>();
  Window(car,pane.transform,Vector3.zero,Vector3.one);
  pane.sharedMaterial=glass;pane.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 }
 void LateUpdate(){
  var facing=Quaternion.LookRotation(transform.forward,Vector3.up);
  foreach(var tag in tags)if(tag){
   float d=(tag.position-transform.position).sqrMagnitude;
   bool show=d<2500&&d>3.24f&&ride==null;
   if(tag.gameObject.activeSelf!=show)tag.gameObject.SetActive(show);
   if(show)tag.rotation=facing;
  }
  foreach(var c in fleet)if(c!=null&&c.rb){
   if(c!=ride&&c.rb.isKinematic&&(c.root.position-hero.position).sqrMagnitude>12544&&!c.lamps&&!c.interior&&!c.alarm)continue;
   if(c.rb.isKinematic)foreach(var pair in c.proxies)if(pair.panel&&pair.panel.IsChildOf(c.root)&&(pair.copy.position!=pair.panel.position||pair.copy.rotation!=pair.panel.rotation))pair.copy.SetPositionAndRotation(pair.panel.position,pair.panel.rotation);
   ServiceLights(c);
   bool brake=ride==c&&c.brake;
   if(brake!=c.brakeLit){
    c.brakeLit=brake;
    foreach(var lamp in c.tailLamps)if(lamp)lamp.sharedMaterial=brake?brakeLight:tailOff;
   }
   foreach(var lamp in c.beams)if(lamp)lamp.enabled=Energized(c)&&c.lamps&&Vector3.Distance(transform.position,c.root.position)<70;
  }
 }
}
