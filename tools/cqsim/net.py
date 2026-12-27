# server di rete Icom finto (RS-BA1 come lo descrive wfview): controllo 50001, CI-V 50002, audio 50003, solo su 127.0.0.1.
# Lo usa radio.py con NET=1: il CI-V e l'audio vengono dalla radio finta, su due socket. Va su Linux e su Windows.
import socket, struct, select, os, random, time

USER, PASS = "ivan", "segreta"
NAME = os.environ.get("NAME", "IC-705")
CIVADDR = int(os.environ.get("ADDR", "A4"), 16)
_log = None
def log(*a):
    print(time.strftime("%H:%M:%S"), *a, file=_log, flush=True)

SEQ = [0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,
 0x47,0x5d,0x4c,0x42,0x66,0x20,0x23,0x46,0x4e,0x57,0x45,0x3d,0x67,0x76,0x60,0x41,0x62,0x39,0x59,0x2d,0x68,0x7e,
 0x7c,0x65,0x7d,0x49,0x29,0x72,0x73,0x78,0x21,0x6e,0x5a,0x5e,0x4a,0x3e,0x71,0x2c,0x2a,0x54,0x3c,0x3a,0x63,0x4f,
 0x43,0x75,0x27,0x79,0x5b,0x35,0x70,0x48,0x6b,0x56,0x6f,0x34,0x32,0x6c,0x30,0x61,0x6d,0x7b,0x2f,0x4b,0x64,0x38,
 0x2b,0x2e,0x50,0x40,0x3f,0x55,0x33,0x37,0x25,0x77,0x24,0x26,0x74,0x6a,0x28,0x53,0x4d,0x69,0x22,0x5c,0x44,0x31,
 0x36,0x58,0x3b,0x7a,0x51,0x5f,0x52] + [0]*40
def passcode(s):
    out = b""
    for i, ch in enumerate(s.encode()[:16]):
        p = ch + i
        if p > 126: p = 32 + p % 127
        out += bytes([SEQ[p]])
    return out
def field(b, at, n):
    return b[at:at+n].split(b"\0")[0]

class Stream:
    def __init__(self, port, name):
        self.s = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
        self.s.bind(("127.0.0.1", port)); self.name = name
        self.myid = random.randint(1, 0xFFFFFFFF); self.peer = None; self.remote = 0; self.seq = 0
        self.pingseq = 0
    def hdr(self, length, typ=0, seq=None):
        if seq is None: seq = self.seq; self.seq = (self.seq + 1) & 0xFFFF
        return bytearray(struct.pack("<IHHII", length, typ, seq, self.myid, self.remote) + bytes(length - 16))
    def send(self, b):
        if self.peer: self.s.sendto(bytes(b), self.peer)
    def control(self, typ, seq=0):
        b = bytearray(struct.pack("<IHHII", 16, typ, seq, self.myid, self.remote)); self.send(b)
    def common(self, d, addr):
        """Gestione comune: AYT, pronto, ping. Ritorna True se il pacchetto è già trattato."""
        ln, typ, seq, sent, rcvd = struct.unpack_from("<IHHII", d)
        if ln != len(d): log(self.name, "ERRORE: lunghezza", ln, "!=", len(d))
        self.peer = addr; self.remote = sent
        if len(d) == 16:
            if typ == 3: log(self.name, "AYT da", addr); self.control(4); return True
            if typ == 6: log(self.name, "pronto?"); self.control(6, 1); self.on_ready(); return True
            if typ == 5: log(self.name, "disconnessione"); self.on_close(); return True
            if typ == 0: return True   # idle
            if typ == 1: log(self.name, "richiesta ritrasmissione", seq); return True
        if len(d) == 0x15 and typ == 7:
            if d[0x10] == 0:   # ping del client: rispondo
                b = bytearray(d); struct.pack_into("<II", b, 8, self.myid, self.remote); b[0x10] = 1; self.send(b)
            else: self.pings_ok = getattr(self, "pings_ok", 0) + 1
            return True
        return False
    def ping(self):
        b = self.hdr(0x15, 7, self.pingseq); b[0x10] = 0; struct.pack_into("<I", b, 0x11, int(time.time()*1000) & 0xFFFFFFFF)
        self.pingseq = (self.pingseq + 1) & 0xFFFF; self.send(b)
    def on_ready(self): pass
    def on_close(self): pass

