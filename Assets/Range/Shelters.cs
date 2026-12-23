using UnityEngine;
using static UnityEngine.Mathf;
public partial class Frontier {
 const int iron=0x424e50,wood=0x855b40,cement=0x958e7f;
 readonly string[] tenants={"NCR   /   CLINIC","RAJ   CYCLES","RATION   17","NORTH   LINE","DILLI   TEA","RELAY   06","DISTRICT HOSPITAL","MUNICIPAL SCHOOL","PUMP WORKS","COLD STORAGE","POST OFFICE","BOOK HOUSE","FIRE STATION","CINEMA","BATH CLUB","BAKERY","GRAIN MILL","POLICE","HOSTEL","SUBSTATION"};
 void House(Lot b,bool urban,int floors,int role,Lot room,int layout=0,bool campus=false){
  const float w=5.6f,d=5.1f,H=3.45f;
  int wall=b.Pick(0xc1ac89,0xbf9679,0xc6bc9a,0x92a29a,0xb0aca1,0xb48769);
  int trim=role==0?0x49736d:b.Pick(0x884435,0x3d6263,0x535950,0xac7437);
  void Slab(float x,float y,float z,float a,float h,float l,int color,bool hard=true)=>b.Box(new(x,y,z),new(a,h,l),color,hard);
  float depth=2.1f;
  for(int j=-1;j<=1;j++)for(int i=-1;i<=1;i++)depth=Max(depth,.42f-b.Ground(land,i*5.8f,j*5.4f));
  Slab(0,-depth*.5f,0,11.46f,depth,10.52f,cement);
  float slope=Clamp(-b.Ground(land,0,-8.8f)+.055f,.1f,3);
  b.Box(new(0,-slope/2-.083f,-7),new(2.6f,.176f,Sqrt(13.69f+slope*slope)),cement,true,0,-Atan(slope/3.7f)*Rad2Deg);
  for(int k=0;k<floors;k++){
   float y=k*H;
   for(int s=-1;s<=1;s+=2){
    bool bay=!campus&&k>0&&(role%4==1||role%4==3&&s<0||role%4==2&&s>0);
    if(bay){
     float x=3.23f*s,z=-6.76f;
     Slab(x,y-.095f,-5.94f,4.86f,.19f,1.68f,cement);
     Slab(x,y+3.355f,-5.94f,4.86f,.19f,1.68f,cement);
     Slab(x,y+.47f,z,4.86f,.94f,.21f,trim);
     Slab(x,y+2.91f,z,4.86f,.77f,.21f,wall);
     for(int n=-1;n<=1;n++){
      Slab(x+n*2.08f,y+1.73f,z,n==0?.16f:.7f,1.59f,.21f,wall);
      if(n!=0)Slab(x+n*2.34f,y+1.65f,-5.94f,.18f,3.3f,1.68f,wall);
     }
     Slab(x,y+2.6f,z-.26f,4.92f,.12f,.67f,trim,false);
    }else{
    // Street windows and an unobstructed central entrance.
    Slab(3.23f*s,y+.495f,-d,4.76f,.99f,.24f,wall);
    Slab(1.51f*s,y+1.71f,-d,1.32f,1.44f,.24f,wall);
    Slab(5*s,y+1.71f,-d,1.25f,1.44f,.24f,wall);
    Slab(3.25f*s,y+1,-d-.13f,2.45f,.115f,.4f,trim,false);
    Slab(3.32f*s,y+1.7f,-d,.064f,1.4f,.08f,wood,false);
    }
    if(campus){
     // Cross-corridor spans both wings, forward of the stair flight.
     Slab(w*s,y+1.63f,1.89f,.22f,3.26f,6.6f,wall);
     Slab(w*s,y+1.63f,-4.3f,.22f,3.26f,1.8f,wall);
     Slab(w*s,y+2.89f,-2.4f,.22f,.75f,2,wall);
     Slab(s*4.02f,y+1.66f,d,3.21f,3.32f,.24f,wall);
     continue;
    }
    // Deep-set shutter pairs, lintels and fading lower render along the cross streets.
    Slab(w*s,y+.49f,0,.22f,.98f,10.32f,wall);
    Slab(w*s,y+2.84f,0,.22f,1,10.32f,wall);
    Slab(w*s,y+1.66f,0,.22f,1.37f,2.93f,wall);
    for(int j=-1;j<=1;j+=2){
     Slab(w*s,y+1.66f,4.19f*j,.22f,1.37f,2.07f,wall);
     float center=2.3f*j;
     Slab(5.73f*s,y+.985f,center,.41f,.112f,1.97f,cement,false);
     Slab(5.79f*s,y+2.37f,center,.66f,.092f,2.11f,trim,false);
     Slab(5.61f*s,y+1.65f,center,.093f,1.38f,.086f,wood,false);
     if((role+k+j+s)%3!=0){
      float z=center+.416f*s;
      Slab(5.72f*s,y+1.65f,z,.068f,1.36f,.81f,trim,false);
      for(int n=0;n<6;n++)Slab(5.77f*s,y+1.155f+n*.194f,z,.038f,.043f,.81f,iron,false);
     }else b.Box(new(5.79f*s,y+1.62f,center),new(.056f,.168f,2.1f),wood,false,0,19*j);
    }
    Slab(5.73f*s,y+.286f,0,.061f,.55f,10.32f,trim,false);
    Slab(5.79f*s,y+1.64f,4.71f,.114f,3.48f,.118f,iron,false);
    if(urban&&role%2==0){
     Slab(5.89f*s,y+2.28f,-.058f,.54f,.71f,1.13f,0xc7bd9e,false);
     for(int n=0;n<6;n++)Slab(6.17f*s,y+2.02f+n*.103f,-.06f,.032f,.04f,.83f,iron,false);
    }
    Slab(s*4.02f,y+1.66f,d,3.21f,3.32f,.24f,wall);
    Slab(s*.89f,y+1.21f,-d,.105f,2.42f,.29f,trim,false);
    if(k==0&&role%2==0)b.Box(new(3.24f*s,1.58f,-5.29f),new(2.5f,.19f,.092f),wood,false,s*16);
   }
   Slab(0,y+2.86f,-d,11.22f,.87f,.24f,wall);
   if(campus||!BackRoom(b,role,k,y,wall,trim,floors)){
   Slab(0,y+.52f,d,4.87f,1.04f,.24f,wall);
   Slab(0,y+2.88f,d,4.87f,.87f,.24f,wall);
   Slab(0,y+1.66f,d,.12f,1.34f,.21f,trim,false);
   }
   if(k>0&&(campus||role%4==0)){
    Slab(0,y-.03f,-5.87f,6,.19f,1.74f,cement);
    Slab(0,y+.88f,-6.62f,6,.09f,.088f,iron);
    for(int s=-4;s<=4;s++)Slab(.71f*s,y+.42f,-6.62f,.059f,.88f,.06f,iron,false);
   }
   if(k>0&&!campus&&role%4!=0)Slab(0,y+1.23f,-d,1.73f,2.46f,.24f,wall);
   if(k+1<floors){
    Slab(-.97f,y+H-.095f,0,9.52f,.19f,10.55f,cement);
    Slab(4.69f,y+H-.095f,-3.2f,1.85f,.19f,4.1f,cement);
    Slab(4.69f,y+H-.095f,4.32f,1.85f,.19f,1.94f,cement);
    for(int i=0;i<15;i++)
     Slab(4.58f,y+(i+1)*H/15-.112f,-1.36f+.306f*i,1.52f,.224f,.314f,wood);
    b.Box(new(3.78f,y+2.57f,.79f),new(.072f,.078f,5.67f),iron,false,0,-37);
    for(int i=0;i<5;i++)Slab(3.78f,y+.65f+i*.695f,-1.15f+i*.92f,.06f,.84f,.06f,iron,false);
   }else Slab(0,y+H-.095f,0,11.58f,.19f,10.59f,cement);
   Slab(-3.72f,y+1.55f,.35f,3.67f,3.1f,.155f,wall);
   Slab(-.77f,y+1.54f,2.58f,.16f,3.08f,2.32f,wall);
   // Each shop keeps its original trade. Upper floors are living quarters.
   if(k==0)Entrance(room.root,role,layout,trim);
   if(k==0)Frontage(b,role,floors*H,trim);
   if(campus){
    room.Box(new(1.05f,y+.52f,.68f),new(3.4f,1.04f,.76f),trim,true);
    room.Box(new(1.05f,y+1.08f,.68f),new(3.52f,.08f,.86f),cement);
    continue;
   }
   FitOut(room,y,role,(layout+k)%12,trim);
   if(k==0&&role>=6)continue;
   var shell=b;b=room;
   bool clinic=role==0&&k==0;
   Slab(-3.35f,y+.34f,3.16f,1.62f,.68f,2.63f,clinic?iron:wood);
   Slab(-3.35f,y+.76f,3.16f,1.61f,.16f,2.59f,clinic?0xc2d4c9:trim,false);
   Slab(-3.35f,y+.91f,4.09f,1.26f,.17f,.49f,0xe1d5b7,false);
   Slab(-3.15f,y+.91f,-.13f,3.43f,1.82f,.57f,wood);
   for(int j=0;j<3;j++){
    Slab(-3.15f,y+.31f+j*.58f,-.51f,3.49f,.075f,.46f,iron,false);
    for(int n=0;n<5;n++){
     float x=-4.35f+n*.58f,r=y+.349f+j*.58f;
     if((j+n+role+k)%4==0)continue;
     if((j+n)%3==1){
      for(int m=-1;m<=1;m++){
       var start=new Vector3(x+.128f*m,r,-.57f);
       b.Pole(start,start+Vector3.up*.209f,.054f,.056f,clinic?0xe6e2cf:0x576252,6);
       b.Pole(start+Vector3.up*.21f,start+Vector3.up*.273f,.031f,.026f,trim,6);
      }
     }else{
      float height=b.R(.246f,.394f);
      Slab(x,r+height/2,-.53f,.398f,height,.31f,b.Pick(trim,0xc29d5f,0xc5c0ad,0x655141),false);
      Slab(x,r+height*.66f,-.692f,.16f,.092f,.016f,0xd3cbb4,false);
      Slab(x,r+height,-.53f,.042f,.012f,.315f,0x987d54,false);
     }
    }
   }
   Slab(-3.23f,y+.47f,-2.85f,3.15f,.94f,.69f,trim);
   Slab(-3.23f,y+.97f,-2.85f,3.28f,.078f,.79f,wood,false);
   if(clinic||role==5){
    Slab(-3.91f,y+1.29f,-2.84f,.65f,.45f,.145f,iron,false);
    Slab(-3.91f,y+1.31f,-2.93f,.58f,.35f,.022f,0x6c9285,false);
   }else for(int j=0;j<3;j++)b.Pole(new(-4+j*.33f,y+1,-2.91f),new(-4+j*.33f,y+1.29f,-2.91f),.086f,.057f,0x4f6353);
   Slab(1.35f,y+.76f,2.48f,1.57f,.115f,1.05f,wood);
   for(int i=0;i<4;i++)Slab(1.35f+(i%2-.5f)*1.38f,y+.36f,2.48f+(i/2-.5f)*.9f,.09f,.73f,.09f,iron,false);
   b.Box(new(1.76f,y+.25f,1.18f),new(.48f,.5f,.45f),trim,true,0,0,23);
   Slab(2.05f,y+.028f,-1.82f,2.35f,.042f,2.8f,trim,false);
   DressRoom(b,y,k==0?role:6,trim);
   b=shell;
  }
  float roof=floors*H;
  if(role==1||role==4){
   // Veranda with a recessed, striped fascia.
   for(int side=-1;side<=1;side+=2){
    Slab(side*4.53f,1.21f,-7.56f,.2f,2.54f,.2f,trim);
    Slab(side*4.53f,.33f,-7.56f,.44f,.73f,.44f,cement);
   }
   b.Box(new(0,2.53f,-6.55f),new(10.2f,.175f,3.1f),trim,false,0,-6);
   Slab(0,2.29f,-8.03f,10.26f,.31f,.093f,trim,false);
   for(int j=-7;j<=7;j++)Slab(.66f*j,2.3f,-8.09f,.33f,.304f,.056f,0xbda578,false);
  }
  if(urban&&role==2){
   Slab(-2.74f,roof+1.14f,1.1f,4.57f,2.41f,5.76f,wall);
   Slab(-2.74f,roof+2.41f,1.1f,4.95f,.23f,6.23f,trim);
   Slab(-2.76f,roof+1.05f,-1.82f,1.36f,2.11f,.09f,wood,false);
   for(int j=0;j<6;j++)Slab(-2.77f,roof+.26f+j*.31f,-1.89f,1.27f,.059f,.048f,iron,false);
  }
  if(role==3||role==5){
   for(int i=0;i<3;i++){
    b.Box(new(2.74f,roof+(urban||role==5?.54f:1.27f),-3.7f+i*.68f),new(3.7f,.08f,.654f),0x324654,false,0,-16);
   }
  }
  if(urban||role==0||role==5){
   Slab(0,roof+.24f,-d,11.44f,.48f,.22f,wall);
   Slab(-w,roof+.24f,0,.24f,.48f,10.4f,wall);
   b.Pole(new(2,roof,2),new(2,roof+2.1f,2),1.12f,1.08f,iron,10,true);
   for(int i=0;i<3;i++)b.Pole(new(2,roof+.23f+i*.75f,2),new(2,roof+.31f+i*.75f,2),1.16f,1.16f,0x687172,10);
   b.Pole(new(-3,roof,0),new(-3,roof+3.7f,0),.064f,.04f,iron);
   for(int i=0;i<3;i++)Slab(-3,roof+3+i*.24f,0,1.42f-i*.23f,.046f,.055f,iron,false);
  }else{
   for(int side=-1;side<=1;side+=2){
    b.Box(new(0,roof+.91f,side*2.83f),new(12.1f,.23f,6.04f),trim,true,0,side*18);
    for(int j=-6;j<=6;j++)if(role!=2||j<3)b.Box(new(j*.91f,roof+1.042f,side*2.83f),new(.071f,.054f,6.01f),wood,false,0,side*18);
    var top=new Vector3(side*w,roof+1.84f,0);var a=new Vector3(side*w,roof,-d);var c=new Vector3(side*w,roof,d);
    b.Face(a,top,c,c,wall);b.Face(c,top,a,a,wall);
   }
  }
  if(urban||role>=6){
   float g=b.Ground(land,0,-8);
   for(int j=-5;j<=5;j++){
    float x=1.68f*j;
    if(Abs(x)<1.7f)continue;
    float baseY=b.Ground(land,x,-7.52f);
    Slab(x,baseY-.38f,-7.52f,1.68f,.975f,3.92f,cement);
    Slab(x,baseY+.106f,-9.44f,1.67f,.172f,.19f,j%2==0?iron:0xd5b865);
   }
   if(role==0){
    Slab(-4.6f,3.42f,-5.86f,.91f,.91f,.114f,0xf1dfca,false);
    Slab(-4.6f,3.42f,-5.939f,.214f,.764f,.041f,0xb03a2c,false);
    Slab(-4.6f,3.42f,-5.94f,.764f,.214f,.041f,0xb03a2c,false);
   }else if(role==3||role==4){
    Slab(4.26f,.54f,-7.18f,2.15f,1.03f,.99f,wood);
    for(int i=0;i<4;i++){
     Slab(3.58f+i*.46f,1.19f,-7.17f,.42f,.27f,.78f,0xb1884d,false);
     b.Rock(new(3.58f+i*.46f,1.34f,-7.12f),new(.235f,.168f,.37f),b.Pick(0xa46631,0x805030,0x777d3d));
    }
   }
   Slab(0,2.95f,-5.32f,4.65f,.731f,.146f,trim,false);
   var sign=Group("Trade",new(0,2.97f,-5.41f),b.root).gameObject.AddComponent<TextMesh>();
   sign.text=tenants[role];sign.fontSize=60;sign.characterSize=.064f;sign.anchor=TextAnchor.MiddleCenter;sign.color=new(.94f,.861f,.66f);
   WorldText(sign);
  }
  if(!urban&&role<6){
   // The back gardens transition into orchard and small livestock yards.
   for(int j=0;j<6;j++){
    float x=b.R(-9,9),z=b.R(8,18);
    if(j==0&&z>12&&Abs(x)<5&&structures.TrueForAll(q=>(q-b.root.TransformPoint(new Vector3(x,0,z))+Vector3.up*b.root.position.y).sqrMagnitude>132))Tree(b,x,z,.86f,false);
    Weeds(b,x,z);
   }
   if(role==1||role==3||role==4){
    var p=new Vector3(-7.84f,b.Ground(land,-7.84f,.1f),.1f);
    // Lean-to roof supported by posts.
    for(int z=-4;z<=4;z+=4){
     b.Box(p+new Vector3(-1.86f,1.06f,z),new(.154f,2.62f,.154f),wood,true);
     b.Box(p+new Vector3(0,2.79f,z),new(4.36f,.14f,.15f),wood,false,12);
    }
    for(int j=-5;j<=5;j++)b.Box(p+new Vector3(0,2.87f,j*.9f),new(4.46f,.079f,.895f),j%3==0?0x757e79:0x686d65,false,12);
    for(int i=0;i<3;i++){
     var pt=p+new Vector3(-.58f+i*.58f,0,1.8f+i*.72f);
     b.Pole(pt,pt+Vector3.up*1.02f,.38f,.38f,trim,9,true);
     for(int j=0;j<3;j++)b.Pole(pt+Vector3.up*(.13f+j*.39f),pt+Vector3.up*(.19f+j*.39f),.397f,.397f,iron,9);
    }
   }
   for(int side=-1;side<=1;side+=2){
    for(int i=0;i<4;i++){
     float x=side*(2.3f+i*1.72f),z=-9.13f,ground=b.Ground(land,x,z);
     Slab(x,ground+.48f,z,.145f,1.23f,.146f,wood);
     if(i!=3)for(int j=0;j<2;j++)b.Box(new(x+.86f*side,ground+.45f+j*.36f,z),new(1.94f,.109f,.094f),wood,i==0&&j==0,b.R(-5,5));
    }
    Slab(side*4.66f,1.23f,-6.64f,.159f,2.54f,.159f,wood);
   }
   if(role%2==0){
    var p=new Vector3(-6.94f,b.Ground(land,-6.94f,-3.68f),-3.68f);
    b.Pole(p,p+Vector3.up*1.4f,1.08f,.87f,0xc4a055,9,true);
    b.Pole(p+Vector3.up*1.39f,p+Vector3.up*2.31f,1.25f,.07f,0xad833f,8);
   }
  }
  if(role!=1&&role!=4)for(int i=-6;i<=6;i++)b.Box(new(i*.73f,2.48f,-5.96f),new(.734f,.104f,1.71f),i%2==0?trim:0xb8a783,false,0,-9);
  for(int i=0;i<8;i++){
   float x=b.R(3.4f,5.56f);
   for(float y=roof;y>roof-1.8f-b.R(0,1.7f);y-=.29f)b.Rock(new(x,y,-5.36f),new(.235f,.39f,.158f),b.Pick(0x465b35,0x63733b,0x53663d));
  }
  float rubble=b.R(0,1)>.5f?-1:1;
  for(int j=0;j<29;j++){
   float x=rubble*b.R(2.4f,6.8f),z=b.R(-8.2f,-5.62f);
   b.Box(new(x,b.Ground(land,x,z)+.09f,z),new(b.R(.18f,.72f),b.R(.14f,.43f),b.R(.18f,.44f)),b.Pick(0x975e4a,cement,0x666461),false,b.R(-37,37),0,b.R(-50,50));
  }

  for(int i=0;i<15;i++)Weeds(b,b.R(-6,-2),b.R(-8,-5.65f));
 }

