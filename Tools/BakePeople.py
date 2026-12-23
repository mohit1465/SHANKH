from RangeMesh import *
from SourceRange import names
dest=Path('Assets/Range/Resources/Subjects')
ids=[*range(204,214),*range(216,223)]
for id in ids:
 if id<206:continue
 sockets=[]
 g=GL('Builds/Work/%s.gltf'%id)
 a=next(a for a in g.d['animations'] if a['name'].endswith('|Walk'))
 def pose(f):
  keys={}
  for c in a['channels']:
   sm=a['samplers'][c['sampler']]
   keys.setdefault(c['target']['node'],{})[c['target']['path']]=g.a(sm['output'])[f]
  def walk(j,parent):
   n=g.nodes[j];o=keys.get(j,{})
   if 'matrix' in n:m=np.reshape(n['matrix'],(4,4)).T
   else:
    m=np.eye(4)
    m[:3,:3]=Rotation.from_quat(o.get('rotation',n.get('rotation',[0,0,0,1]))).as_matrix()@np.diag(n.get('scale',[1]*3))
    m[:3,3]=o.get('translation',n.get('translation',[0]*3))
   # Keep the neck pivot, scale the head in bone space before skinning all poses.
   name=n.get("name","")
   if name=="Head":m[:3,:3]*=.48
   if name.startswith("Fist") or name.startswith("Foot"):m[:3,:3]*=.76
   if name.startswith("UpperLeg"):m[:3,:3]*=1.08
   w=parent@m

   g.W[j]=w
   for child in n.get('children',[]):walk(child,w)
  walk(0,np.eye(4))
  parts=[(k,p*[-1,1,1],n*[-1,1,1],u,t) for k,p,n,u,t in g.meshes()]
  sockets.append(g.W[torso]@np.linalg.inv(rest))
  return parts
 torso=next(j for j,node in enumerate(g.nodes) if node.get("name")=="Torso")
 rest=g.W[torso].copy()
 frames=[pose(f) for f in range(0,30,3)]
 parts=frames[0];v=np.vstack([p for k,p,*_ in parts]);scale=1.82/np.ptp(v[:,1])
 assert 2.1<np.ptp(v[:,1])<4.5
 with (dest/f'{id+100}.bytes').open('wb') as file:
  def emit(arr):assert np.isfinite(arr).all();np.asarray(arr,'<f4').tofile(file)
  def ints(*args):np.array(args,'<i4').tofile(file)
  ints(len(parts),len(frames));emit(1.18+.055*(id%6))
  for fi,parts in enumerate(frames):
   for k,p,n,u,t in parts:
    pos=(p-[0,v[:,1].min(),0])*scale
    if fi:emit(np.column_stack((pos,n)));continue
    mat=g.d['materials'][k] if k!=999 else {'name':'Horn'};color=mat['pbrMetallicRoughness']['baseColorFactor'][:3] if k!=999 else [.245,.062,.025]
    if mat['name']=='Skin':color=[.34,.167,.095]
    if mat['name']=='Face':color=[.022,.014,.012]
    ints(k, -2 if mat['name'] in ['Clothes','Main','Shirt','DarkGreen','Grey','Shirt1','Top'] else -3 if mat['name']=='Pants' else -1,len(p),t.size);emit(color)
    emit(np.column_stack((pos,n,u)));ints(*t.flatten())
  # Track a pack frame in the same local coordinates as the walk samples.
  mirror=np.diag([-1,1,1])
  ref=np.vstack([p for k,p,*_ in GL('Builds/Work/%s.gltf'%id).meshes()])
  anchor=np.array([0,ref[:,1].min()+1.26/scale,-.137/scale])
  for m in sockets:
   emit((mirror@(m[:3,:3]@anchor+m[:3,3])-[0,v[:,1].min(),0])*scale)
   emit(Rotation.from_matrix(mirror@m[:3,:3]@mirror).as_quat())
  print(id,names[id-200],len(v))