ctl = Stream(50001, "controllo"); civ = Stream(50002, "civ"); aud = Stream(50003, "audio")
state = {"token": 0, "tokreq": 0, "login": False, "want": None}
_civ = None
civ.open = False; aud.go = False

def ctl_packet(d):
    ln = len(d); typ = struct.unpack_from("<H", d, 4)[0]
    if ln == 0x80:
        if os.environ.get('DROP_FIRST_LOGIN') and not state.get('dropped'):
            state['dropped']=True; log('LOGIN ignorato (prova)'); return
        user = field(d, 0x40, 16); pw = field(d, 0x50, 16); name = field(d, 0x60, 16)
        tokreq = struct.unpack_from("<H", d, 0x1a)[0]
        ok = user == passcode(USER) and pw == passcode(PASS)
        log("LOGIN nome", name, "utente ok" if user == passcode(USER) else "utente SBAGLIATO", "password ok" if pw == passcode(PASS) else "password SBAGLIATA",
            "payload", struct.unpack_from(">I", d, 0x10)[0], "reqreply", d[0x14], "reqtype", d[0x15])
        state["tokreq"] = tokreq; state["token"] = random.randint(1, 0xFFFFFFF)
        b = ctl.hdr(0x60); struct.pack_into(">I", b, 0x10, 0x50); b[0x14] = 2; b[0x15] = 0
        struct.pack_into("<HI", b, 0x1a, tokreq, state["token"])
        struct.pack_into("<I", b, 0x30, 0 if ok else 0xfeffffff)
        b[0x40:0x44] = b"FTTH"; ctl.send(b); state["login"] = ok
    elif ln == 0x40:
        magic = d[0x15]; tok = struct.unpack_from("<I", d, 0x1c)[0]
        log("TOKEN tipo", hex(magic), "token giusto" if tok == state["token"] else "token SBAGLIATO", "resetcap", hex(struct.unpack_from(">H", d, 0x24)[0]))
        if magic == 0x02 and state["login"]:
            # capacità: una radio
            b = ctl.hdr(0x42 + 0x66); struct.pack_into("<H", b, 0x40, 1)
            c = 0x42; struct.pack_into("<H", b, c + 7, 0x8010); b[c+10:c+16] = bytes([0x00, 0x90, 0xc7, 0x12, 0x34, 0x56])
            nm = NAME.encode(); b[c+0x10:c+0x10+len(nm)] = nm; b[c+0x30:c+0x30+11] = b"ICOM_VAUDIO"
            b[c+0x52] = CIVADDR; struct.pack_into("<H", b, c+0x53, 0x8b01); struct.pack_into("<H", b, c+0x55, 0x8b01)
            struct.pack_into(">I", b, c+0x5a, 115200); ctl.send(b)
            b = ctl.hdr(0x90); struct.pack_into("<H", b, 0x27, 0x8010); b[0x2a:0x30] = bytes([0x00, 0x90, 0xc7, 0x12, 0x34, 0x56])
            b[0x40:0x40+len(nm)] = nm; struct.pack_into("<I", b, 0x60, 0); ctl.send(b)
        elif magic == 0x05:
            b = ctl.hdr(0x40); b[0x14] = 2; b[0x15] = 5; struct.pack_into("<HI", b, 0x1a, state["tokreq"], state["token"]); ctl.send(b)
        elif magic == 0x01:
            log("TOKEN rimosso (CWK chiude)")
    elif ln == 0x90:
        nm = field(d, 0x40, 32); user = field(d, 0x60, 16)
        rxen, txen, rxc, txc = d[0x70], d[0x71], d[0x72], d[0x73]
        rxs, txs, cport, aport, txb = struct.unpack_from(">IIIII", d, 0x74)
        mac = d[0x2a:0x30].hex(); cc = struct.unpack_from("<H", d, 0x27)[0]
        log("RICHIESTA FLUSSI radio", nm, "utente ok" if user == passcode(USER) else "utente SBAGLIATO", "commoncap", hex(cc), "mac", mac,
            "rx", rxen, "tx", txen, "codec", hex(rxc), hex(txc), "rate", rxs, txs, "porte locali", cport, aport, "txbuf", txb, "convert", d[0x88],
            "token giusto" if struct.unpack_from("<I", d, 0x1c)[0] == state["token"] else "token SBAGLIATO")
        state["want"] = (cport, aport, rxs)
        b = ctl.hdr(0x50); struct.pack_into(">I", b, 0x10, 0x40); b[0x14] = 2; b[0x15] = 3
        struct.pack_into(">H", b, 0x42, 50002); struct.pack_into(">H", b, 0x46, 50003); ctl.send(b)
    elif ln == 0x16 or True:
        log("controllo: pacchetto", ln, "tipo", typ)

