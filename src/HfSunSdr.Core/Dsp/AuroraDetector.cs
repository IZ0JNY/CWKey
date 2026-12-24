// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;

namespace HfSunSdr.Dsp
{
    /// <summary>
    /// Modalità AURORA: CW a spettro allargato (riflesso dall'aurora, in futuro dal FAI). La nota non è un tono ma un
    /// soffio largo da qualche centinaio di Hz a oltre 1 kHz, con fasi casuali: non si ricostruisce il tono, si somma la
    /// potenza. FFT con finestra di 16 ms ogni 5 ms; ogni riga è divisa per il suo rumore (stimato col tasto su); si
    /// sommano le righe della banda B e si fa la media su mezzo punto; la radice è l'inviluppo per <see cref="CwDecoder"/>.
    /// La banda si trova da sola: le righe del segnale salgono e scendono insieme, quelle del rumore no.
    /// </summary>
    public sealed class AuroraDetector
    {
        public const int Rate = 8000;
        public const int Window = 128, Hop = Rate / 200;            // 16 ms, un passo ogni 5 ms
        public const double TickMs = 1000.0 * Hop / Rate;
        public const double BinHz = (double)Rate / Window;          // 62,5 Hz
        public const double MinBandHz = 200, MaxBandHz = 2000;
        /// <summary>Audio guardato (Hz): il filtro della radio largo sta qui dentro.</summary>
        public const double LoHz = 200, HiHz = 3000;
        private static readonly int K0 = (int)Math.Round(LoHz / BinHz), Rows = (int)Math.Round(HiHz / BinHz) - K0 + 1;

        /// <summary>Banda fissata a mano (200…2000 Hz); 0 = automatica.</summary>
        public double ManualWidthHz { get; set; }
        /// <summary>Centro della banda fissato a mano (Hz audio), vale con la banda a mano; NaN = automatico.</summary>
        public double ManualCenterHz { get; set; } = double.NaN;
        /// <summary>Pesi w(k): falso = tutte le righe uguali (w = 1), vero = più peso dove il segnale è più forte.</summary>
        public bool Weighted { get; set; } = true;
        /// <summary>Media nel tempo in frazioni di punto.</summary>
        public double AverageDots { get; set; } = 0.5;
        /// <summary>Esclude le stazioni strette (un tono) dentro la banda.</summary>
        public bool RejectNarrow { get; set; } = true;
        /// <summary>
        /// Contrasto minimo per aprire il decodificatore: 1 + questo valore / √(gradi di libertà). La potenza sommata
        /// del solo rumore oscilla tanto più quanto più stretta è la banda, quindi la soglia segue la banda.
        /// </summary>
        public double SquelchFactor { get; set; } = 1.75;

        /// <summary>Quanto le righe devono muoversi insieme, rispetto al caso, per dire che c'è un segnale.</summary>
        public double PresenceFactor { get; set; } = 4;

        /// <summary>Soglia, velocità e lettere: il decodificatore di sempre, alimentato con l'inviluppo.</summary>
        public CwDecoder Decoder { get; } = new(TickMs);
        /// <summary>Inviluppo (radice della potenza sommata, circa 1 col tasto su), un valore ogni 5 ms.</summary>
        public event Action<double>? Envelope;
        /// <summary>Limiti della banda B in uso (Hz audio).</summary>
        public double BandLoHz { get; private set; } = 500;
        public double BandHiHz { get; private set; } = 1500;
        public double BandHz => BandHiHz - BandLoHz;
        /// <summary>Nella banda c'è qualcosa che va e viene col tasto.</summary>
        public bool SignalPresent { get; private set; }
        /// <summary>La riga a questa frequenza è esclusa perché occupata da una stazione stretta.</summary>
        public bool IsRejected(double hz)
        {
            int r = (int)Math.Round(hz / BinHz) - K0;
            return r >= 0 && r < Rows && _reject[r];
        }

