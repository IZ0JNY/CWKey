# radio Icom finta: CI-V su pty, TX vero (tempi Morse), audio con sidetone e un corrispondente che risponde al CQ
import os,time,sys,select,socket,threading,numpy as np
NET=os.environ.get("NET")=='1'   # NET=1: radio in rete (net.py), anche su Windows; se no CI-V su pty e audio da bin/arecord
if not NET: import pty,tty
D=sys.argv[1]; os.makedirs(D,exist_ok=True)
ADDR=int(os.environ.get("ADDR","A4"),16); BK=int(os.environ.get("BKIN","1")); NOTX=os.environ.get("NOTX")=="1"
CW=float(os.environ.get("CALLWPM","22")); CALLS=[c for c in os.environ.get("CALLS","").split(",") if c]
DELAY=float(os.environ.get("DELAY","1.5")); SNR=float(os.environ.get("SNR","15")); SLOW=float(os.environ.get("SLOW","1.03"))
REP=int(os.environ.get("REP","1")); NOISYBAND=os.environ.get("NOISYBAND")=="1"
rng=np.random.default_rng(int(os.environ.get("SEED","1"))); R=48000
M={'A':'.-','B':'-...','C':'-.-.','D':'-..','E':'.','F':'..-.','G':'--.','H':'....','I':'..','J':'.---','K':'-.-','L':'.-..','M':'--','N':'-.','O':'---','P':'.--.','Q':'--.-','R':'.-.','S':'...','T':'-','U':'..-','V':'...-','W':'.--','X':'-..-','Y':'-.--','Z':'--..','0':'-----','1':'.----','2':'..---','3':'...--','4':'....-','5':'.....','6':'-....','7':'--...','8':'---..','9':'----.','/':'-..-.','?':'..--..'}
def key(text,wpm,sl=1.0):
    u=1.2/wpm*sl; seg=[]
    for ch in text:
        if ch==' ': seg.append((0,4*u)); continue
        for e in M.get(ch,'.'): seg+= [(1,(3 if e=='-' else 1)*u),(0,u)]
        seg.append((0,2*u))
    env=np.concatenate([np.full(int(d*R),k,np.float32) for k,d in seg]) if seg else np.zeros(1,np.float32)
    r=int(.005*R); return np.convolve(env,np.ones(r)/r,'same').astype(np.float32)
if NET:
    import net
    m,mo=socket.socketpair(); au,ao=socket.socketpair(); cl=[au]; srv=None
    threading.Thread(target=net.run,args=(mo,ao,D+"/net.log"),daemon=True).start()
    rd=lambda: m.recv(1024)
    wr=m.sendall
else:
    m,s=pty.openpty(); tty.setraw(m); tty.setraw(s); link=D+"/tty"
    if os.path.lexists(link): os.unlink(link)
    os.symlink(os.ttyname(s),link)
    sk=D+"/snd"
    if os.path.exists(sk): os.unlink(sk)
    srv=socket.socket(socket.AF_UNIX); srv.bind(sk); srv.listen(4); srv.setblocking(False); cl=[]
    rd=lambda: os.read(m,1024)
    wr=lambda b: os.write(m,b)
log=open(D+"/radio.log","w",buffering=1); T0=time.time()
def L(*a): log.write(f"{time.time()-T0:7.2f} "+" ".join(map(str,a))+"\n")
freq=int(os.environ.get("FREQ","14025000")); lvl=0x87; wlev=97
def bcd(f,n=5):
    o=[]
    for _ in range(n): d=f%100; f//=100; o.append(((d//10)<<4)|d%10)
    return bytes(o)
