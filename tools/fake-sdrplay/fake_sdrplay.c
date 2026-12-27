/* SDRplay API finta, solo per le prove: un RSP1A che riceve stazioni CW e rumore.
   Le strutture hanno i campi nell'ordine della specifica 3.15 e le dispone il compilatore C, cosi' si controllano
   le posizioni scritte a mano in SdrPlayApi.cs.  SPDX-License-Identifier: GPL-3.0-or-later
   Linux:   gcc -shared -fPIC -O2 -o libsdrplay_api.so fake_sdrplay.c -lm -lpthread
   Windows: gcc -shared -O2 -o sdrplay_api.dll fake_sdrplay.c */
#include <math.h>
#include <stdlib.h>
#include <string.h>
#ifdef _WIN32
#include <windows.h>
#define API __declspec(dllexport)
static void ms(int n) { Sleep(n); }
static double now(void) { LARGE_INTEGER f, c; QueryPerformanceFrequency(&f); QueryPerformanceCounter(&c); return (double)c.QuadPart / f.QuadPart; }
#else
#include <pthread.h>
#include <time.h>
#include <unistd.h>
#define API __attribute__((visibility("default")))
static void ms(int n) { usleep(n * 1000); }
static double now(void) { struct timespec t; clock_gettime(CLOCK_MONOTONIC, &t); return t.tv_sec + t.tv_nsec * 1e-9; }
#endif
typedef unsigned char uc;
typedef struct { char SerNo[64]; uc hwVer; int tuner; int rspDuoMode; uc valid; double rspDuoSampleFreq; void *dev; } DeviceT;
typedef struct { double fsHz; uc syncUpdate, reCal; } FsFreqT;
typedef struct { unsigned sampleNum, period; } SyncUpdateT;
typedef struct { uc resetGainUpdate, resetRfUpdate, resetFsUpdate; } ResetFlagsT;
typedef struct { uc rfNotchEnable, rfDabNotchEnable; } Rsp1aParamsT;
typedef struct { double ppm; FsFreqT fsFreq; SyncUpdateT syncUpdate; ResetFlagsT resetFlags; int mode; unsigned samplesPerPkt; Rsp1aParamsT rsp1aParams; char rest[64]; } DevParamsT;
typedef struct { float curr, max, min; } GainValuesT;
typedef struct { int gRdB; uc LNAstate, syncUpdate; int minGr; GainValuesT gainVals; } GainT;
typedef struct { double rfHz; uc syncUpdate; } RfFreqT;
typedef struct { uc dcCal, speedUp; int trackTime, refreshRateTime; } DcOffsetTunerT;
typedef struct { int bwType, ifType, loMode; GainT gain; RfFreqT rfFreq; DcOffsetTunerT dcOffsetTuner; } TunerParamsT;
typedef struct { uc DCenable, IQenable; } DcOffsetT;
typedef struct { uc enable, decimationFactor, wideBandSignal; } DecimationT;
typedef struct { int enable, setPoint_dBfs; unsigned short attack_ms, decay_ms, decay_delay_ms, decay_threshold_dB; int syncUpdate; } AgcT;
typedef struct { DcOffsetT dcOffset; DecimationT decimation; AgcT agc; int adsbMode; } ControlParamsT;
typedef struct { TunerParamsT tunerParams; ControlParamsT ctrlParams; char rest[64]; } RxChannelParamsT;
typedef struct { DevParamsT *devParams; RxChannelParamsT *rxChannelA, *rxChannelB; } DeviceParamsT;
typedef void (*StreamCb)(short *, short *, void *, unsigned, unsigned, void *);
typedef struct { StreamCb a, b; void *ev; } CallbackFnsT;

static DevParamsT dp; static RxChannelParamsT rx; static DeviceParamsT par = { &dp, &rx, 0 };
static CallbackFnsT cbs; static void *cbCtx; static volatile int run, running; static volatile double tuned; static int selected;

static const char *MORSE = ".-   -... -.-. -..  .    ..-. --.  .... ..   .--- -.-  .-.. --   -.   ---  .--. --.- .-.  ...  -    ..-  ...- .--  -..- -.-- --.. ";
static const char *DIG[] = { "-----", ".----", "..---", "...--", "....-", ".....", "-....", "--...", "---..", "----." };
typedef struct { double hz, dit; const char *text; uc *key; int n; double ph, env; } St;
static St st[] = { { 14009600, .050, "CQ CQ DE EA4ZZ EA4ZZ K   " }, { 14018500, .043, "CQ DE F5XX F5XX K   " }, { 14025000, .048, "CQ CQ DE IK0ABC IK0ABC K   " }, { 14033300, .040, "CQ TEST DL1XYZ DL1XYZ   " },
                   { 7012300, .046, "CQ DE G3ABC G3ABC K   " }, { 7025000, .044, "CQ CQ DE OH2BH OH2BH K   " }, { 7031000, .050, "CQ DE SP9AAA SP9AAA K   " } };