        private readonly Fft _fft = new(Window);
        private readonly float[] _re = new float[Window], _im = new float[Window], _win = new float[Window];
        private readonly float[] _buf = new float[Window];
        private int _fill;

        // potenze degli ultimi 6 s, mediate su 4 passi (20 ms), per rumore e banda
        private const int Slow = 4, HistLen = 300;
        private readonly float[][] _hist = new float[HistLen][];
        private int _histPos, _histCount, _slowCount, _sinceBand;
        private readonly double[] _slow = new double[Rows];
        private readonly double[] _noise = new double[Rows];
        private readonly double[] _w = new double[Rows];
        private readonly bool[] _reject = new bool[Rows], _dead = new bool[Rows];
        private bool _haveNoise;

        // media nel tempo della somma
        private readonly double[] _avg = new double[64];
        private int _avgPos;

        // spettro fine (7,8 Hz) per riconoscere i toni
        private const int FineN = 1024, FineHop = 256;
        private readonly Fft _fineFft = new(FineN);
        private readonly float[] _fineBuf = new float[FineN], _fre = new float[FineN], _fim = new float[FineN], _fwin = new float[FineN];
        private readonly double[] _fine = new double[FineN / 2];
        private int _fineFill, _fineRows;

        public AuroraDetector()
        {
            double e = 0;
            for (int i = 0; i < Window; i++) { _win[i] = (float)(0.5 - 0.5 * Math.Cos(2 * Math.PI * (i + 0.5) / Window)); e += _win[i] * _win[i]; }
            for (int i = 0; i < Window; i++) _win[i] /= (float)Math.Sqrt(e);
            for (int i = 0; i < FineN; i++)
            {
                double x = 2 * Math.PI * (i + 0.5) / FineN;
                _fwin[i] = (float)(0.35875 - 0.48829 * Math.Cos(x) + 0.14128 * Math.Cos(2 * x) - 0.01168 * Math.Cos(3 * x));
            }
            for (int i = 0; i < HistLen; i++) _hist[i] = new float[Rows];
            for (int i = 0; i < PastLen; i++) _past[i] = new float[Rows];
            Decoder.ThresholdFactor = 0.55;
            Decoder.ReleaseFactor = 0.45;
            SetBand((int)(500 / BinHz) - K0, (int)(1500 / BinHz) - K0, null);
        }

        /// <summary>Riparte da capo (cambio di frequenza, modalità appena accesa).</summary>
        public void Reset()
        {
            _fill = _fineFill = _fineRows = 0; _closed = 0; _tick = 0;
            _histPos = _histCount = _slowCount = _sinceBand = 0;
            _haveNoise = false; SignalPresent = false; _hold = 0; _profile = null;
            Array.Clear(_slow); Array.Clear(_avg); Array.Clear(_fine); Array.Clear(_reject); Array.Clear(_dead);
            SetBand((int)(500 / BinHz) - K0, (int)(1500 / BinHz) - K0, null);
            Decoder.Reset();
        }

        /// <summary>Audio a 8 kHz.</summary>
        public void Process(float[] x, int count)
        {
            // silenzio digitale (audio della radio fermo): non è il rumore della banda, si salta
            float top = 0;
            for (int i = 0; i < count; i++) top = Math.Max(top, Math.Abs(x[i]));
            if (top < 1e-7f) return;
            for (int i = 0; i < count; i++)
            {
                _fineBuf[_fineFill++] = x[i];
                if (_fineFill == FineN)
                {
                    FineRow();
                    Array.Copy(_fineBuf, FineHop, _fineBuf, 0, FineN - FineHop);
                    _fineFill = FineN - FineHop;
                }
                _buf[_fill++] = x[i];
                if (_fill == Window)
                {
                    Tick();
                    Array.Copy(_buf, Hop, _buf, 0, Window - Hop);
                    _fill = Window - Hop;
                }
            }
        }

