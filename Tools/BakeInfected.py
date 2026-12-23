from RangeMesh import *
from SourceRange import names
dest=Path('Assets/Range/Resources/Subjects')
ids=[*range(204,214),*range(216,223)]
for id in ids:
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
   w=parent@m
   name=n.get('name','');sw=np.sin(f*np.pi/15+id)
   angle=None
   if name=='Torso':angle=(10+id%5*3,sw*5,sw*6)
   if name=='Neck':angle=(-15+sw*9,0,(-1)**id*(id%6)*4)
   if name.startswith('UpperArm'):angle=(-34-(id*(3 if name.endswith('L') else 7))%51+sw*12,0,0)
   if angle:w[:3,:3]=Rotation.from_euler('xyz',angle,degrees=True).as_matrix()@w[:3,:3]
   g.W[j]=w
   for child in n.get('children',[]):walk(child,w)
  walk(0,np.eye(4))
  parts=[(k,p*[-1,1,1],n*[-1,1,1],u,t) for k,p,n,u,t in g.meshes()]
  # Calcified growth travels with the infected shoulder, including the walk and lurch.
  if id>205:
   j=next(j for j,node in enumerate(g.nodes) if node.get('name')=='Torso')
   delta=g.W[j]@np.linalg.inv(rest)
   side=(-1)**id;vertices=[]
   for b in range(3+id%5):
    center=np.array([side*(.19+b*.032),1.88+.033*np.cos(b),.125*np.sin(b*1.7)])
    tip=center+[side*(.11+.016*b),.21+.22*np.sin(id+b)**2,-.14]
    ring=[center+.094*np.array([np.sin(a),-.53*side*np.sin(a),np.cos(a)]) for a in np.arange(6)*np.pi*.4]
    for x,y in zip(ring,ring[1:]):vertices.extend([x,y,tip])
   pos=(np.array(vertices)@delta[:3,:3].T+delta[:3,3])*[-1,1,1]
   n=np.cross(pos[1::3]-pos[::3],pos[2::3]-pos[::3])
   n=n/np.linalg.norm(n,axis=1)[:,None]
   parts.append((999,pos,n.repeat(3,axis=0),np.zeros((len(pos),2)),np.arange(len(pos)).reshape(-1,3)))
  return parts
 rest=g.W[next(j for j,node in enumerate(g.nodes) if node.get("name")=="Torso")].copy()
 frames=[pose(f) for f in range(0,30,2)]
 parts=frames[0];v=np.vstack([p for k,p,*_ in parts]);scale=1.82/np.ptp(v[:,1])
 assert 2.1<np.ptp(v[:,1])<4.5
 with (dest/f'{id}.bytes').open('wb') as file:
  def emit(arr):assert np.isfinite(arr).all();np.asarray(arr,'<f4').tofile(file)
  def ints(*args):np.array(args,'<i4').tofile(file)
  ints(len(parts),len(frames));emit(1.18+.055*(id%6))
  for fi,parts in enumerate(frames):
   for k,p,n,u,t in parts:
    pos=(p-[0,v[:,1].min(),0])*scale
    if fi:emit(np.column_stack((pos,n)));continue
    mat=g.d['materials'][k] if k!=999 else {'name':'Horn'};color=mat['pbrMetallicRoughness']['baseColorFactor'][:3] if k!=999 else [.245,.062,.025]
    if mat['name']=='Skin':color=[.12,.159,.086] if id%2 else [.18,.142,.117]
    if mat['name']=='Face':color=[1,.51,.09]
    ints(k,-1,len(p),t.size);emit(color)
    emit(np.column_stack((pos,n,u)));ints(*t.flatten())
  print(id,names[id-200],len(v))

