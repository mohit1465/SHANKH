import bpy,struct,os,math
from mathutils import Matrix
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=os.path.abspath('Tools/ScoutSource.glb'))
a=bpy.data.objects['Object_5'];a.animation_data.use_nla=False
bones=list(a.data.bones);names=[b.name for b in bones]
path='Assets/Range/Resources/'
im=bpy.data.images[0];im.filepath_raw=os.path.abspath(path+'ScoutPaint.png');im.file_format='PNG';im.save()
f=open(path+'Scout.bytes','wb')
def put(fmt,*v): f.write(struct.pack('<'+fmt,*v))
C=Matrix.Diagonal((-1,1,1,1))@a.matrix_world
put('i',len(bones))
parents=[]
for b in bones:
 p=names.index(b.parent.name) if b.parent else -1;parents.append(p)
 put('B',len(b.name));f.write(b.name.encode());put('i3f',p,*(C@b.head_local))
objs=[bpy.data.objects['Object_'+str(n)] for n in [48,52,56,58]]
put('i',sum(len(o.data.polygons) for o in objs)*3)
for o in objs:
 m=o.data;m.calc_loop_triangles()
 assert len(m.loop_triangles)==len(m.polygons)
 for tri in m.loop_triangles:
  for j in reversed(tri.loops):
   v=m.vertices[m.loops[j].vertex_index]
   pos=Matrix.Diagonal((-1,1,1,1))@o.matrix_world@v.co
   g=sorted([(q.weight,names.index(o.vertex_groups[q.group].name)) for q in v.groups],reverse=True)[:4]
   total=sum(x for x,y in g);assert total>0
   put('5f',*pos,*m.uv_layers.active.data[j].uv)
   for weight,index in g+[(0,0)]*(4-len(g)):put('if',index,weight/total)
for key in ['idle','walk','run','air']:
 act=next(x for x in bpy.data.actions if '|'+key in x.name);a.animation_data.action=act
 duration=act.frame_range[1];n=math.ceil(duration)
 put('if',n+1,duration/24)
 for i in range(n+1):
  frame=duration*i/n;bpy.context.scene.frame_set(int(frame),subframe=frame-int(frame))
  matrices=[]
  for b,p in zip(bones,parents):
   pose=Matrix.Rotation(-math.pi/2,4,"X")@C@a.pose.bones[b.name].matrix
   M=pose@(C@b.matrix_local).inverted()@Matrix.Translation(C@b.head_local)
   matrices.append(M)
   rel=matrices[p].inverted()@M if p>=0 else M
   q=rel.to_quaternion()
   put('7f',*rel.translation,q.x,q.y,q.z,q.w)
  if i==0:print(key,matrices[0].translation[:],matrices[5].translation[:])
f.close()