def unb(b): return sum(((x>>4)*10+(x&15))*100**i for i,x in enumerate(b))
def send(c,d=b''): wr(bytes([0xFE,0xFE,0xE0,ADDR,c])+d+b'\xFD')
def lv(v): return bytes([v//100,((v%100//10)<<4)|v%10])
tx=np.zeros(0,np.float32); txpos=0; txend=0; txt=""; onair=False; rx=None; rxpos=0; rxat=None; hand=False; ncq=0; t=0.0; n0=0; pitchoff=0; buf=b''; ctl=D+"/ctl"; rxname=''
start=time.time(); blocks=0; keyed=False
while True:
    r,_,_=select.select([m],[],[],0.01)
    if r:
        try: buf+=rd()
        except OSError: time.sleep(.05)
        while b'\xFD' in buf:
            fr,buf=buf.split(b'\xFD',1); i=fr.find(b'\xFE\xFE')
            if i<0: continue
            fr=fr[i+2:]
            if len(fr)<3 or fr[0] not in (ADDR,0): continue
            c,d=fr[2],fr[3:]
            if c==0x19: send(0x19,bytes([0,ADDR]))
            elif c==0x03: send(3,bcd(freq))
            elif c==0x04: send(4,b'\x03\x01')
            elif c==0x05: freq=unb(d[:6]); L("FREQ",freq); send(0xFB)
            elif c==0x0F: send(0x0F,b'\0')
            elif c==0x1C and d==b'\0':
                st=onair and (BK!=2 or keyed) or hand
                send(0x1C,bytes([0,1 if st else 0]))
            elif c==0x25 and len(d)==1: send(0x25,d+bcd(freq))
            elif c==0x14 and len(d)==1: send(0x14,d+lv({0x0C:wlev,0x09:128}.get(d[0],0)))
            elif c==0x14:
                if d[0]==0x0C: wlev=(d[1]&15)*100+(d[2]>>4)*10+(d[2]&15)
                send(0xFB)
            elif c==0x16 and d[:1]==b'\x47' and len(d)==1: send(0x16,bytes([0x47,BK]))
            elif c==0x16: send(0xFB)
            elif c==0x17:
                send(0xFB)
                if d[:1]==b'\xff': L("STOP(17 FF)","in aria" if onair else "fermo"); tx=tx[:0]; txpos=0
                elif not NOTX:
                    wpm=6+wlev*42/255; k=key(d.decode(),wpm,SLOW)
                    if not onair: L("TX inizio",round(wpm,1),"wpm"); onair=True; txt=""; ncq+=1
                    if rx is not None: L("!!! SOPRA",rxname); 
                    txt+=d.decode(); tx=np.concatenate([tx[txpos:],k]); txpos=0
            else: send(0xFA)
    if os.path.exists(ctl):
        w=open(ctl).read().split(); os.unlink(ctl)
        if w[0]=="hand": hand=w[1]=="1"; L("tasto a mano",hand)
        if w[0]=="freq": freq=int(w[1]); L("VFO a mano",freq)
    try:
        while srv: a,_=srv.accept(); a.setblocking(False); cl.append(a)
    except BlockingIOError: pass
    while blocks*2400 < (time.time()-start)*R:
        blocks+=1; now=time.time(); n=2400; x=rng.normal(0,1,n).astype(np.float32)
        x*=0.02
        amp=0.02*10**(SNR/20)*np.sqrt(2*2500/24000)   # SNR in 2,5 kHz
        ph=2*np.pi*(np.arange(n)+n0)/R; n0+=n
        if onair:
            seg=tx[txpos:txpos+n]; txpos+=len(seg); keyed=len(seg)>0 and seg.max()>0.5
            x[:]=0; x[:len(seg)]+=0.3*seg*np.sin(ph[:len(seg)]*600)
            if txpos>=len(tx):
                if txend==0: txend=now
                if now-txend>(0.3 if BK!=2 else 0.02):
                    onair=False; txend=0; tx=tx[:0]; txpos=0; L("TX fine «"+txt.strip()+"»")
                    if CALLS and CALLS[0]!="-": rxat=now+DELAY
                    elif CALLS: CALLS.pop(0)
            else: txend=0
        if rxat and now>=rxat and rx is None:
            rxname=CALLS.pop(0); rx=key(" ".join([rxname]*REP),CW); rxpos=0; rxat=None; pitchoff=int(rng.integers(-20,21)); L("RISPONDE",rxname)
        if rx is not None:
            seg=rx[rxpos:rxpos+n]; rxpos+=len(seg)
            if not onair: x[:len(seg)]+=amp*seg*np.sin(ph[:len(seg)]*(600+pitchoff))
            if rxpos>=len(rx): rx=None; L("FINE",rxname)
        b=(np.clip(x,-1,1)*32000).astype('<i2').tobytes()
        for a in cl[:]:
            try: a.sendall(b)
            except BlockingIOError: pass
            except OSError: cl.remove(a)
