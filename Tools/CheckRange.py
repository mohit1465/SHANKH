"""Offline asset and geometry checks. Does not launch Unity."""
from pathlib import Path
import re, math, struct
import numpy as np
base=Path('Assets/Range')
def source(name):return (base/(name+'.cs')).read_text(encoding='utf-8-sig')
def indices(name,pattern):return list(map(int,re.search(pattern,source(name))[1].split(',')))
ids=indices('Containment',r'strains=\{([^}]+)')
assert len(set(ids))==len(ids)==20
people=[*range(306,314),*range(316,323)]
for i in ids+list(range(223,227))+people:
 with (base/f'Resources/Subjects/{i}.bytes').open('rb') as f:
  parts,frames,t=struct.unpack('<iif',f.read(12));n=0
  assert parts>0 and frames>=2 and t>0
  outfit=0;triangles=[]
  for j in range(parts):
   k,tex,c,count=struct.unpack('<4i',f.read(16))
   if tex==-2:outfit+=c
   assert tex<0 or any((base/'Resources/Subjects').glob(f'{i}_{tex}.*'))
   f.read(12);v=np.fromfile(f,'<f4',c*8).reshape(c,8)
   ix=np.fromfile(f,'<i4',count);triangles.append(ix+n);assert count%3==0 and 0<=ix.min()<=ix.max()<c and np.isfinite(v).all();n+=c
  a=np.fromfile(f,'<f4',(frames-1)*n*6).reshape(frames-1,n,6)
  if i in people:
   assert outfit>0
   sockets=np.fromfile(f,'<f4',frames*7).reshape(frames,7)
   assert np.isfinite(sockets).all() and np.allclose(np.linalg.norm(sockets[:,3:],axis=1),1)
   assert np.all((sockets[:,1]>.96)&(sockets[:,1]<1.32))
  if 204<=i<=222:
   zones=np.fromfile(base/f'Resources/Subjects/{i}_zones.bytes','u1')
   assert len(zones)==n and set(zones)==set(range(6))
   faces=zones[np.concatenate(triangles).reshape(-1,3)]
   detached=np.vstack([np.sum(faces==region,axis=1)>=2 for region in [2,3,4,5]])
   assert np.max(detached.sum(axis=0))==1 and np.min(detached.sum(axis=1))>8
   assert not np.any(detached[:,np.all(faces==0,axis=1)])
  assert not f.read()
  assert np.isfinite(a).all() and np.abs(a[:,:,:3]).max()<4 and np.ptp(a[:,:,1],axis=0).max()>.01
fleet=indices('MotorPool',r'int code=new\[\]\{([^}]+)')
assert sorted(fleet)==list(range(-13,15))
cars=re.search(r'coachwork="([^"]+)"',source('FleetModels'))[1].split()
seats=0
for code in fleet:
 if code<0:
  seats+=[2,2,2,14,10,2,4,2,4,6,2,4,2][-code-1]
  continue
 with (base/f'Resources/Fleet/{cars[code]}.bytes').open('rb') as f:
  front,step,l,w,h,rows=struct.unpack('<5fi',f.read(24))
  assert l>w>.8 and 1<=rows<=3
  handles=[(s*w,front-step*(j+.5)) for j in range(rows) for s in (1,-1)]+[(0,l),(0,-l)]
  for idx,(x,z) in enumerate(handles):
   at=(x+math.copysign(.76,x),z) if x else (0,z+math.copysign(.76,z))
   ds=[math.dist(at,q) for q in handles]
   assert min(ds)<2.2 and ds.index(min(ds))==idx
  for j in range(7+2*rows):
   n=struct.unpack('<i',f.read(4))[0]
   v=np.fromfile(f,'<f4',5*n).reshape(-1,5)
   assert len(v)==n and n>0 and n%3==0 and np.isfinite(v).all()
   if 1<=j<=4:
    assert np.isclose(np.ptp(v[:,1]),np.ptp(v[:,2]),atol=1e-5), j
   if j==5:
    # Bonnet must have upward-facing support and no windshield samples.
    a=v.reshape(-1,3,5)
    normals=np.cross(a[:,1,:3]-a[:,0,:3],a[:,2,:3]-a[:,0,:3])
    assert normals[:,1].clip(0).sum()>.08
    uv=a[:,:,3:].mean(1)
    assert not np.any((uv[:,0]<.125)&(uv[:,1]<.25))
  assert not f.read()
  seats+=rows*2
guns=re.findall(r'new\("(\w+)",\d+,(\.\d+)f,.*?Feed\.(\w+)',source('Armoury'))
assert len(guns)==16
for name,length,feed in guns:
 if feed!='Pistol':
  length=float(length);hold=min(.29,max(.168,length*.49))
  assert .141<hold<.76*length
print('15 resident walk meshes, clothing sections, harness tracks and 17 skin zone maps passed')
assert '20a6c750224a47a7aaf47cda5cee9618' in Path('Assets/Scenes/Frontier.unity').read_text()
print(f'{len(ids)+4} animated subjects; {len(fleet)} fleet entries; {seats} seats calculated; {len(guns)} gun profiles')

import wave
for stem in ['carbine','short','heavy','scatter']:
 takes=[]
 for suffix in ['','1','2']:
  with wave.open(str(base/f'Resources/Range_{stem}{suffix}.wav')) as wav:
   data=np.frombuffer(wav.readframes(wav.getnframes()),'<i2').astype(float)
   assert np.max(abs(data))<32767 and data.std()>200
   takes.append(data)
 assert np.max(abs(np.corrcoef(takes)-np.eye(3)))<.65
for stem in ['siren','showers','skid','motor']+[f'step{i}' for i in range(4)]:
 assert (base/f'Resources/Range_{stem}.wav').is_file()
print('Independent gunshot takes and loop resources checked')
for wav in (base/'Resources').glob('Range_*.wav'):
 with wave.open(str(wav)) as clip:assert clip.getnframes()>100 and clip.getframerate()>=16000
for asset in ('RoadFilm','MonsoonSky','RangeParticles','District','HeatWave','RainGlass','StreetType'):
 shader=(base/f'Resources/{asset}.shader').read_text(encoding='utf-8-sig')
 assert shader.count('{')==shader.count('}') and 'ENDHLSL' in shader
print('Parked bonnet triangles, WAV headers and shader file structure passed')