        private void Tick()
        {
            for (int i = 0; i < Window; i++) { _re[i] = _buf[i] * _win[i]; _im[i] = 0; }
            _fft.Forward(_re, _im);
            var row = _past[_pastPos];
            for (int r = 0; r < Rows; r++)
            {
                int k = K0 + r;
                double p = (double)_re[k] * _re[k] + (double)_im[k] * _im[k];
                _slow[r] += p;
                row[r] = (float)p;
            }
            _pastPos = (_pastPos + 1) % PastLen;
            _tick++;
            if (_closed < PastLen) _closed++;
            if (++_slowCount == Slow)
            {
                _slowCount = 0;
                var h = _hist[_histPos];
                float tot = 0;
                for (int r = 0; r < Rows; r++) { h[r] = (float)(_slow[r] / Slow); _slow[r] = 0; tot += h[r]; }
                _total[_histPos] = tot;
                _histPos = (_histPos + 1) % HistLen;
                if (_histCount < HistLen) _histCount++;
                if (FloorJumped()) { Restart(); return; }
                if (++_sinceBand >= 12) { _sinceBand = 0; Adapt(); }   // ogni 240 ms
            }
            if (!_haveNoise) return;
            if (SignalPresent && _closed > 1)
            {
                // il segnale è stato appena riconosciuto: la banda giusta si sa solo adesso, ma la trasmissione è cominciata
                // prima. Si rileggono i secondi già passati, che finora non hanno dato testo.
                int back = _closed;
                _closed = 0;
                Array.Clear(_avg);
                Decoder.Reset();
                Rewound?.Invoke(_tick - back);
                for (int i = back; i >= 1; i--) Output(_past[(_pastPos - i + PastLen) % PastLen]);
                return;
            }
            if (SignalPresent) _closed = 0;
            Output(row);
        }

        // potenze di ogni passo degli ultimi 6 s, per rileggere l'inizio di una trasmissione
        private const int PastLen = 1200;
        private readonly float[][] _past = new float[PastLen][];
        private int _pastPos, _closed;                           // _closed: passi trascorsi senza un segnale riconosciuto
        private long _tick;
        /// <summary>L'inviluppo riparte da questo passo (5 ms l'uno, contati dall'inizio): i passi dopo arrivano di nuovo, con la banda giusta.</summary>
        public event Action<long>? Rewound;
        /// <summary>Passi da 5 ms dall'inizio.</summary>
        public long Ticks => _tick;

        private void Output(float[] row)
        {
            double sum = 0;
            for (int r = 0; r < Rows; r++) if (_w[r] > 0) sum += _w[r] * row[r] / _noise[r];

            // media su una frazione di punto; finché la velocità non è agganciata si resta corti (20 WPM)
            double dot = 1200.0 / (Decoder.SpeedLocked ? Math.Clamp(Decoder.Wpm, 5, 50) : 20);
            int len = Math.Clamp((int)Math.Round(AverageDots * dot / TickMs), 1, _avg.Length);
            _avg[_avgPos] = sum;
            double mean = 0;
            for (int i = 0; i < len; i++) mean += _avg[(_avgPos - i + _avg.Length) % _avg.Length];
            _avgPos = (_avgPos + 1) % _avg.Length;
            double env = Math.Sqrt(mean / len);

            // gradi di libertà = righe indipendenti × tempo: 1 / Σw² è la banda efficace in righe da 62,5 Hz
            double freedom = Math.Max(1, _effRows * BinHz * (len * TickMs + 6) / 1000);
            Decoder.MinPeakToNoise = SignalPresent ? 1 + SquelchFactor / Math.Sqrt(freedom) : 1000;   // niente che vada e venga col tasto: chiuso
            Envelope?.Invoke(env);
            Decoder.PushEnvelope(env);
        }

        private double _effRows = 16;
        private readonly float[] _total = new float[HistLen];

