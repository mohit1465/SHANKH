using UnityEngine;
using static UnityEngine.Mathf;
public partial class Frontier {
 // A real extension through the rear wall. Offset the back room for an L or T plan.
 bool BackRoom(Lot b,int role,int k,float y,int wall,int trim,int floors){
  if(role%4==1||role==4||role==0||k>role%3)return false;
  float left=role%3==0?-5.55f:-2.4f,right=role%3==1?5.55f:2.4f;
  float width=right-left,mid=(right+left)/2,depth=2.6f+.43f*(role%4),back=5.2f+depth;
  if(k==0){
   for(int i=-1;i<=1;i++)if(b.Ground(land,mid+i*width*.5f,back)>-.03f)return false;
   b.Box(new(mid,-1.2f,5.2f+depth/2),new(width+.21f,2.4f,depth+.08f),cement,true);
  }else for(int i=-1;i<=1;i++)if(b.Ground(land,mid+i*width*.5f,back)>-.03f)return false;
  void Wall(float x,float h,float z,float w,float height,float d,int color)=>b.Box(new(x,y+h,z),new(w,height,d),color,true);
  foreach(int s in new[]{-1,1}){
   Wall(s*1.68f,1.64f,5.1f,1.53f,3.28f,.24f,wall);
   Wall(mid+s*width/2,1.64f,5.2f+depth/2,.2f,3.28f,depth+.22f,wall);
   Wall(mid+s*(width/4+.55f),1.69f,back,width/2-1.1f,1.49f,.2f,wall);
  }
  Wall(0,2.86f,5.1f,1.9f,.84f,.24f,wall);
  Wall(mid,.48f,back,width,.96f,.2f,trim);
  Wall(mid,2.86f,back,width,.88f,.2f,wall);
  Wall(mid,3.355f,5.25f+depth/2,width+.47f,.19f,depth+.28f,cement);
  if(k==Min(floors-1,role%3))Wall(mid,3.62f,back,width+.15f,.36f,.21f,trim);
  return true;
 }
 void Campus(Lot b,Lot r,int role){
  bool school=role==7;
  int accent=school?0x994c36:0x306664,cream=school?0xd8b782:0xc5c7bc;
  House(b,true,school?2:4,role,r,1,true);
  void S(float x,float y,float z,float w,float h,float d,int col,bool hard=true)=>b.Box(new(x,y,z),new(w,h,d),col,hard);
  void F(float x,float y,float z,float w,float h,float d,int col,bool hard=false)=>r.Box(new(x,y,z),new(w,h,d),col,hard);
  // Follow the ground between the threshold and the existing east-west road.
  void Paint(float x,float z,float width,float depth,int color,float raise=0){
   Vector3 P(float a,float c)=>new(a,b.Ground(land,a,c)+.057f+raise,c);
   float l=x-width/2,h=x+width/2,f=z-depth/2,t=z+depth/2;
   b.Face(P(l,f),P(l,t),P(h,t),P(h,f),color);
  }
  void Approach(float x,float width,float start,int color){
   // Cross street follows a curve. Tuck each edge under the shoulder.
   Vector3 Edge(float a,float t){
    float z=Lerp(start,b.root.position.z-CrossZ(b.root.position.x-a)+3.9f,t);
    return new(a,b.Ground(land,a,z)+.057f,z);
   }
   float l=x-width/2,h=x+width/2;
   for(int i=0;i<5;i++){
    float a=i*.2f,c=(i+1)*.2f;
    b.Face(Edge(l,c),Edge(l,a),Edge(h,a),Edge(h,c),color);
   }
  }
  if(school){
   Approach(13,2.6f,-10,cement);
   for(int i=0;i<6;i++)Paint(0,-10.4f-i*1.8f,23,1.8f,0x956548);
   for(int i=-1;i<=1;i++){
    Paint(9*i,-14.9f,.105f,8.1f,cream,.026f);
    if(i==0)continue;
    Paint(0,-14.9f+4*i,18,.1f,cream,.026f);
    Paint(3*i,-14.9f,.1f,8,cream,.026f);
    b.Pole(new(0,b.Ground(land,0,-14.9f+4.5f*i),-14.9f+4.5f*i),new(0,2.14f,-14.9f+4.5f*i),.055f,.049f,iron,6,true);
   }
   for(int i=0;i<4;i++){
    float x=13+i*2.05f;
    b.Box(new(x,7.52f,1),new(1.95f,.1f,4.1f),0x324c59,false,0,-16);
    S(x,7.48f,2.92f,.085f,1.17f,.1f,iron,false);
   }
  }else{
   for(int i=0;i<6;i++)Paint(0,-10.7f-i*2,34,2,0x555555);
   for(int i=-1;i<=1;i+=2){
    Approach(i*14,6,-20.7f,0x555555);
    for(int j=0;j<6;j++)Paint(i*(2+j*1.34f),-12,.61f,4.62f,0xe0dac4,.03f);
    for(int j=0;j<5;j++)Paint(i*(2+j*2.44f),-17.6f,.11f,5.1f,0xd9b974,.03f);
    S(i*8.6f,1.5f,-9.75f,.13f,3.74f,.14f,iron);
    S(i*8.6f,2.84f,-9.75f,2.95f,.82f,.119f,accent);
    S(i*8.6f,2.84f,-9.84f,.52f,.14f,.06f,cream,false);
    S(i*8.6f,2.84f,-9.84f,.14f,.52f,.06f,cream,false);
   }
  }
  if(!school)S(-5.6f,11.98f,-2.4f,.22f,3.28f,2,cream);
  for(int side=-1;side<=1;side+=2){
   int levels=school?2:side<0?3:4;
   const float start=5.7f,bay=7.2f;
   float center=side*(start+bay*1.5f);
   for(int unit=0;unit<3;unit++){
    float x=side*(start+bay*(unit+.5f));
    // The two school returns enclose a play court. The hospital has a deep casualty wing.
    float front=unit==2?(school?-16:side<0?-11:-5.1f):-5.1f;
    float depth=5.2f-front,z=front+depth/2;
    S(x,-1,z,bay,2,depth,cement);
    for(int level=0;level<levels;level++){
     float y=level*3.45f;
     S(x,y+3.355f,z,bay,.19f,depth,cement);
     foreach(float end in new[]{front,5.1f}){
      S(x,y+.51f,end,bay,1.02f,.2f,cream);
      S(x,y+2.87f,end,bay,.81f,.2f,cream);
      S(x,y+2.55f,end,bay,.14f,.93f,accent);
      for(int j=-2;j<=2;j++)S(x+j*1.68f,y+1.74f,end,Abs(j)==2?.48f:.1f,1.46f,.19f,accent);
      S(x,y+1.73f,end,6.3f,.069f,.16f,iron,false);
     }
     // Corridor between -3.4 and -1.4. Each room opens off it.
     float boundary=x+side*bay/2;
     if(unit==2)S(boundary,y+1.64f,z,.21f,3.28f,depth,cream);
     else{
      S(boundary,y+1.64f,1.9f,.2f,3.28f,6.6f,cream);
      S(boundary,y+1.64f,-4.25f,.2f,3.28f,1.7f,cream);
     }
     S(x+side*.97f,y+1.64f,-1.32f,5.26f,3.28f,.16f,cream);
     S(x-side*2.64f,y+2.88f,-1.32f,1.94f,.8f,.17f,accent);
     if(front< -6){
      S(x-side*bay/2,y+1.64f,(front-5.1f)/2,.2f,3.28f,-5.1f-front,accent);
      F(x,y+1.56f,front+.17f,4.5f,1.55f,.12f,iron);
      for(float row=front+2;row< -5;row+=1.75f)
       for(int a=-1;a<=1;a++)F(x+a*2,y+.42f,row,1.39f,.84f,.62f,wood,true);
     }
     if(school){
      F(x+side,y+1.65f,-1.21f,3.74f,1.42f,.055f,0x284033);
      for(int i=-1;i<=1;i++)for(int j=0;j<3;j++){
       float dx=x+i*1.99f,dz=.44f+j*1.59f;
       F(dx,y+.75f,dz,1.39f,.085f,.6f,wood,true);
       F(dx,y+.42f,dz+.62f,1.36f,.1f,.4f,accent,true);
       foreach(int a in new[]{-1,1})F(dx+a*.58f,y+.36f,dz+.24f,.064f,.72f,.68f,iron);
      }
     }else for(int j=-1;j<=1;j++){
      float dx=x+2.14f*j;
      F(dx,y+.36f,3.52f,1,.72f,2.3f,iron,true);
      F(dx,y+.79f,3.52f,1.08f,.17f,2.32f,0xe1ded1);
      F(dx,y+.93f,4.26f,.81f,.14f,.39f,cream);
      F(dx,y+.91f,3.12f,1.1f,.09f,1.37f,accent);
      F(dx+.7f,y+1,4.35f,.046f,2,.046f,iron);
      F(dx+.7f,y+1.72f,4.35f,.19f,.32f,.13f,0xa5c5bd);
     }
    }
    S(x,levels*3.45f+.28f,front,bay,.56f,.21f,accent);
    if(unit==2){
     S(x+side*bay/2,levels*3.45f+.28f,z,.21f,.56f,depth,accent);
     for(int n=0;n<4;n++)S(x+side*(bay/2+.09f),levels*1.725f,front+1.17f+n*(depth-2.34f)/3,.34f,levels*3.45f,.43f,cream);
    }
   }
   if(school){
    for(int j=0;j<5;j++)S(side*(7+j*3),1.35f,-7.7f,.23f,2.7f,.23f,accent);
    S(side*13,2.72f,-6.41f,14.4f,.18f,2.9f,cream);
   }else{
    for(int j=-1;j<=1;j++){
     S(center+j*4,levels*3.45f+.77f,.5f,3,1.54f,2.3f,iron);
     for(int l=0;l<5;l++)S(center+j*4,levels*3.45f+.34f+l*.21f,-.67f,2.62f,.073f,.1f,cement,false);
    }
   }
  }
 }
}
