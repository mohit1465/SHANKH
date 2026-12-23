import requests,concurrent.futures,struct,json
from pathlib import Path
names=['animated-characters-retro/zombie-male-a','animated-characters-retro/zombie-female-a','animated-characters-survivors/zombie-a','animated-characters-survivors/zombie-c']+['q-animated-characters/'+n for n in 'zombie-female zombie-male chef-male doctor-male-old worker-male suit-male soldier-male cowboy-male casual-male doctor-male-young'.split()]+['animated-characters-survivors/survivor-female-a','animated-characters-survivors/survivor-male-b','q-animated-characters/worker-female','q-animated-characters/soldier-female','q-animated-characters/casual3-female','q-animated-characters/old-classy-female','q-animated-characters/suit-female','q-animated-characters/chef-female','q-animated-characters/blue-soldier-male']
names.extend(['q-animals-2/wolf','q-animals-2/dog','q-animals/red-fox','q-animals-2/cat'])
def fetch(i):
 n=names[i]
 p=Path('Builds/Work')/(str(200+i)+'.glb')
 if not p.exists():
  a=requests.get('https://models.codelove.in/library/'+n+'.glb',timeout=18)
  if a.content[:4]!=b'glTF':print(n,a.status_code);return
  p.write_bytes(a.content)
 s=p.read_bytes()
 d=json.loads(s[20:20+struct.unpack_from('<I',s,12)[0]])
 print(i,n,len(d['nodes']),[a['name'] for a in d.get('animations',[])][:3],len(d.get('skins',[])),len(d.get('images',[])))
if __name__=='__main__':
 with concurrent.futures.ThreadPoolExecutor(6) as pool:list(pool.map(fetch,[*range(4,14),*range(16,27)]))
