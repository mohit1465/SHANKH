using UnityEngine;
using static UnityEngine.Mathf;
public partial class Frontier{
 void Frontage(Lot b,int type,float y,int trim){
  void Block(float x,float h,float z,float w,float a,float d,int c)=>b.Box(new(x,h,z),new(w,a,d),c);
  const int pale=0xd6cbb2;
  // Separate profiles for public services, workshops and shops.
  switch(type){
   case 0:case 6:
    for(int i=-1;i<=1;i+=2){
     Block(i*4.2f,y+1,-4.7f,1.82f,2,.65f,pale);
     Block(i*4.2f,y+1,-5.04f,1.34f,.38f,.06f,0xa13229);
     Block(i*4.2f,y+1,-5.045f,.38f,1.34f,.06f,0xa13229);
    }
    if(type==6){Block(0,2.57f,-6.65f,11,.2f,3.1f,0x488477);
     foreach(int i in new[]{-1,1})b.Pole(new(i*5,-1,-8),new(i*5,2.6f,-8),.16f,.16f,iron,8,true);}
    break;
   case 7:case 10:case 17:
    for(int i=-2;i<=2;i++)if(i!=0)b.Box(new(2.57f*i,y/2,-5.45f),new(.38f,y,.43f),pale,true);
    Block(0,y+.54f,-4.33f,4,1.12f,2,trim);
    b.Pole(new(0,y+.57f,-5.32f),new(0,y+.57f,-5.46f),.47f,.47f,pale,12);
    Block(0,y+.72f,-5.47f,.046f,.32f,.02f,iron);Block(.12f,y+.57f,-5.47f,.28f,.048f,.023f,iron);
    if(type==17)for(int i=-3;i<=3;i++)Block(i*.28f+3.2f,1.7f,-5.25f,.043f,1.5f,.05f,iron);
    if(type==7)b.Pole(new(3,y,-3),new(3,y+4,-3),.05f,.04f,iron);
    if(type==7)Block(3.85f,y+3.4f,-3,1.72f,1,.06f,0xb56635);
    if(type==10)Block(-4,1,-5.66f,.72f,2,.81f,0xb24231);
    break;
   case 8:case 9:case 15:case 16:case 19:
    for(int i=0;i<4;i++){
     b.Box(new(0,y+.46f,-4+i*2.54f),new(11.6f,.19f,2.74f),iron,false,0,-19);
     Block(0,y+.43f,-2.78f+i*2.54f,11.4f,.9f,.11f,trim);
    }
    for(int i=0;i<(type==16?3:type==9?2:1);i++){
     float x=4.33f-i*2.58f,r=type==16?1.24f:type==9?1:.64f,h=type==8?8:type==15?3:4;
     b.Pole(new(x,y,3),new(x,y+h,3),r,r*.81f,cement,10);
     for(int n=0;n<3;n++)b.Pole(new(x,y+h-n*.65f,3),new(x,y+h+.2f-n*.65f,3),r*.94f,r*.94f,0x995340,10);
    }
    if(type==19)for(int i=-3;i<=3;i++)b.Pole(new(i,y,-3),new(i,y+2.75f,-3),.23f,.06f,iron);
    break;
   case 11:case 13:case 14:
    for(int i=0;i<3;i++)Block(0,2.51f+i*.13f,-6.15f,10.8f-i*.51f,.13f,2.1f-i*.18f,i==1?pale:trim);
    for(int i=-9;i<=9;i++)Block(i*.53f,2.47f,-7.18f,.088f,.088f,.09f,0xe1ad54);
    if(type==13)for(int i=0;i<4;i++)Block(0,y+.23f+i*.41f,-4.78f,10-i*2,.46f,.72f,i%2==0?trim:pale);
    if(type==14){
     // Raised plunge pool inside the west rear bay.
     b.Box(new(-3.42f,.41f,2.76f),new(3.4f,.82f,3.39f),0x367f86,true);
     for(int s=-1;s<=1;s+=2){Block(-3.42f+s*1.69f,.49f,2.76f,.2f,1,3.56f,pale);Block(-3.42f,.49f,2.76f+s*1.69f,3.48f,1,.2f,pale);}
    }
    break;
   case 12:case 18:
    Block(-4,y+1.9f,2,3,3.8f,4,trim);Block(-4,y+4,2,3.3f,.24f,4.3f,pale);
    for(int n=0;n<6;n++)Block(-4,y+.45f+n*.53f,-.04f,2.31f,.27f,.09f,iron);
    if(type==12)for(int i=0;i<12;i++)Block(3.2f,1.06f+i*.116f,-5.27f,2.42f,.112f,.068f,0x9e4130);
    break;
  }
 }
 void FitOut(Lot b,float y,int type,int plan,int trim){
  var paper=0xdcd1aa;
  void Box(float x,float h,float z,float w,float a,float d,int c,bool solid=false)=>b.Box(new(x,h+y,z),new(w,a,d),c,solid);
  int trade=y>0?18:type;
  float offset=(plan%3-1)*.48f;
  // Twelve layouts combine storage position, work stations and seating direction.
  if(y==0&&type<6){
   float x=-3.25f;
   switch(type){
    case 0:
     Box(x,2.34f,-.21f,1.69f,.76f,.23f,0xdadad2);
     Box(x,2.34f,-.35f,.22f,.63f,.06f,0xba332b);
     Box(x,2.34f,-.35f,.72f,.19f,.06f,0xba332b);
     Box(-4.95f,1.21f,-2.97f,.62f,2.42f,.68f,0xb5c6c6,true);
     for(int j=0;j<5;j++)Box(-4.62f,1.06f+j*.13f,-3.01f,.03f,.053f,.47f,iron);
     break;
    case 1:
     for(int j=0;j<6;j++){
      float a=-4.39f+.38f*j;
      Box(a,1.21f,-2.72f,.046f,.42f,.046f,iron);
      Box(a,1.45f,-2.72f,.17f,.055f,.062f,j%2==0?trim:wood);
     }
     break;
    case 2:
     for(int j=0;j<4;j++){
      Box(-4.83f,.27f+j*.49f,-3.9f,1,.475f,.8f,0xab8446,true);
      Box(-4.83f,.27f+j*.49f,-3.9f,.074f,.478f,.815f,iron);
     }
     for(int j=0;j<5;j++)b.Rock(new(-3.37f+j*.32f,1.15f,-2.95f),new(.2f,.17f,.18f),0xb87d35);
     break;
    case 3:
     for(int j=-2;j<=2;j++){
      Box(x+j*.54f,2.43f,-.35f,.459f,.81f,.24f,iron);
      Box(x+j*.54f,2.51f,-.49f,.373f,.54f,.04f,j==1?0x8e4033:0x588380);
     }
     break;
    case 4:
     for(int j=0;j<3;j++){
      float a=-4.41f+j*1.16f;
      b.Pole(new(a,0,-3.73f),new(a,.6f,-3.73f),.12f,.083f,iron);
      b.Pole(new(a,.6f,-3.73f),new(a,.7f,-3.73f),.31f,.31f,wood,8,true);
      b.Pole(new(a,3.2f,-2.67f),new(a,2.18f,-2.67f),.013f,.015f,iron);
      b.Pole(new(a,1.97f,-2.67f),new(a,2.18f,-2.67f),.22f,.07f,0xac6c33,8);
     }
     break;
    case 5:
     for(int j=0;j<2;j++){
      Box(-4.88f,1.33f,-3.45f+j*.92f,.88f,2.66f,.88f,iron,true);
      for(int k=0;k<13;k++){
       Box(-4.428f,.31f+k*.17f,-3.45f+j*.92f,.032f,.114f,.7f,0x292d31);
       Box(-4.409f,.31f+k*.17f,-3.22f+j*.92f,.02f,.046f,.061f,k%4==0?0xd4ae4d:0x67b4a5);
      }
     }
     break;
   }
  }
  if(type>=6&&y==0){
   if(type!=14){
    Box(-3.38f,.41f,2.88f,2.04f,.82f,2.79f,wood,true);
    Box(-3.38f,.9f,2.88f,2.02f,.17f,2.77f,type==6||type==18?paper:trim);
    if(type==6||type==18)Box(-3.38f,1.06f,3.84f,1.54f,.19f,.57f,0xc6cfbe);
    else for(int i=-1;i<=1;i++)Box(-3.38f+i*.62f,1.26f,3.53f,.57f,.56f,.86f,0xac8755);
   }
   for(int n=0;n<((type==18||type==13)?3:2+plan/6);n++){
    float x=-3.47f+offset,z=-3.86f+1.36f*n;
    switch(trade){
     case 9:
      Box(x,.55f,z,2.4f,1.1f,.99f,0xb3c6bf,true);
      for(int j=-1;j<=1;j++){
       Box(x+j*.77f,1.12f,z,.71f,.06f,.93f,0x759697);
       Box(x+j*.77f+.24f,1.18f,z,.035f,.093f,.51f,iron);
      }
      break;
     case 10:
      Box(x,1.15f,z,2.61f,2.3f,.64f,wood,true);
      for(int j=0;j<6;j++)for(int k=-2;k<=2;k++){
       Box(x+.51f*k,.25f+j*.353f,z-.327f,.46f,.31f,.03f,0x863830);
       Box(x+.51f*k,.25f+j*.353f,z-.358f,.27f,.042f,.038f,iron);
      }
      break;
     case 12:case 14:
      for(int j=-1;j<=1;j++){
       float dx=x+j*.74f;
       Box(dx,1.14f,z,.69f,2.28f,.75f,trade==12?0xa73728:0x528988,true);
       for(int k=0;k<4;k++)Box(dx,1.79f+k*.09f,z-.38f,.43f,.042f,.03f,iron);
       Box(dx+.21f,1.11f,z-.41f,.06f,.3f,.08f,paper);
      }
      if(trade==12)b.Pole(new(x+1.26f,0,z),new(x+1.26f,3.26f,z),.058f,.058f,0xd8a85b);
      break;
     case 15:
      Box(x,.76f,z,2.23f,1.52f,.91f,wood,true);
      for(int j=0;j<2;j++){
       Box(x,.61f+.57f*j,z-.469f,2.12f,.48f,.045f,iron);
       Box(x,.61f+.57f*j,z-.512f,1.35f,.086f,.078f,paper);
      }
      for(int j=-2;j<=2;j++)b.Rock(new(x+j*.4f,1.65f,z),new(.19f,.16f,.33f),0xc78c47);
      break;
     case 16:
      for(int j=-1;j<=1;j++){
       float dx=x+j*.84f;
       b.Pole(new(dx,0,z),new(dx,1.35f,z),.41f,.41f,cement,9,true);
       b.Pole(new(dx,1.35f,z),new(dx,1.53f,z),.42f,.19f,0xb19454,9);
       b.Pole(new(dx,.54f,z),new(dx,.7f,z),.421f,.421f,iron,9);
      }
      break;
     case 17:
      Box(x,.46f,z,2.6f,.92f,.74f,wood,true);
      Box(x,1.24f,z,.89f,.56f,.12f,iron);
      for(int i=-1;i<=1;i++)Box(x+.16f*i,1,z-.19f,.13f,.03f,.18f,paper);
      if(n==0)for(int j=-6;j<=6;j++)Box(x+.21f*j,1.63f,z+.32f,.037f,3.26f,.04f,iron,true);
      break;
     case 18:
      if(n==1)break;
      for(int j=0;j<2;j++){
       Box(x,.51f+1.31f*j,z,2.53f,.19f,.95f,0x7c8e71,true);
       Box(x-.96f,.68f+1.31f*j,z,.46f,.14f,.78f,paper);
       Box(x+.62f,.63f+1.31f*j,z,.94f,.09f,.92f,trim);
       for(int i=-1;i<=1;i+=2)Box(x+1.23f*i,1.04f,z+.43f*(2*j-1),.09f,2.12f,.09f,iron,true);
      }
      break;
     case 19:
      Box(x,1.2f,z,2.36f,2.4f,.81f,0x5f716a,true);
      for(int j=-1;j<=1;j++){
       Box(x+j*.74f,1.69f,z-.42f,.61f,.47f,.048f,iron);
       Box(x+j*.74f,1.72f,z-.45f,.43f,.24f,.048f,paper);
       Box(x+j*.74f,1.72f,z-.48f,.032f,.19f,.018f,0x342f2c);
       Box(x+j*.74f,.86f,z-.47f,.14f,.44f,.117f,0x9c3924);
      }
      break;
     case 7:case 13:
      for(int j=-1;j<=1;j++){
       Box(x+j*.84f,.24f,z,.63f,.48f,.57f,trade==13?0x883f36:wood,true);
       Box(x+j*.84f,.71f,z-.31f,.63f,.55f,.08f,trim);
      }
      if(trade!=13)Box(x,.79f,z+.46f,2.56f,.09f,.48f,wood,true);
      Box(-3.56f,1.91f,.229f,3.25f,1.42f,.046f,trade==13?paper:0x304441);
      break;
     case 6:
      Box(x,.39f,z,2.12f,.78f,.82f,iron,true);Box(x,.86f,z,2.12f,.15f,.82f,paper);
      Box(x-.84f,1,z,.36f,.19f,.69f,trim);
      b.Pole(new(x+1,y,z),new(x+1,y+2.34f,z),.031f,.029f,iron);
      Box(x+.86f,2,z,.24f,.46f,.15f,0x97bdba);break;
     case 8:
      Box(x,.67f,z,2.33f,1.34f,.99f,iron,true);
      b.Pole(new(x-.87f,y+1.35f,z),new(x+.84f,y+1.35f,z),.42f,.42f,trim,10);
      for(int j=0;j<4;j++)Box(x-.74f+j*.28f,.98f,z-.51f,.13f,.15f,.05f,paper);break;
     default:
      for(int j=0;j<3;j++){
       Box(x,.27f+j*.61f,z,2.52f,.086f,.74f,iron,true);
       for(int i=0;i<7;i++)Box(x-1+i*.34f,.54f+j*.61f,z,.3f,b.R(.26f,.53f),.47f,b.Pick(trim,wood,paper,iron));
      }
      for(int i=-1;i<=1;i+=2)Box(x+i*1.23f,1,z,.09f,2,.73f,iron);
      break;
    }
   }
  }
  float xx=plan%2==0?1.41f:2.76f,zz=plan<6?-3.58f:-.76f;
  Box(xx,.32f,zz,.99f,.64f,.74f,trim,true);
  Box(xx,.72f,zz+(plan<6?-.34f:.34f),.99f,.51f,.09f,wood);
  float shelf=1.95f+offset;
  Box(shelf,.78f,4.55f,plan%4==0?2.43f:1.37f,1.56f,.58f,plan%3==0?iron:wood,true);
  for(int i=0;i<=plan%4;i++)Box(shelf,.28f+i*.34f,4.24f,.69f,.059f,.062f,paper);
  if(y!=0)return;
  if(plan==4||plan==9||plan==11){
   Vector3 p=new(1.95f,.13f,-2.18f);
   b.Rock(p-Vector3.up*.058f,new(.84f,.025f,.46f),0x612e29);
   Bones(b,p,1,plan==9);
   if(plan==4)Bones(b,p+new Vector3(.16f,0,.67f),.54f,false,true);
  }else if(plan%2==0){
   for(int i=0;i<3;i++)b.Box(new(1.54f+i*.26f,.09f,-2.37f),new(.28f,.012f,.38f),paper,false,0,0,31*i);
  }
 }
 void Bones(Lot b,Vector3 origin,float scale,bool clothed,bool pet=false){
  Vector3 At(float x,float z)=>origin+new Vector3(x,0,z)*scale;
  const int bone=0xc0af8d;
  b.Rock(At(-.68f,0),new Vector3(.15f,.12f,.14f)*scale,bone);
  if(pet)b.Rock(At(-.88f,0),new Vector3(.16f,.085f,.08f)*scale,bone);
  b.Pole(At(-.56f,0),At(.31f,0),.04f*scale,.06f*scale,bone);
  if(clothed)b.Rock(At(-.12f,0),new(.46f,.15f,.27f),0x534a44);
  for(int i=0;i<6;i++)b.Pole(At(-.43f+i*.08f,-.17f),At(-.43f+i*.08f,.17f),.024f*scale,.019f*scale,bone,4);
  for(int i=-1;i<=1;i+=2){
   b.Pole(At(.22f,0),At(.91f,.18f*i),.045f*scale,.025f*scale,bone);
   b.Pole(At(-.4f,.15f*i),At(-.04f,.44f*i),.032f*scale,.026f*scale,bone);
   b.Pole(At(-.04f,.44f*i),At(.21f,.31f*i),.027f*scale,.02f*scale,bone);
  }
 }
}