def civ_packet(d):
    ln = len(d)
    if ln == 0x16:
        log("CIV openclose", hex(struct.unpack_from("<H", d, 0x10)[0]), "magic", d[0x15], "sendseq", struct.unpack_from(">H", d, 0x13)[0])
        civ.open = d[0x15] == 4
        if state["want"] and civ.peer[1] != state["want"][0]: log("ERRORE: porta CI-V del client", civ.peer[1], "annunciata", state["want"][0])
        return
    if ln > 0x15:
        if d[0x10] != 0xc1: log("ERRORE: CI-V reply", hex(d[0x10]))
        dl = struct.unpack_from("<H", d, 0x11)[0]
        if dl + 0x15 != ln: log("ERRORE: datalen", dl, ln)
        civ.rx = getattr(civ, "rx", 0) + 1
        _civ.sendall(d[0x15:])

ctl.on_packet = ctl_packet; civ.on_packet = civ_packet; aud.on_packet = lambda d: log("audio: pacchetto", len(d))
def aud_ready(): aud.go = True
aud.on_ready = aud_ready
def civ_close(): civ.open = False
civ.on_close = civ_close

def run(civ_sock, audio, logfile):
    global _civ, _log
    _civ = civ_sock; _log = open(logfile, "w")
    t_audio = time.time(); t_ping = time.time(); t_stat = time.time(); aseq = 0; civbuf = b""; asent = 0; pcm = b""
    while True:
        r, _, _ = select.select([ctl.s, civ.s, aud.s, _civ, audio], [], [], 0.005)
        for st in (ctl, civ, aud):
            if st.s in r:
                try: d, addr = st.s.recvfrom(65535)
                except ConnectionResetError: continue   # Windows, quando il programma si chiude
                if len(d) < 16: continue
                if not st.common(d, addr): st.on_packet(d)
        if audio in r:
            pcm += audio.recv(65536)
            while len(pcm) > 38400: pcm = pcm[19200:]   # al massimo 0,4 s in attesa
        if _civ in r:
            civbuf += _civ.recv(4096)
            while b"\xfd" in civbuf:
                i = civbuf.index(b"\xfd") + 1; fr = civbuf[:i]; civbuf = civbuf[i:]
                if civ.open and civ.peer:
                    b = civ.hdr(0x15 + len(fr)); b[0x10] = 0xc1; struct.pack_into("<H", b, 0x11, len(fr)); b[0x15:] = fr; civ.send(b)
        now = time.time()
        if aud.go and aud.peer and now - t_audio >= 0.02 and len(pcm) >= 1920:
            t_audio += 0.02
            if now - t_audio > 1: t_audio = now
            chunk = pcm[:1920]; pcm = pcm[1920:]
            b = aud.hdr(0x18 + len(chunk)); struct.pack_into("<HH", b, 0x10, 0x9781, aseq); struct.pack_into(">H", b, 0x16, len(chunk)); b[0x18:] = chunk
            aud.send(b); aseq = (aseq + 1) & 0xFFFF; asent += 1
        if now - t_ping > 0.5:
            t_ping = now
            for st in (ctl, civ, aud):
                if st.peer: st.ping()
        if now - t_stat > 5:
            t_stat = now
            log("stato: CI-V aperto", civ.open, "frame CI-V dal client", getattr(civ, "rx", 0), "pacchetti audio", asent,
                "ping risposti", getattr(ctl, "pings_ok", 0), getattr(civ, "pings_ok", 0), getattr(aud, "pings_ok", 0))
