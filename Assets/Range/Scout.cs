using UnityEngine;
using System.IO;
using static UnityEngine.Mathf;
public partial class Frontier{
 Transform[] joints;
 Transform joint(string prefix)=>System.Array.Find(joints,t=>t.name.StartsWith(prefix,System.StringComparison.Ordinal));
 SkinnedMeshRenderer body;
 class Clip{public int count;public float duration;public Vector3[,] p;public Quaternion[,] q;}
 Clip[] moves=new Clip[4];
 void Scout(){
  using var r=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Scout").bytes));
  Vector3 V()=>new(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
  int n=r.ReadInt32();joints=new Transform[n];var binds=new Matrix4x4[n];
  for(int i=0;i<n;i++){
   var t=joints[i]=new GameObject(r.ReadString()).transform;int parent=r.ReadInt32();
   t.SetParent(parent<0?hero:joints[parent],false);var rest=V();t.position=hero.TransformPoint(rest);binds[i]=Matrix4x4.Translate(-rest);
  }
  int count=r.ReadInt32();var verts=new Vector3[count];var uv=new Vector2[count];var weights=new BoneWeight[count];var idx=new int[count];
  for(int i=0;i<count;i++){
   verts[i]=V();uv[i]=new(r.ReadSingle(),r.ReadSingle());idx[i]=i;
   weights[i]=new BoneWeight{boneIndex0=r.ReadInt32(),weight0=r.ReadSingle(),boneIndex1=r.ReadInt32(),weight1=r.ReadSingle(),boneIndex2=r.ReadInt32(),weight2=r.ReadSingle(),boneIndex3=r.ReadInt32(),weight3=r.ReadSingle()};
  }
  var mesh=new Mesh{name="Scout",vertices=verts,triangles=idx,uv=uv,bindposes=binds,boneWeights=weights};mesh.RecalculateNormals();
  body=hero.gameObject.AddComponent<SkinnedMeshRenderer>();body.sharedMesh=mesh;body.bones=joints;body.rootBone=joints[0];body.localBounds=new Bounds(Vector3.up,Vector3.one*3);
  body.sharedMaterial=new Material(Shader.Find("Universal Render Pipeline/Lit")){mainTexture=Resources.Load<Texture2D>("ScoutPaint")};body.sharedMaterial.SetFloat("_Smoothness",.15f);
  for(int i=0;i<4;i++){
   var c=moves[i]=new Clip{count=r.ReadInt32(),duration=r.ReadSingle()};
   c.p=new Vector3[c.count,n];c.q=new Quaternion[c.count,n];
   for(int f=0;f<c.count;f++)for(int j=0;j<n;j++){c.p[f,j]=V();c.q[f,j]=new(r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle());}
  }
  chest=joint("chest_");
  for(int s=0;s<2;s++){
   var tag=s==0?"L_":"R_";arms[s]=joint("up_arm_"+tag);elbows[s]=joint("low_arm_"+tag);hands[s]=joint("hand_"+tag);
  }
 }
 Transform chest;Transform[] arms=new Transform[2],elbows=new Transform[2],hands=new Transform[2];
 float phase,pace,flight;
 void Pose(float dt,float speed,bool reverse){
  pace=MoveTowards(pace,speed,dt*14);flight=ride!=null?0:MoveTowards(flight,feet.isGrounded?0:1,dt*8);
  float mix=InverseLerp(2,5.6f,pace);
  phase=Repeat(phase+dt*Clamp(pace/Lerp(2.25f,5.7f,mix),.32f,1.22f)*(reverse?-1:1)*Lerp(1/moves[1].duration,1/moves[2].duration,mix),1);
  for(int i=0;i<joints.Length;i++){
   Vector3 p=default;Quaternion q=Quaternion.identity;
   void Mix(int index,float time,float weight){
    if(weight<=0)return;
    var c=moves[index];float f=time*(c.count-1);int a=Min((int)f,c.count-2);
    p=Vector3.Lerp(p,Vector3.Lerp(c.p[a,i],c.p[a+1,i],f-a),weight);
    q=Quaternion.Slerp(q,Quaternion.Slerp(c.q[a,i],c.q[a+1,i],f-a),weight);
   }
   Mix(0,Repeat(Time.time/moves[0].duration,1),1);Mix(1,phase,Clamp01(pace/2));Mix(2,phase,mix);Mix(3,Clamp01(.48f-.03f*vy),flight);
   joints[i].SetLocalPositionAndRotation(p,q);
  }
 }
 void Reach(int s,Vector3 target,Quaternion rotation){
  Solve(arms[s],elbows[s],hands[s],target,hero.right*(s==0?-.65f:.65f)-Vector3.up);
  hands[s].rotation=rotation*Quaternion.Euler(0,s==0?90:-90,0);
 }
}
