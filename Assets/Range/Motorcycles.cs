using UnityEngine;
using static UnityEngine.Mathf;
public partial class Frontier{
 void Motorcycle(int n,int style){
  var c=Park(n,new[]{"Scrambler","Interceptor","Trail bike"}[style],.43f,1.24f,1.37f);
  c.bike=true;
  var frame=Group("Frame",default,c.root);var paint=new[]{0x8e472a,0x304664,0xcf9b35}[style];
  float radius=style==2?.401f:.354f;
  void Bar(Transform parent,Vector3 a,Vector3 b,float d,int col){
   Piece(parent,"Tube",(a+b)*.5f,new(d,d,(b-a).magnitude),col).localRotation=Quaternion.LookRotation(b-a);
  }
  for(int i=0;i<2;i++){
   float z=i==0?.815f:-.78f;
   var tyre=c.tyres[i]=Group("Wheel",new(0,radius,z),c.root);
   Vector3 At(int j,float r)=>Quaternion.Euler(j*15,0,0)*Vector3.up*r;
   for(int j=0;j<24;j++){
    var mid=At(j,radius-.065f);
    var tread=Piece(tyre,"Tread",mid,new(i==1?.207f:.152f,.133f,.098f),dark);
    tread.localRotation=Quaternion.Euler(j*15,0,0);
    Bar(tyre,At(j,radius-.138f),At(j+1,radius-.138f),.036f,steel);
    if(j%2==0)Bar(tyre,default,At(j,radius-.14f),.022f,steel);
    if(j<4||j>20)Piece(frame,"Mudguard",tyre.localPosition+At(j,radius+.047f),new(.215f,.042f,.124f),paint).localRotation=tread.localRotation;
   }
   Piece(tyre,"Hub",default,new(.23f,.15f,.151f),steel);Pack(tyre);
   for(int s=-1;s<=1;s+=2){
    var hub=tyre.localPosition+Vector3.right*s*.127f;
    Bar(frame,hub,new(s*.127f,i==0?1.1f:.51f,i==0?.47f:.07f),.067f,steel);
    Bar(frame,new(s*.115f,.45f,.02f),new(s*.115f,.98f,.47f),.065f,dark);
    Bar(frame,new(s*.11f,.52f,.09f),new(s*.11f,.84f,-.6f),.057f,dark);
   }
  }
  Piece(frame,"Twin",new(0,.566f,0),new(.395f,.373f,.461f),steel,9);
  for(int j=0;j<6;j++)Piece(frame,"Fin",new(0,.475f+j*.04f,.09f),new(.419f,.022f,.264f),dark);
  Piece(frame,"Tank",new(0,.87f,.23f),new(.388f,.286f,.511f),paint,-13);
  Piece(frame,"Saddle",new(0,.804f,-.323f),new(.34f,.134f,.71f),dark,6);
  Piece(frame,"Lamp",new(0,1.04f,.59f),new(.19f,.2f,.156f),0xffdc95);
  Piece(frame,"Rear light",new(0,.88f,-.709f),new(.21f,.085f,.078f),0xce352b);
  Piece(frame,"Exhaust",new(.243f,.48f,-.49f),new(.115f,.121f,.76f),steel,14);
  if(style==1)Piece(frame,"Fairing",new(0,1.145f,.509f),new(.44f,.34f,.12f),paint,-26);
  if(style==0)for(int s=-1;s<=1;s+=2)Piece(frame,"Pannier",new(s*.267f,.751f,-.615f),new(.24f,.31f,.427f),0x675640);
  Pack(frame);
  c.wheel=Group("Handlebar",new(0,1.131f,.37f),c.root);
  Bar(c.wheel,Vector3.left*.37f,Vector3.right*.37f,.048f,steel);
  for(int i=0;i<2;i++){
   var h=Mount(c,i==0?"Rider":"Pillion",default,new(0,.95f,-.083f-i*.5f),default);
   h.seat=i;h.fraction=1;h.open=true;c.seats.Add(new(0,.86f+i*.044f,-.083f-i*.452f));
  }
  CullCar(c.root);
 }
}
