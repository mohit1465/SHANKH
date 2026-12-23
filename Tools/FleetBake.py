from pathlib import Path
from zipfile import ZipFile
import numpy as np,struct
src=ZipFile('../Retired-20261220-182546/Builds/ChargeArt/car-kit.zip')
dest=Path('Assets/Range/Resources/Fleet');dest.mkdir(exist_ok=True)
base='Models/OBJ format/'
(dest/'Livery.png').write_bytes(src.read(base+'Textures/colormap.png'))
names='sedan sedan-sports hatchback-sports suv suv-luxury taxi police van truck truck-flat ambulance delivery delivery-flat firetruck garbage-truck'.split()
# Front edge of cabin and number of passenger rows
front=[.36,.37,.42,.51,.54,.39,.41,.68,.5,.72,.93,.93,1.06,1.4,1.04]
rows=[2,1,2,2,2,2,2,3,1,1,1,1,1,1,1]
def split(poly,axis,cut):
 less=[];more=[]
 for a,b in zip(poly[-1:]+poly[:-1],poly):
  x=a[axis]-cut;y=b[axis]-cut
  if x*y<0:
   v=a+(b-a)*(x/(x-y));less.append(v);more.append(v)
  if y<=0:less.append(b)
  if y>=0:more.append(b)
 return less,more
for i,name in enumerate(names):
 vs=[];uv=[];faces=[]
 for line in src.read(base+name+'.obj').decode().splitlines():
  l=line.split()
  if not l:continue
  if l[0]=='g':group=l[1]
  if l[0]=='v':vs.append(list(map(float,l[1:4])))
  if l[0]=='vt':uv.append(list(map(float,l[1:3])))
  if l[0]=='f':
   f=[]
   for ref in l[1:]:
    v,u,*_=map(int,ref.split('/'));f.append(np.array(vs[v-1]+uv[u-1]))
   faces.append((group,f))
 count=rows[i];start=front[i];spacing=.55 if count>1 else .61
 end=start-count*spacing
 scale=np.array([1.54 if i<8 else 1.74,1.52 if i<8 else 1.64,1.79 if i<8 else 1.97,1,1])
 roof=1.1 if i in (1,2) else 1.2 if i<10 else 1.29
 slots=[[] for _ in range(count*2+7)]
 for group,f in faces:
  if group in ['wheel-front-left','wheel-front-right','wheel-back-left','wheel-back-right']:
   slots[1+['wheel-front-left','wheel-front-right','wheel-back-left','wheel-back-right'].index(group)].append(f);continue
  if group.startswith('door'):slots[6].append(f);continue
  if group!='body':slots[0].append(f);continue
  polys=[f]
  # Keep cab roofs, visors and rear walls fixed to the shell.
  hoodHeight=1.01 if i==13 else .837
  rearPlane=[-1.21,-1.07,-.99,-1,-1.14,-1.26,-1.22,-1.21,-1.25,-1.26,-1.44,-1.5,-1.41,-1.57,-1.38][i]
  for axis,cut in [(1,hoodHeight),(2,rearPlane),(1,.395),(1,roof),(1,.655),(0,-.38),(0,.38)]+[(2,start-j*spacing) for j in range(count+1)]:
   tmp=[]
   for p in polys:
    if min(v[axis] for v in p)<cut-1e-6 and max(v[axis] for v in p)>cut+1e-6:tmp.extend(split(p,axis,cut))
    else:tmp.append(p)
   polys=tmp
  for p in polys:
   x,y,z,u,v=np.mean(p,0);slot=0
   # Discard the solid belt-line cap inside the cabin. It slices through the seats and instruments.
   if end<z<start and .67<y<.855 and max(vtx[1] for vtx in p)-min(vtx[1] for vtx in p)<.001 and abs(x)<.38:continue
   if .395<y<roof and end<z<start and abs(x)>.38:slot=7+2*int((start-z)/spacing)+int(x<0)
   elif u<.125 and v<.25 and z>=start:slot=0
   elif .655<y<hoodHeight and z>=start and abs(x)<.38:slot=5
   elif i not in (10,11) and z<end and y>.655 and abs(x)<.38 and y<roof:
    if i in (2,3,4,7,8,9,12,13,14):
     if z<rearPlane:slot=6
    elif y<.845:slot=6
   slots[slot].append(p)
 with open(dest/(name+'.bytes'),'wb') as out:
  def emit(*a):out.write(struct.pack('<'+'f'*len(a),*a))
  emit(start*scale[2],spacing*scale[2],max(abs(z) for x,y,z in vs)*scale[2],scale[0]*.61,roof*scale[1])
  out.write(struct.pack('<i',count))
  if i==12:
   # Low drop gate on the open delivery platform. The original bed has no end panel.
   a,b,c,d=[np.array([x,y,-1.46,.28,.32]) for x,y in [(-.5,.66),(-.5,.93),(.5,.93),(.5,.66)]]
   slots[6].append([a,b,c,d])
  for idx,polys in enumerate(slots):
   a=np.array([p[k] for p in polys for j in range(1,len(p)-1) for k in (0,j,j+1)])
   if not len(a):print(name,'empty',idx);out.write(struct.pack('<i',0));continue
   a*=scale
   if 1<=idx<=4:
    centre=(a[:,2].max()+a[:,2].min())/2
    a[:,2]=centre+(a[:,2]-centre)*np.ptp(a[:,1])/np.ptp(a[:,2])
   out.write(struct.pack('<i',len(a)));a.astype('<f4').tofile(out)
 print(name,[len(p) for p in slots])

