"""Dry, short transients with independent noise tails. No feedback delay."""
from pathlib import Path
import numpy as np
from scipy.signal import butter,sosfilt
from scipy.io.wavfile import write
sr=44100
rng=np.random.default_rng(9287)
def time(s):return np.arange(int(s*sr))/sr
def emit(name,x,loop=False):
 x=x-np.mean(x)
 if loop:
  n=sr//5
  u=np.sin(np.linspace(0,np.pi/2,n))**2
  x[-n:]=x[-n:]*(1-u)+x[:n]*u
  x=x[n:]
 else:
  x[-880:]*=np.linspace(1,0,880)
  x[:22]*=np.linspace(0,1,22)
 assert np.isfinite(x).all()
 write(Path('Assets/Range/Resources')/('Range_'+name+'.wav'),sr,(x/np.max(abs(x))*27500).astype('int16'))
def band(t,lo,hi):
 x=sosfilt(butter(3,[lo,hi],fs=sr,btype='bandpass',output='sos'),rng.normal(size=len(t)))
 return x/x.std()
def env(t,d,dec,att=.001):
 u=np.maximum(0,t-d)
 return (1-np.exp(-u/att))*np.exp(-u/dec)
t=time(.92)
for name,f,dec in [('short',174,.048),('carbine',121,.069),('heavy',86,.116),('scatter',99,.092)]:
 for take in range(3):
  x=0
  for d in ([0,.009,.022] if name=='scatter' else [0]):
   x+=band(t,1550,9800)*env(t,d,.011)*.53+band(t,260,1370)*env(t,d,dec*.6)*.68
   x+=band(t,f*.45,f*1.7)*env(t,d,dec)*1.21
  x+=band(t,112,750)*env(t,.019,.147,.021)*.18
  emit(name+('' if take==0 else str(take)),np.tanh(.98*x))
x=band(t,43,310)*env(t,0,.126)*2
for d in [0,.021,.082,.13,.254,.38]:
 x+=band(t,410,4600)*env(t,d,.038)*.81
emit('crumple',np.tanh(x*.78))
emit('swing',band(t,150,1080)*np.exp(-((t-.124)/.053)**2))
emit('strike',(band(t,51,290)+band(t,920,3700)*.29)*env(t,0,.058))
for name,d in [('catch',.047),('clunk',.098),('bolt',.164)]:
 x=band(t,850,6800)*env(t,0,.013)+band(t,174,850)*env(t,d,.023)*1.7
 x+=band(t,530,2300)*env(t,d*.4,d*.31,.006)*.41
 emit(name,x[:sr//3])
for i in range(4):
 x=band(t,58,245)*env(t,0,.048,.004)+band(t,300,1560)*env(t,.041,.047)*.39
 x+=band(t,1100,4800)*env(t,.06,.049,.021)*.31
 emit('step'+str(i),x[:sr//3])
t=time(4.2)
# Four uneven pressure pulses per repeating two-revolution cycle.
phase=np.cumsum(26.5+.31*np.sin(t*7)+.16*band(t,1,5))/sr
u=phase%1
p=np.exp(-u*9)*(1+.09*np.sin(phase*1.57)+.05*band(t,3,14))
x=sosfilt(butter(2,[41,335],fs=sr,btype='bandpass',output='sos'),p)
x+=band(t,49,172)*.032+band(t,190,820)*p*.053+band(t,550,1810)*.003
emit('motor',np.tanh(x*4),True)
emit('skid',band(t,210,1200)*.54+band(t,1200,4100)*.28,True)
freq=697-224*np.cos(np.pi*t)
theta=np.cumsum(freq)*2*np.pi/sr
emit('siren',np.sin(theta)+.18*np.sin(2*theta)+.062*np.sin(3*theta),True)
t=time(8.2)
x=.25*band(t,210,1350)+.33*band(t,1350,5600)+.16*band(t,65,400)
for d in rng.uniform(0,8.2,960):
 start=int(d*sr)
 end=min(len(t),start+900)
 r=t[start:end]-d
 x[start:end]+=rng.uniform(.14,.75)*np.sin(r*2*np.pi*rng.uniform(850,5100))*env(r,0,.003)
emit('showers',x,True)

t=time(.65)
emit('horn',env(t,0,1.38,.017)*np.minimum(1,(.65-t)*8)*sum(np.sin(2*np.pi*f*t)*k for f,k in [(341,1),(428,.85),(682,.3),(856,.23)]))
emit('blow',np.tanh(band(t,62,319)*env(t,0,.084)+band(t,530,3900)*env(t,.02,.113)*.48))
emit('rattle',sum(band(t,400,2130)*env(t,d,.028) for d in [0,.07,.116,.166]))
