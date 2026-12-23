using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using static UnityEngine.Mathf;
public partial class Frontier{
 class Hinge{
  public bool gone;public float wear,rate;public Transform pivot;public Vector3 handle,angles;public float fraction;public bool open;public string title;public int seat=-1;
 }
 class Car{
  public readonly List<Transform> panes=new();
  public readonly Condition state=new();
  public readonly Transform[] hubs=new Transform[4];
  public readonly float[] load=new float[4],travel=new float[4];
  public float rpm=850,shift,slip,distance,shock,lockAngle,wheelbase,track;
  public int gear=1;
  public Transform tipper,ram,needle;
  public Light dome;
  public Light[] beacons;
  public Renderer[] strobes;
  public TextMesh display;
  public float tilt,nextDial;
  public bool raised,alarm,interior;

  public Rigidbody rb;public WheelCollider[] wheels;public float pedal,turn;public bool brake=true,lamps;
  public Light[] beams=new Light[2];public Renderer[] tailLamps=new Renderer[2];public bool brakeLit;public Transform shell;public float front,rear;public float damageTime;
  public bool imported;
  public List<(Transform panel,Transform copy)> proxies=new();
  public List<BoxCollider> transit=new();
  public bool bike,bus;public string name;public Transform root,wheel;public Transform[] tyres=new Transform[4];
  public List<Hinge> panels=new();public List<Vector3> seats=new();public BoxCollider hull;
  public float length,width,top,speed,roll,heading;
 }
 readonly Car[] fleet=new Car[48];Car ride;int seat,camMode;float enter,orbit,steer;bool leaving;Vector3 threshold;