        /// <summary>
        /// Il fondo è salito di oltre 20 dB e non è più sceso per mezzo secondo (audio appena arrivato, filtro o attenuatore
        /// cambiato): non è il tasto, che lascia sempre delle pause. I livelli di prima non servono più.
        /// </summary>
        private bool FloorJumped()
        {
            const int recent = 25;                    // mezzo secondo
            if (_histCount < recent + 5) return false;
            float now = float.MaxValue, before = float.MaxValue;
            for (int i = 1; i <= _histCount; i++)
            {
                float v = _total[(_histPos - i + HistLen) % HistLen];
                if (i <= recent) now = Math.Min(now, v); else before = Math.Min(before, v);
            }
            return now > 100 * before;
        }

        /// <summary>Livelli, rumore, banda e velocità si rifanno da capo.</summary>
        private void Restart()
        {
            _histPos = _histCount = _slowCount = _sinceBand = 0; _closed = 0;
            _haveNoise = false; SignalPresent = false; _hold = 0;
            Array.Clear(_avg);
            Decoder.Reset();
        }

        /// <summary>Rumore di ogni riga, righe da escludere e banda B, dalla memoria degli ultimi 6 s.</summary>
        private void Adapt()
        {
            if (_histCount < 40) return;     // servono almeno 0,8 s
            int n = _histCount;
            // rumore: valori bassi di ogni riga (tasto su); il 25° percentile regge anche con molte linee
            var v = new float[n];
            var med = new double[Rows];
            var cap = new double[Rows];
            for (int r = 0; r < Rows; r++)
            {
                for (int t = 0; t < n; t++) v[t] = _hist[t][r];
                Array.Sort(v);
                _noise[r] = Math.Max(v[n / 4], 1e-20);
                med[r] = _noise[r];
                cap[r] = CapFactor * v[n * 9 / 10] / _noise[r];      // oltre c'è solo un colpo (scarica, scatto della commutazione)
            }
            // righe fuori dal filtro della radio: quasi niente rumore, dividere per quel niente le renderebbe enormi
            Array.Sort(med);
            double floor = med[Rows - 4] * SkirtLevel;       // la quarta più forte: vale anche con un filtro da 300 Hz
            for (int r = 0; r < Rows; r++) _dead[r] = _noise[r] < floor;
            if (RejectNarrow) FindNarrow(); else Array.Clear(_reject);
            _haveNoise = true;

            // Quanto il tasto muove ogni riga: le righe del segnale variano insieme, quelle del rumore ognuna per conto
            // suo. Le righe vicine però condividono il rumore (finestra corta, fianco del filtro): lì si guarda lo stesso
            // movimento a 40 ms di distanza, che il tasto conserva e il rumore no. La matrice delle covarianze è
            // allora s·sᵀ, e il profilo s del segnale è il suo autovettore principale.
            var z = new double[n, Rows];
            for (int r = 0; r < Rows; r++)
            {
                if (_dead[r] || _reject[r]) continue;
                double m = 0;
                for (int t = 0; t < n; t++) { double a = Math.Min(_hist[t][r] / _noise[r], cap[r]); z[t, r] = a; m += a; }
                m /= n;
                for (int t = 0; t < n; t++) z[t, r] -= m;
            }
            var c = new double[Rows, Rows];
            var self = new double[Rows];
            for (int a = 0; a < Rows; a++)
            {
                for (int t = 0; t < n; t++) self[a] += z[t, a] * z[t, a];
                self[a] /= n;
                for (int b = a; b < Rows; b++)
                {
                    double s = 0;
                    if (b - a >= 3) { for (int t = 0; t < n; t++) s += z[t, a] * z[t, b]; s /= n; }
                    else
                    {
                        // righe vicine o la stessa riga: a 40 ms di distanza, quando la memoria è piena, l'indice gira in tondo
                        int start = n < HistLen ? 0 : _histPos;
                        for (int i = Lag; i < n; i++) { int t = (start + i) % n, u = (start + i - Lag) % n; s += z[t, a] * z[u, b] + z[u, a] * z[t, b]; }
                        s /= 2 * (n - Lag);
                    }
                    c[a, b] = c[b, a] = s;
                }
            }
            var x = new double[Rows];
            for (int r = 0; r < Rows; r++) x[r] = _profile != null ? _profile[r] + 0.05 : 1;
            for (int it = 0; it < 30; it++)
            {
                var y = new double[Rows];
                double norm = 0;
                for (int a = 0; a < Rows; a++)
                {
                    double s = 0;
                    for (int b = 0; b < Rows; b++) s += c[a, b] * x[b];
                    y[a] = Math.Max(0, s);
                    norm += y[a] * y[a];
                }
                if (norm <= 0) break;
                norm = 1 / Math.Sqrt(norm);
                for (int a = 0; a < Rows; a++) x[a] = y[a] * norm;
            }
            // livello: s·sᵀ·x = s·(s·x) e quindi s = C·x / √(xᵀ·C·x); il tasto acceso per metà del tempo dà varianza 1/4
            double q = 0;
            for (int a = 0; a < Rows; a++) for (int b = 0; b < Rows; b++) q += x[a] * c[a, b] * x[b];
            double chance = 0, xx = 0;
            for (int a = 0; a < Rows; a++) { chance += x[a] * x[a] * self[a]; xx += x[a] * x[a]; }
            chance *= PresenceFactor / Math.Sqrt(n / 2.0);
            bool now = q > chance && xx > 0;
            // un segnale al limite, o una pausa di chi trasmette, non deve far lampeggiare la modalità: resta accesa per 5 s
            _hold = now ? 20 : Math.Max(0, _hold - 1);
            SignalPresent = _hold > 0;
            var prof = new double[Rows];
            if (now)
            {
                double root = Math.Sqrt(q);
                for (int a = 0; a < Rows; a++)
                {
                    double s = 0;
                    for (int b = 0; b < Rows; b++) s += c[a, b] * x[b];
                    prof[a] = Math.Max(0, 2 * s / root);
                }
                _profile = prof;
            }
            FindBand(now ? prof : null);
        }

