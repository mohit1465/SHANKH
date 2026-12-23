from RangeMesh import *
from scipy.spatial.transform import Slerp
dest=Path('Assets/Range/Resources/Subjects')
def motion(g):
 a=g.d['animations'][-1]
 end=max(g.a(x['input']).max() for x in a['samplers'])
 times=np.linspace(0,end,min(66,round(end*13)),endpoint=False)
 frames=[]
 for f in times:
  transforms={}
  for ch in a['channels']:
   j=ch['target']['node'];k=ch['target']['path'];s=a['samplers'][ch['sampler']]
   x=g.a(s['input']).flatten();y=g.a(s['output'])
   if len(x)==1:v=y[0]
   elif k=='rotation':v=Slerp(x,Rotation.from_quat(y))(np.clip(f,min(x),max(x))).as_quat()
   else:v=[np.interp(f,x,u) for u in y.T]
   transforms.setdefault(j,{})[k]=v
  w=g.W.copy()
  def walk(i,parent):
   n=g.nodes[i];o=transforms.get(i,{})
   if 'matrix' in n:m=np.array(n['matrix']).reshape(4,4).T
   else:
    m=np.eye(4)
    m[:3,:3]=Rotation.from_quat(o.get('rotation',n.get('rotation',[0,0,0,1]))).as_matrix()@np.diag(o.get('scale',n.get('scale',[1]*3)))
    m[:3,3]=o.get('translation',n.get('translation',[0]*3))
   w[i]=parent@m
   for j in n.get('children',[]):walk(j,w[i])
  for i in g.d['scenes'][0]['nodes']:walk(i,np.eye(4))
  frames.append(w)
 return end, np.array(frames)

for num in range(223,227):
 g=GL('Builds/Work/%s.gltf'%num)
 duration,poses=motion(g)
 mat=np.diag([1,1,-1]) if num==225 else np.eye(3)[:,[2,1,0]]
 def frame(w):
  g.W=w
  return [(k,p@mat,n@mat,t) for k,p,n,u,t in g.meshes()]
 parts=frame(poses[0]);points=np.vstack([p for k,p,n,t in parts])
 center=(points.max(0)+points.min(0))/2;center[1]=points.min(0)[1]
 scale=[1.12,.93,.74,.64][num-223]/np.ptp(points[:,1])
 print(num,len(poses),duration,len(parts),np.ptp(points,axis=0)*scale)
 with (dest/f'{num}.bytes').open('wb') as f:
  def ints(*a):np.asarray(a,'<i4').tofile(f)
  def emit(a):assert np.isfinite(a).all();np.asarray(a,'<f4').tofile(f)
  ints(len(parts),len(poses));emit(duration)
  for i,w in enumerate(poses):
   for k,p,n,t in frame(w):
    if i==0:
     ints(k,-1,len(p),t.size)
     col=g.d['materials'][k].get('pbrMetallicRoughness',{}).get('baseColorFactor',[.4]*3)[:3]
     emit(np.array(col)*[.75,.56,.4] if k else [[.065,.086,.081],[.22,.119,.058],[.38,.10,.034],[.16,.188,.126]][num-223])
     emit(np.column_stack(((p-center)*scale,n,np.zeros((len(p),2)))))
     t.astype('<i4').tofile(f)
    else:emit(np.column_stack(((p-center)*scale,n)))