 void DressRoom(Lot b,float y,int trade,int trim){
  void Put(float x,float h,float z,float w,float height,float depth,int tint,float turn=0)=>
   b.Box(new(x,y+h,z),new(w,height,depth),tint,false,0,0,turn);
  const int paper=0xdecfae;
  // Hinged shutters, bedroom wall map, pinned notices and table evidence.
  Put(-3.25f,1.69f,.449f,1.54f,1.03f,.062f,wood);
  Put(-3.25f,1.69f,.488f,1.425f,.934f,.025f,0x536056);
  for(int i=0;i<4;i++){
   b.Box(new(-3.71f+i*.302f,y+1.73f+b.R(-.15f,.15f),.51f),new(.247f,.39f,.013f),paper,false,b.R(-17,17));
   Put(-3.71f+i*.302f,1.79f,.521f,.042f,.039f,.01f,0x8a382d);
  }
  for(int i=0;i<2;i++){
   Put(1.1f+.28f*i,.826f,2.46f,.32f,.01f,.43f,paper,i*24-6);
   Put(1.1f+.28f*i,.833f,2.46f,.19f,.006f,.048f,trim,i*24-6);
   Put(2.05f,.055f,-1.82f+(i==0?-1:1)*1.22f,2.25f,.01f,.069f,0xbba678);
  }
  var mug=new Vector3(1.81f,y+.82f,2.37f);
  b.Pole(mug,mug+Vector3.up*.176f,.071f,.087f,paper,8);
  b.Pole(mug+Vector3.up*.176f,mug+Vector3.up*.18f,.078f,.078f,iron,8);
  Put(1.35f,3,2.48f,.026f,.56f,.025f,iron);
  b.Pole(new(1.35f,y+2.68f,2.48f),new(1.35f,y+2.92f,2.48f),.34f,.083f,trim,9);
  Put(1.35f,2.664f,2.48f,.12f,.095f,.123f,paper);
  if(trade==0){
   Put(-2.38f,1.16f,3.72f,.047f,2.32f,.042f,iron);
   Put(-2.55f,2.24f,3.72f,.44f,.036f,.036f,iron);
   Put(-2.72f,2,3.72f,.188f,.36f,.079f,0xbbd6cf);
   Put(-2.72f,1.57f,3.72f,.018f,.54f,.019f,paper);
   Put(-3.34f,.856f,2.51f,1.61f,.05f,1.21f,0x648782);
  }else if(trade==1){
   for(int j=0;j<2;j++){
    Vector3 start=new(-4.42f+j*1.38f,y+2.39f,.235f);
    for(int i=0;i<14;i++){
     float angle=i*PI/7;
     Vector3 Spoke(float a)=>start+new Vector3(.48f*Cos(a),.48f*Sin(a),0);
     b.Pole(Spoke(angle),Spoke(angle+PI/7),.053f,.053f,0x343537,5);
     if(i%2==0)b.Pole(start,Spoke(angle),.012f,.012f,cement,3);
    }
   }
  }else if(trade==5){
   Put(-3.11f,1.196f,-2.73f,.71f,.368f,.39f,iron);
   Put(-3.27f,1.81f,-2.71f,.019f,1,.022f,iron);
   for(int i=0;i<6;i++)Put(-3.39f+.093f*i,1.21f,-2.94f,.025f,.206f,.034f,cement);
  }else if(trade==4){
   var kettle=new Vector3(-2.32f,y+1.01f,-2.71f);
   b.Pole(kettle,kettle+Vector3.up*.29f,.192f,.16f,iron,9);
   b.Pole(kettle+Vector3.up*.29f,kettle+Vector3.up*.39f,.18f,.049f,cement,9);
   b.Pole(kettle+Vector3.up*.09f,kettle+new Vector3(.319f,.293f,0),.085f,.046f,iron);
  }else{
   Put(-3.39f,.89f,2.69f,1.56f,.113f,1.62f,trim);
   for(int j=0;j<3;j++)Put(-3.39f,.953f,2.03f+j*.117f,1.56f,.021f,.046f,paper);
  }
 }
}
