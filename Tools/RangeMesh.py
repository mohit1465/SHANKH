import sys,os,json,struct,pathlib,io
import numpy as np
from scipy.spatial.transform import Rotation
from pathlib import Path
class GL:
 def __init__(self,n):
  self.path=Path(n)
  if self.path.is_dir(): self.path=next(self.path.glob('scene.gl*'))
  if self.path.suffix=='.glb':
   f=open(self.path,'rb');size=struct.unpack('<5I',f.read(20))[3]; d=json.loads(f.read(size));f.read(8);self.bin=f.read()
  else:
   d=json.loads(self.path.read_text());self.bin=(self.path.parent/d['buffers'][0]['uri']).read_bytes()
  self.d=d;self.nodes=d['nodes'];self.W=np.zeros((len(self.nodes),4,4));self.parent={}
  def walk(i,w):
   node=self.nodes[i]
   m=np.eye(4)
   if 'matrix' in node:m=np.reshape(node['matrix'],(4,4)).T
   else:
    m[:3,:3]=Rotation.from_quat(node.get('rotation',[0,0,0,1])).as_matrix()@np.diag(node.get('scale',[1]*3))
    m[:3,3]=node.get('translation',[0,0,0])
   self.W[i]=w@m
   for j in node.get('children',[]):self.parent[j]=i;walk(j,self.W[i])
  for i in d['scenes'][d.get('scene',0)]['nodes']:walk(i,np.eye(4))
 def raw(self,i):
  v=self.d['bufferViews'][i];s=v.get('byteOffset',0);return self.bin[s:s+v['byteLength']]
 def a(self,i):
  a=self.d['accessors'][i];v=self.d['bufferViews'][a['bufferView']]
  dtype=np.dtype({5126:'<f4',5125:'<u4',5123:'<u2',5121:'u1',5122:'<i2',5120:'i1'}[a['componentType']])
  k=dict(SCALAR=1,VEC2=2,VEC3=3,VEC4=4,MAT4=16)[a['type']]
  data=np.ndarray((a['count'],k),dtype,self.bin,v.get('byteOffset',0)+a.get('byteOffset',0),strides=(v.get('byteStride',k*dtype.itemsize),dtype.itemsize))
  return data/np.iinfo(dtype).max if a.get('normalized') else data
 def meshes(self):
  for i,node in enumerate(self.nodes):
   if 'mesh' not in node:continue
   for part in self.d['meshes'][node['mesh']]['primitives']:
    a=part['attributes'];p=self.a(a['POSITION']);w=self.W[i]
    if 'skin' in node:
     skin=self.d['skins'][node['skin']]
     ib=self.a(skin['inverseBindMatrices']).reshape(-1,4,4).transpose(0,2,1)
     matrices=self.W[skin['joints']]@ib
     m=np.einsum('ij,ijkl->ikl',self.a(a['WEIGHTS_0']),matrices[self.a(a['JOINTS_0'])])
     p=np.einsum('ijk,ik->ij',m[:,:3,:3],p)+m[:,:3,3]
     n=np.einsum('ijk,ik->ij',m[:,:3,:3],self.a(a['NORMAL']))
    else:
     p=p@w[:3,:3].T+w[:3,3]
     n=self.a(a['NORMAL'])@np.linalg.inv(w[:3,:3]) if 'NORMAL' in a else np.zeros_like(p)
    uv=self.a(a['TEXCOORD_0']) if 'TEXCOORD_0' in a else np.zeros((len(p),2))
    idx=self.a(part['indices']).reshape(-1,3) if 'indices' in part else np.arange(len(p)).reshape(-1,3)
    if np.linalg.det(w[:3,:3])>=0:idx=idx[:,::-1]
    yield part.get('material',0),p,n/np.maximum(1e-8,np.linalg.norm(n,axis=1)[:,None]),uv,idx