        /// <summary>Quanto deve essere migliore una banda nuova per prendere il posto di quella in uso.</summary>
        public double BandHold { get; set; } = 1.3;
        private double[]? _profile;
        private int _hold;
        /// <summary>Sotto questo livello rispetto al centro del filtro della radio una riga non si usa.</summary>
        public double SkirtLevel { get; set; } = 0.02;
        /// <summary>Tetto di ogni riga, in multipli del suo 90° percentile.</summary>
        public double CapFactor { get; set; } = 1.5;
        private const int Lag = 2;                               // 40 ms

        /// <summary>
        /// La banda B: l'intervallo che dà il miglior rapporto tra segnale raccolto e oscillazione del rumore
        /// (somma dei livelli divisa per la radice del numero di righe). A mano: larghezza e, se scelto, centro.
        /// </summary>
        private void FindBand(double[]? prof)
        {
            int minW = (int)Math.Ceiling(MinBandHz / BinHz), maxW = (int)(MaxBandHz / BinHz);
            bool manual = ManualWidthHz > 0;
            if (manual) minW = maxW = Math.Clamp((int)Math.Round(ManualWidthHz / BinHz), minW, maxW);
            if (manual && !double.IsNaN(ManualCenterHz))
            {
                int lo = (int)Math.Round(ManualCenterHz / BinHz - (minW - 1) / 2.0) - K0;
                lo = Math.Clamp(lo, 0, Rows - minW);
                SetBand(lo, lo + minW - 1, prof);
                return;
            }
            if (prof == null)
            {
                if (!manual) { SetBand(_lo, _hi, _profile); return; }
                int mid = (_lo + _hi) / 2, l0 = Math.Clamp(mid - minW / 2, 0, Rows - minW);
                SetBand(l0, l0 + minW - 1, _profile);
                return;
            }
            double best = 0; int bl = _lo, bh = _hi;
            for (int lo = 0; lo < Rows; lo++)
            {
                double s = 0; int m = 0;
                for (int hi = lo; hi < Rows && hi - lo < maxW; hi++)
                {
                    if (!_dead[hi] && !_reject[hi]) { s += prof[hi]; m++; }
                    if (hi - lo + 1 < minW || m == 0) continue;
                    double score = s / Math.Sqrt(m);
                    if (lo == _lo && hi == _hi) score *= BandHold;   // cambiare banda sposta i livelli e rovina le lettere in corso: solo se conviene davvero
                    if (score > best) { best = score; bl = lo; bh = hi; }
                }
            }
            SetBand(bl, bh, prof);
        }