 readonly int[] coats={0x953e32,0x435762,0xb18341,0x556047,0xb5b09a,0x335752,0x594759,0x887356};
 void BuildCar(int n){
  // Interleave service vehicles, bikes and passenger cars along the road.
  int code=new[]{-1,10,-4,0,-6,8,7,-2,13,-5,3,11,-7,5,14,1,-3,9,4,-8,6,2,-9,12,-10,-11,-12,-13}[n<28?n:(n*11+WorldKey)%28];
  if(code>=0){Imported(n,code);return;}
  if(code>=-3){Motorcycle(n,-code-1);return;}
  bool bus=code==-4||code==-5;
  int type=bus?4:-code-6,edition=code==-5?2:1;
  bool cargo=type==2||type==7,compact=type==0||type==5;
  int rows=bus?(code==-4?7:5):cargo||compact?1:type==4?3:2;
  int tint=bus?(code==-4?0x328575:0xe8b646):coats[(type+edition*3)%8];
  var c=fleet[n]=new Car{bus=bus,name=(bus?(code==-4?"DTC City Bus":"School Bus"):new[]{"Thar Trail","Border 4x4","Farm Pickup","Sand Runner","Rescue Van","Open Scout","Field Command","Hydraulic Tipper"}[type])+" "+(n+1).ToString("00")};
  float w=c.width=bus?1.24f:.909f+.032f*edition+(cargo?.103f:0);
  float l=c.length=bus?rows*.92f/2+.88f:(rows==3?3.14f:compact?2.03f:type==7?3.18f:cargo?2.73f:2.47f)+edition*.044f;
  float roof=c.top=bus?2.73f:1.81f+(cargo||type==4?.25f:type==3?.15f:0)+edition*.025f;
  var t=c.root=Group(c.name,Pad(n,false));t.rotation=Quaternion.Euler(0,-90,0);c.heading=-90;
  var frame=Group("Chassis",default,t);
  void Panel(Transform parent,string name,Vector3 p,Vector3 dim,int color,float angle=0)=>Piece(parent,name,p,dim,color,angle);
  Panel(frame,"Sill",new(0,.425f,0),new(w*2,.34f,2*l),tint);
  Panel(frame,"Floor",new(0,.573f,0),new(w*1.92f,.08f,l*1.92f),dark);
  float front=l-(bus?.97f:1.63f),back=front-(rows-1)*.92f;
  float nose=front+.56f,tail=back-.54f;
  Panel(frame,"Fascia",new(0,.88f,nose-.045f),new(w*1.92f,.31f,.21f),dark);
  if(bus||type!=5)Panel(frame,"Roof",new(0,roof,(nose+tail)*.5f),new(w*1.91f,.105f,nose-tail+.06f),tint);
  Panel(t,"Engine",new(0,.766f,l-.55f),new(1.03f,.29f,.66f),steel);
  for(int j=-3;j<=3;j++)Panel(frame,"Valve",new(j*.118f,.931f,l-.55f),new(.068f,.061f,.48f),dark);
  for(int s=-1;s<=1;s+=2){
   Panel(frame,"Fender",new(s*(w-.086f),.75f,l-.54f),new(.174f,.5f,1.08f),tint);
   Panel(frame,"Rear quarter",new(s*(w-.088f),.762f,(-l+tail)*.5f),new(.18f,.48f,l+tail),tint);
   Panel(frame,"Pillar",new(s*(w-.09f),(roof+1)*.5f,nose+.08f),new(.106f,roof-.92f,.105f),tint,-16);
   Panel(frame,"C pillar",new(s*(w-.092f),(roof+1)*.5f,tail),new(.112f,roof-.9f,.12f),tint,9);
   Panel(frame,"Lamp",new(s*w*.692f,.78f,l),new(.435f,.158f,.066f),0xf7dba1);
   Panel(frame,"Stop lamp",new(s*w*.73f,.772f,-l),new(.32f,.133f,.07f),0xba382b);


   if(type==1||type==4||edition==2)Panel(frame,"Roof rail",new(s*.68f,roof+.082f,(nose+tail)/2),new(.064f,.096f,nose-tail-.15f),steel);
  }
  for(int j=0;j<4;j++)Panel(frame,"Louvre",new(0,.66f+j*.079f,l),new(.844f,.047f,.05f),dark);
  Panel(frame,"Rear valance",new(0,.756f,-l+.04f),new(w*2,.43f,.085f),tint);
  Panel(frame,"Tailgate lining",new(0,.832f,tail),new(w*1.89f,.46f,.1f),dark);
  if(bus){
   tint=code==-4?0x328575:0xe8b646;
   for(int side=-1;side<=1;side+=2){
    Panel(frame,"Route stripe",new(side*w,roof-.18f,0),new(.09f,.32f,2*l),tint);
    Panel(frame,"End cap",new(0,roof-.17f,side*(l-.06f)),new(2*w,.34f,.12f),dark);
    for(int row=0;row<rows;row++){
     float z=front-row*.92f;
     Panel(frame,"Window riser",new(side*w,1.78f,z+.46f),new(.06f,1.51f,.07f),tint);
     Panel(frame,"Grab rail",new(side*.3f,2.22f,z),new(.043f,.72f,.043f),0xd29e38);
    }
   }
   LabelAt(t,code==-4?"  817   BAWANA  ":" SCHOOL ",new(0,roof-.17f,l+.025f),180);
   Panel(frame,"Vent",new(0,roof+.11f,0),new(1.65f,.22f,2.2f),steel);
  }else if(type==2){
   for(int side=-1;side<=1;side+=2)for(int j=0;j<3;j++)Panel(frame,"Load slat",new(side*(w-.08f),1.09f+j*.157f,(tail-l)/2),new(.089f,.109f,l+tail),0x98562e);
  }else if(type==0||type==1||type==6){
   for(int j=-3;j<=3;j++)Panel(frame,"Grille",new(j*.131f,.802f,l+.048f),new(.067f,.35f,.056f),dark);
   for(int side=-1;side<=1;side+=2){
    Panel(frame,"Side step",new(side*w,.371f,0),new(.295f,.131f,1.98f),steel);
    Panel(frame,"Guard",new(side*.61f,.73f,l+.14f),new(.077f,.64f,.073f),dark);
   }
   Panel(frame,"Bull bar",new(0,.959f,l+.152f),new(1.62f,.088f,.08f),steel);
  }
  if(!bus&&(type==4||type==6))Panel(frame,"Beacon",new(0,roof+.127f,front),new(.94f,.14f,.24f),type==4?0xc04635:0x3b7999);
  if(type==7)for(int j=0;j<4;j++)Panel(frame,"Load bar",new(0,1.08f+j*.157f,tail),new(1.76f,.073f,.078f),steel);
  Hinge Joint(string name,Vector3 p,Vector3 handle,Vector3 angle){
   var h=new Hinge{title=name,pivot=Group(name,p,t),handle=handle,angles=angle};c.panels.Add(h);return h;
  }
  for(int j=0;j<rows;j++)for(int s=1;s>=-1;s-=2){
   float z=front-j*.92f,x=s*w*.49f;
   bool entrance=!bus||j==0||s==-1&&j==rows-1;
   var door=Joint(entrance?"Door":"Window",new(s*w,.61f,z+.457f),new(s*w,1,z),entrance?new(0,-s*69,0):default);
   door.seat=c.seats.Count;c.seats.Add(new(x,.738f,z));
   Panel(door.pivot,"Outer skin",new(0,.211f,-.455f),new(.096f,.455f,.898f),tint);
   if(entrance)Panel(door.pivot,"Latch",new(s*.065f,.306f,-.716f),new(.048f,.058f,.201f),dark);
   Panel(door.pivot,"Frame",new(0,(roof-.82f)/2,-.864f),new(.056f,roof-.99f,.069f),dark);
   Panel(door.pivot,"Header",new(0,roof-.69f,-.449f),new(.072f,.068f,.897f),tint);
   if(bus){
    Panel(door.pivot,"Waist rail",new(0,.631f,-.455f),new(.095f,.378f,.905f),tint);
    Panel(door.pivot,"Belt",new(s*.052f,.596f,-.455f),new(.023f,.091f,.905f),0xe9e3cf);
   }
   Panel(frame,"Cushion",new(x,.684f,z),new(.596f,.137f,.571f),steel);
   Panel(frame,"Backrest",new(x,1.068f,z-.265f),new(.558f,.754f,.14f),dark,-9);
   Panel(frame,"Headrest",new(x,1.503f,z-.319f),new(.322f,.238f,.152f),steel);
  }
  var hood=Joint("Bonnet",new(0,1.027f,nose),new(0,.94f,l),new(-65,0,0));
  Panel(hood.pivot,"Bonnet",new(0,0,(l-nose)/2),new(w*1.82f,.083f,l-nose),tint);
  if(type==0||type==3)Panel(hood.pivot,"Scoop",new(0,.071f,.56f),new(.61f,.105f,.42f),dark);
  if(type==7){
   Tipper(c,tail);
  }else if(type==2){
   var gate=Joint("Tailgate",new(0,.91f,-l),new(0,1,-l),new(-90,0,0));
   Panel(gate.pivot,"Drop side",new(0,.261f,0),new(1.84f*w,.528f,.09f),tint);
   Panel(gate.pivot,"Latch",new(0,.37f,-.061f),new(.36f,.068f,.04f),dark);
  }else{
  var boot=Joint("Boot",new(0,1,tail),new(0,.95f,-l),new(69,0,0));
  Panel(boot.pivot,"Lid",new(0,0,-(l+tail)/2),new(1.83f*w,.092f,l+tail),tint);
  }
  c.wheel=Group("Steering",new(w*.49f,1.174f,front+.376f),t);
  for(int j=0;j<12;j++){float a=j*30;var part=Piece(c.wheel,"Rim",Quaternion.Euler(0,0,a)*Vector3.up*.18f,new(.109f,.033f,.035f),dark);part.localRotation=Quaternion.Euler(0,0,a);}
  Pack(c.wheel);Pack(frame);
  for(int j=0;j<4;j++){
   var wheel=c.tyres[j]=Group("Tyre",new(j%2==0?w:-w,.383f,(j<2?1:-1)*(l-.632f)),t);
   var hub=Group("Alloy",default,wheel);
   float outside=j%2==0?1:-1;
   for(int k=0;k<6;k++){
    float angle=k*60*Deg2Rad;
    Piece(hub,"Spoke",new(outside*.146f,.135f*Cos(angle),.135f*Sin(angle)),new(.029f,.146f,.048f),0x8b918e,k*60);
    Piece(hub,"Lug",new(outside*.166f,.066f*Cos(angle),.066f*Sin(angle)),new(.022f,.028f,.027f),dark);
   }
   Piece(hub,"Valve",new(outside*.161f,.215f,0),new(.045f,.034f,.022f),dark);
   Pack(hub);
   for(int k=0;k<2;k++){
    var rim=GameObject.CreatePrimitive(PrimitiveType.Cylinder);Destroy(rim.GetComponent<Collider>());rim.GetComponent<Collider>().enabled=false;rim.transform.SetParent(wheel,false);
    rim.transform.localRotation=Quaternion.Euler(0,0,90);rim.transform.localScale=k==0?new(.77f,.139f,.77f):new(.455f,.144f,.455f);
    rim.GetComponent<Renderer>().sharedMaterial=paints[k==0?dark:steel];
   }
  }
  c.hull=t.gameObject.AddComponent<BoxCollider>();c.hull.center=new(0,roof*.5f,0);c.hull.size=new(w*2,roof,l*2);
  LabelAt(t,c.name,new(0,roof+.51f,0),180);
  c.front=nose;c.rear=tail;CullCar(t);
 }
}
