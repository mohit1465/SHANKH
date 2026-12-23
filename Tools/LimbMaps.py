from RangeMesh import *
dest=Path('Assets/Range/Resources/Subjects')
for id in [*range(204,214),*range(216,223)]:
 g=GL('Builds/Work/%s.gltf'%id)
 regions=[]
 for node in g.nodes:
  if 'mesh' not in node:continue
  names=[g.nodes[j]['name'] for j in g.d['skins'][node['skin']]['joints']]
  def index(b):
   if b in ['Head','Neck']:return 1
   r=int(b.endswith('.R'))
   if 'LowerArm' in b or 'Fist' in b:return 2+r
   if 'LowerLeg' in b or 'Foot' in b:return 4+r
   return 0
  for part in g.d['meshes'][node['mesh']]['primitives']:
   a=part['attributes']
   joints=g.a(a['JOINTS_0']);weights=g.a(a['WEIGHTS_0'])
   regions.extend(index(names[j]) for j in joints[np.arange(len(joints)),np.argmax(weights,1)])
 with (dest/f'{id}.bytes').open('rb') as f:
  cnt=struct.unpack('<i',f.read(4))[0];f.read(8);n=0
  for j in range(cnt):
   k,tex,c,l=struct.unpack('<4i',f.read(16));f.seek(12+32*c+4*l,1)
   if k==999:regions.extend([0]*c)
   n+=c
 assert len(regions)==n and set(regions)==set(range(6))
 (dest/f'{id}_zones.bytes').write_bytes(bytes(regions))