        private int _lo, _hi;

        private void SetBand(int lo, int hi, double[]? prof)
        {
            _lo = lo; _hi = hi;
            BandLoHz = (K0 + lo - 0.5) * BinHz; BandHiHz = (K0 + hi + 0.5) * BinHz;
            double sum = 0, peak = 0;
            if (prof != null) for (int r = lo; r <= hi; r++) if (!_reject[r] && !_dead[r]) peak = Math.Max(peak, prof[r]);
            for (int r = 0; r < Rows; r++)
            {
                double w = 0;
                if (r >= lo && r <= hi && !_reject[r] && !_dead[r])
                {
                    w = 1;
                    // peso ideale per rumore dentro rumore: s / (1 + s), mai del tutto spento
                    if (Weighted && peak > 0) { double s = prof![r]; w = s / (1 + s) + 0.05 * peak / (1 + peak); }
                }
                _w[r] = w; sum += w;
            }
            if (sum <= 0) { _effRows = 1; return; }
            double sq = 0;
            for (int r = 0; r < Rows; r++) { _w[r] /= sum; sq += _w[r] * _w[r]; }
            _effRows = 1 / sq;
        }

        private void FineRow()
        {
            for (int i = 0; i < FineN; i++) { _fre[i] = _fineBuf[i] * _fwin[i]; _fim[i] = 0; }
            _fineFft.Forward(_fre, _fim);
            _fineRows++;
            double a = Math.Max(1.0 / _fineRows, FineHop / (double)Rate / 3);    // media di circa 3 s
            for (int k = 0; k < _fine.Length; k++)
            {
                double p = (double)_fre[k] * _fre[k] + (double)_fim[k] * _fim[k];
                _fine[k] += (p - _fine[k]) * a;
            }
        }

        /// <summary>
        /// Stazioni strette: nello spettro fine un tono occupa poche righe da 7,8 Hz e supera di molto le vicine; il soffio
        /// dell'aurora, anche il più stretto, è almeno dieci volte più largo.
        /// </summary>
        private void FindNarrow()
        {
            Array.Clear(_reject);
            if (_fineRows < 30) return;
            const double fine = (double)Rate / FineN;
            const int R = 12;                                // ±94 Hz
            var near = new double[2 * R + 1];
            for (int k = (int)(LoHz / fine); k < (int)(HiHz / fine) && k + R < _fine.Length; k++)
            {
                for (int i = -R; i <= R; i++) near[i + R] = _fine[k + i];
                Array.Sort(near);
                double p = _fine[k];
                if (p < 6 * near[R]) continue;
                // quanto è forte rispetto alle vicine: le code della finestra corta (Hann) sporcano altre righe
                double hz = k * fine, half = p < 100 * near[R] ? 1.2 * BinHz : 2.2 * BinHz;
                for (int r = 0; r < Rows; r++) if (Math.Abs((K0 + r) * BinHz - hz) < half) _reject[r] = true;
            }
        }
    }
}