#define NST (int)(sizeof st / sizeof *st)
static void keying(St *s) {
    uc *k = s->key = calloc(1, 4096); int n = 0;
    for (const char *c = s->text; *c; c++) {
        if (*c == ' ') { n += 4; continue; }
        char m[8] = { 0 };
        if (*c >= '0' && *c <= '9') strcpy(m, DIG[*c - '0']); else { memcpy(m, MORSE + 5 * (*c - 'A'), 5); for (int i = 0; i < 5; i++) if (m[i] == ' ') m[i] = 0; }
        for (char *e = m; *e; e++) { int l = *e == '-' ? 3 : 1; while (l--) k[n++] = 1; n++; }
        n += 2;
    }
    s->n = n;
}
static double gauss(void) { double u = (rand() + 1.0) / (RAND_MAX + 2.0), v = rand() / (double)RAND_MAX; return sqrt(-2 * log(u)) * cos(6.283185307 * v); }
static void loop(void) {
    double fs = dp.fsFreq.fsHz / (rx.ctrlParams.decimation.enable ? rx.ctrlParams.decimation.decimationFactor : 1), t = 0, t0 = now();
    int n = (int)(fs / 100), first = 1; if (n > 4000) n = 4000;
    static short xi[4000], xq[4000];
    while (run) {
        for (int i = 0; i < n; i++, t += 1 / fs) {
            double a = 60 * gauss() + 150, b = 60 * gauss() - 90;   /* con la continua di un ricevitore a IF zero */
            for (int j = 0; j < NST; j++) {
                double off = st[j].hz - tuned; if (fabs(off) > fs * .48) continue;
                int on = st[j].key[(long)(t / st[j].dit) % st[j].n];
                st[j].env += (on - st[j].env) * (1 - exp(-1 / (fs * .002)));
                st[j].ph += 6.283185307179586 * off / fs; if (st[j].ph > 6.2832) st[j].ph -= 6.283185307179586; if (st[j].ph < -6.2832) st[j].ph += 6.283185307179586;
                a += 500 * st[j].env * cos(st[j].ph); b += 500 * st[j].env * sin(st[j].ph);
            }
            xi[i] = (short)a; xq[i] = (short)b;
        }
        cbs.a(xi, xq, 0, n, first, cbCtx); first = 0;
        while (run && t > now() - t0) ms(2);
    }
    running = 0;
}
#ifdef _WIN32
static DWORD WINAPI th(void *p) { loop(); return 0; }
#else
static void *th(void *p) { loop(); return 0; }
#endif
API int sdrplay_api_Open(void) { return 0; }
API int sdrplay_api_Close(void) { return 0; }
API int sdrplay_api_ApiVersion(float *v) { *v = 3.15f; return 0; }
API int sdrplay_api_LockDeviceApi(void) { return 0; }
API int sdrplay_api_UnlockDeviceApi(void) { return 0; }
API int sdrplay_api_GetDevices(DeviceT *d, unsigned *n, unsigned max) { *n = 0; if (selected) return 0; memset(d, 0, sizeof *d); strcpy(d->SerNo, "FINTO0001"); d->hwVer = 255; d->valid = 1; *n = 1; return 0; }
API int sdrplay_api_SelectDevice(DeviceT *d) { if (d->hwVer != 255 || d->tuner != 1) return 2; selected = 1; d->dev = &dp; return 0; }
API int sdrplay_api_ReleaseDevice(DeviceT *d) { selected = 0; return d->dev == &dp ? 0 : 2; }
API const char *sdrplay_api_GetErrorString(int e) { return e == 0 ? "Success" : e == 8 ? "RfUpdateError" : "InvalidParam"; }
API int sdrplay_api_GetDeviceParams(void *dev, DeviceParamsT **p) {
    if (dev != &dp) return 2;
    memset(&dp, 0, sizeof dp); memset(&rx, 0, sizeof rx);
    dp.fsFreq.fsHz = 2e6; rx.tunerParams.bwType = 200; rx.tunerParams.gain.gRdB = 50; rx.tunerParams.gain.minGr = 20; rx.tunerParams.rfFreq.rfHz = 200e6;
    rx.ctrlParams.decimation.decimationFactor = 1; rx.ctrlParams.agc.enable = 2; rx.ctrlParams.agc.setPoint_dBfs = -60;
    *p = &par; return 0;
}
API int sdrplay_api_Init(void *dev, CallbackFnsT *c, void *ctx) {
    double fs = dp.fsFreq.fsHz; int d = rx.ctrlParams.decimation.decimationFactor;
    /* gli stessi controlli che farebbe la API vera, e che nessun altro campo sia stato toccato */
    if (dev != &dp || !c || !c->a || fs < 2e6 || fs > 10.66e6 || rx.ctrlParams.decimation.enable != 1 || d != 32) return 2;
    if (rx.tunerParams.bwType != 200 || rx.tunerParams.ifType != 0 || rx.tunerParams.gain.gRdB < 20 || rx.tunerParams.gain.gRdB > 59 || rx.tunerParams.gain.LNAstate > 9) return 2;
    if (rx.tunerParams.gain.minGr != 20 || rx.ctrlParams.dcOffset.DCenable != 1 || rx.ctrlParams.dcOffset.IQenable != 1 || dp.samplesPerPkt || dp.mode) return 2;
    if (rx.ctrlParams.agc.enable != 0 || rx.ctrlParams.agc.setPoint_dBfs != -30) return 2;
    cbs = *c; cbCtx = ctx; tuned = rx.tunerParams.rfFreq.rfHz; if (tuned < 1e3 || tuned > 2e9) return 2;
    if (!st[0].key) for (int i = 0; i < NST; i++) keying(&st[i]);
    run = running = 1;
#ifdef _WIN32
    CloseHandle(CreateThread(0, 0, th, 0, 0, 0));
#else
    pthread_t p; pthread_create(&p, 0, th, 0); pthread_detach(p);
#endif
    return 0;
}
API int sdrplay_api_Uninit(void *dev) { run = 0; for (int i = 0; i < 500 && running; i++) ms(2); return dev == &dp ? 0 : 2; }
API int sdrplay_api_Update(void *dev, int tuner, int reason, int ext) { if (dev != &dp || tuner != 1) return 2; if (reason == 0x20000) tuned = rx.tunerParams.rfFreq.rfHz; return 0; }
