// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using HfSunSdr.Morse;

namespace HfSunSdr.Dsp
{
    /// <summary>Una lettera (o uno spazio) del testo unico di AURORA. <see cref="Sure"/>: le due letture dicono la stessa cosa.</summary>
    public readonly record struct AuroraChar(string Text, bool Sure, long Tick);

    /// <summary>
    /// Un testo solo dalle due letture della modalità AURORA. L'inviluppo va al decodificatore classico (dentro
    /// <see cref="AuroraDetector"/>) e, trasformato in una nota pulita, a DeepCW. Ogni lettera proposta dall'uno o dall'altro si
    /// confronta con l'inviluppo: si sovrappongono i suoi punti e linee e si guarda quanta energia sta dove deve stare e quanta
    /// no. Vince la sequenza di lettere, senza sovrapposizioni, che spiega meglio il segnale; dove le due letture concordano la
    /// lettera è sicura, altrove è dubbia.
    /// </summary>
    public sealed class AuroraReader
    {
        /// <summary>Premio quando le due letture propongono la stessa lettera nello stesso punto (in punti Morse).</summary>
        public double AgreeBonus { get; set; } = 1.5;
        /// <summary>Costo di ogni lettera: una lettera di troppo deve portare almeno questa energia.</summary>
        public double LetterCost { get; set; } = 0.6;
        /// <summary>Quanto conta la sicurezza di DeepCW nella sua lettera.</summary>
        public double DeepWeight { get; set; } = 1.0;
        /// <summary>Premio fisso alle lettere del classico.</summary>
        public double ClassicBonus { get; set; } = 0;
        /// <summary>Pausa minima tra due lettere, in punti.</summary>
        public double MinGapDots { get; set; } = 1.5;
        /// <summary>Contrasto minimo tra tasto giù e tasto su per credere a una lettera della sola DeepCW.</summary>
        public double MinContrast { get; set; } = 1.3;

        /// <summary>Lettere decise, in ordine; gli spazi sono lettere « ».</summary>
        public event Action<IReadOnlyList<AuroraChar>>? Chars;
        /// <summary>La lettura di DeepCW da sola (per i confronti).</summary>
        public event Action<string>? DeepText;
        /// <summary>Passi di 5 ms ricevuti.</summary>
        public long Ticks => _n;

        private const int PerTick = DeepCwModel.SampleRate / 200, TicksPerFrame = DeepCwModel.HopLength * DeepCwModel.OutputStride / PerTick;
        private const int Ring = 200 * 60;                       // un minuto
        private const int Tail = 200;                            // l'ultimo secondo può ancora cambiare
        private readonly AuroraDetector _det;
        private readonly DeepCwStream? _deep;
        private readonly float[] _env = new float[Ring], _dot = new float[Ring];
        private long _origin;                                    // passo del rivelatore a cui corrisponde il passo 0 di qui
        private long _n, _done, _lastRun;
        private bool _wasDown;
        private long _downAt = -1, _upAt;
        private double _prevEnv = 1;
        private Random _rnd = new(1);

        private readonly record struct Token(string Text, long Start, long End, double Conf, bool Deep);
        private readonly List<Token> _classic = new();
        private readonly List<long> _classicSpaces = new();
        private long _lastEnd = -1;                              // fine dell'ultima lettera uscita

        public AuroraReader(AuroraDetector detector, DeepCwModel? model)
        {
            _det = detector;
            if (model != null)
            {
                _deep = new DeepCwStream(model, 800, 0.5);
                _deep.Text += s => DeepText?.Invoke(s);
            }
            _det.Envelope += OnEnvelope;
            _det.Rewound += t => { Run(true); Reset(); _origin = t; };
            _det.Decoder.Text += OnClassic;
        }

        /// <summary>Come appena acceso: la stessa registrazione dà sempre lo stesso testo.</summary>
        public void Restart() { _rnd = new Random(1); _origin = 0; Reset(); }

        public void Reset()
        {
            _deep?.Reset();
            _n = _done = _lastRun = 0; _wasDown = false; _downAt = -1; _upAt = 0; _prevEnv = 1; _lastEnd = -1;
            _classic.Clear(); _classicSpaces.Clear();
        }

        private void OnEnvelope(double e)
        {
            // il tasto visto dal classico al passo prima: inizio e fine dei segni della lettera in corso
            bool down = _det.Decoder.KeyDown;
            if (down && !_wasDown && _downAt < 0) _downAt = _n;
            if (!down && _wasDown) _upAt = _n;
            _wasDown = down;

            _env[_n % Ring] = (float)e;
            _dot[_n % Ring] = (float)(240 / Math.Clamp(_det.Decoder.Wpm, 5, 50));
            if (_deep != null) Tone(e);
            _n++;
            if (_n - _lastRun >= 50) { _lastRun = _n; Run(false); }
        }

        /// <summary>L'inviluppo, tolto il fondo, comanda una nota a 800 Hz con un po' di rumore bianco, come DeepCW è abituato a sentire.</summary>
        private void Tone(double e)
        {
            var y = new float[PerTick];
            for (int k = 0; k < PerTick; k++)
            {
                double v = _prevEnv + (e - _prevEnv) * k / PerTick;
                double a = 0.1 * Math.Sqrt(Math.Max(0, v * v - 1.2));
                double noise = 0.212 * Math.Sqrt(-2 * Math.Log(1 - _rnd.NextDouble())) * Math.Cos(2 * Math.PI * _rnd.NextDouble());
                y[k] = (float)(a * Math.Sin(2 * Math.PI * 800 * (_n * PerTick + k) / DeepCwModel.SampleRate) + noise);
            }
            _prevEnv = e;
            _deep!.Process(y);
        }

        private void OnClassic(string s)
        {
            if (s == " ") { _classicSpaces.Add(_upAt); return; }
            if (_downAt >= 0) _classic.Add(new Token(s, _downAt, Math.Max(_downAt + 1, _upAt), 0, false));
            _downAt = -1;
        }

        /// <summary>Fine della registrazione: esce tutto quello che resta.</summary>
        public void Flush() { _deep?.Flush(); Run(true); }

        /// <summary>Una lettera appoggiata sull'inviluppo in un punto preciso.</summary>
        private readonly record struct Edge(string Text, long Start, long End, double Gain, bool Sure, int Id);

        private void Run(bool final)
        {
            var spans = _deep?.Committed;
            long ready = final ? _n : _deep == null ? _n : Math.Min(_n, _deep.DecidedFrames * (long)TicksPerFrame);
            long limit = final ? _n : ready - Tail;
            if (limit <= _done) return;
            long from = Math.Max(_done, _n - Ring + 1);

            // proposte delle due letture
            var props = new List<Token>();
            foreach (var t in _classic) if (t.End > from) props.Add(t);
            var deepSpaces = new List<long>();
            if (spans != null)
                foreach (var sp in spans)
                {
                    long a = sp.Start * (long)TicksPerFrame, b = (sp.End + 1) * (long)TicksPerFrame;
                    if (b <= from - 100) continue;
                    if (sp.Char == ' ') { deepSpaces.Add((a + b) / 2); continue; }
                    double p = 0;
                    int cls = DeepCwModel.Chars.IndexOf(sp.Char);
                    for (int f = sp.Start; f <= sp.End; f++) if (_deep!.LogProbRow(f) is { } row) p = Math.Max(p, Math.Exp(row[cls]));
                    props.Add(new Token(sp.Char.ToString(), a, b, p, true));
                }
            var level = Levels(from, _n);
            var edges = new List<Edge>();
            // la stessa lettera sentita da tutti e due è una lettera sola: stesso numero, così non può uscire due volte
            var mate = new int[props.Count];
            for (int i = 0; i < mate.Length; i++) mate[i] = -1;
            for (int i = 0; i < props.Count; i++)
                for (int j = 0; j < props.Count && !props[i].Deep; j++)
                    if (props[j].Deep && mate[j] < 0 && props[j].Text == props[i].Text && Near(props[i], props[j])) { mate[i] = j; mate[j] = i; break; }
            for (int i = 0; i < props.Count; i++)
                Place(props[i], mate[i] >= 0 || _deep == null, mate[i] >= 0 ? Math.Min(i, mate[i]) : i, from, level, edges);
            // la sequenza migliore: programmazione dinamica sulle lettere che non si sovrappongono
            edges.Sort((x, y) => x.End.CompareTo(y.End));
            var best = new double[edges.Count];
            var prev = new int[edges.Count];
            int top = -1;
            for (int i = 0; i < edges.Count; i++)
            {
                double b = 0; int p = -1;
                double gap = MinGapDots * _dot[edges[i].Start % Ring];
                if (_lastEnd >= 0 && edges[i].Start - _lastEnd < gap) { best[i] = double.NegativeInfinity; prev[i] = -1; continue; }
                for (int j = 0; j < i; j++)
                    if (edges[j].Id != edges[i].Id && edges[j].End + gap <= edges[i].Start && best[j] > b) { b = best[j]; p = j; }
                best[i] = b + edges[i].Gain; prev[i] = p;
                if (best[i] > 0 && (top < 0 || best[i] > best[top])) top = i;
            }
            var path = new List<Edge>();
            for (int i = top; i >= 0; i = prev[i]) path.Add(edges[i]);
            path.Reverse();

            var outp = new List<AuroraChar>();
            foreach (var e in path)
            {
                if (e.End > limit) break;
                if (_lastEnd >= 0)
                {
                    double dots = (e.Start - _lastEnd) / _dot[e.Start % Ring];
                    int votes = dots > 5 ? 1 : 0;
                    if (dots > 9) votes = 3;
                    foreach (long s in _classicSpaces) if (s >= _lastEnd - 6 && s <= e.Start) { votes++; break; }
                    foreach (long s in deepSpaces) if (s >= _lastEnd - 10 && s <= e.End) { votes++; break; }
                    if (votes >= 2) outp.Add(new AuroraChar(" ", true, _origin + e.Start));
                }
                outp.Add(new AuroraChar(e.Text, e.Sure, _origin + e.Start));
                _lastEnd = e.End;
                _done = e.End;
            }
            // dove non c'è niente si va avanti lo stesso, senza tagliare una lettera a metà
            if (path.Count == 0 || path[^1].End <= limit) _done = Math.Max(_done, limit - Tail);
            _classic.RemoveAll(t => t.End <= _done - 400);
            _classicSpaces.RemoveAll(s => s < _done - 400);
            if (outp.Count > 0) Chars?.Invoke(outp);
        }

        private bool Near(Token t, Token u)
        {
            var (c, d) = t.Deep ? (u, t) : (t, u);
            return Math.Abs(d.Start - c.End) <= Slack * _dot[c.End % Ring];
        }

        /// <summary>
        /// Gioco, in punti, attorno a dove una lettera è stata sentita. DeepCW decide la lettera proprio alla fine del suo ultimo
        /// segno: misurato sul simulatore e sulle registrazioni vere, lo scarto dal classico è di mezzo punto o poco più.
        /// </summary>
        private const double Slack = 1.3;

        /// <summary>Quanto ogni passo somiglia a tasto giù (positivo) o su (negativo), rispetto ai livelli dei 3 s attorno.</summary>
        private (float[] sum, long from, float[] contrast) Levels(long from, long to)
        {
            from = Math.Max(0, Math.Max(from - 200, to - Ring + 1));
            int n = (int)(to - from);
            var sum = new float[n + 1];
            var contrast = new float[n / 100 + 1];
            const int half = 600;
            var v = new List<float>();
            float lo = 1, hi = 2;
            double acc = 0;
            for (int i = 0; i < n; i++)
            {
                if (i % 100 == 0)
                {
                    v.Clear();
                    for (long t = Math.Max(Math.Max(0, to - Ring + 1), from + i - half); t < Math.Min(to, from + i + half); t += 2) v.Add(_env[t % Ring]);
                    v.Sort();
                    lo = v[v.Count / 5]; hi = Math.Max(lo * 1.05f, v[v.Count * 17 / 20]);
                    contrast[i / 100] = hi / lo;
                }
                acc += Math.Clamp((_env[(from + i) % Ring] - (lo + hi) / 2) / (hi - lo), -0.5f, 0.5f);
                sum[i + 1] = (float)acc;
            }
            return (sum, from, contrast);
        }

        private static readonly Dictionary<string, string> Codes = MakeCodes();
        private static Dictionary<string, string> MakeCodes()
        {
            var d = new Dictionary<string, string>();
            foreach (var kv in MorseCode.Decode) d[kv.Value] = kv.Key;
            return d;
        }

        private static readonly double[] Scales = { 0.85, 0.93, 1, 1.08, 1.17 };

        /// <summary>Prova la lettera in tutti i punti attorno a dove è stata sentita e tiene i migliori.</summary>
        private void Place(Token t, bool agree, int id, long from, (float[] sum, long from, float[] contrast) lv, List<Edge> edges)
        {
            if (!Codes.TryGetValue(t.Text, out var code)) return;       // «*»: non è una lettera
            int units = -1;
            foreach (char c in code) units += c == '.' ? 2 : 4;
            double dot0 = _dot[Math.Min(t.End, _n - 1) % Ring];
            long heard = t.Deep ? t.Start : t.End;           // fine della lettera
            double extra = (agree && _deep != null ? AgreeBonus : 0) - LetterCost + (t.Deep ? DeepWeight * (t.Conf - 1) : ClassicBonus);
            var cand = new List<Edge>();
            foreach (double sc in Scales)
            {
                double dot = dot0 * sc;
                long a = heard - (long)(units * dot + Slack * dot0), b = heard - (long)(units * dot - Slack * dot0);
                for (long s = Math.Max(a, from); s <= b; s += 2)
                {
                    double x = s - lv.from, g = 0;
                    if (x < 0) continue;
                    foreach (char c in code)
                    {
                        double len = c == '.' ? dot : 3 * dot;
                        int i0 = (int)Math.Round(x), i1 = (int)Math.Round(x + len);
                        if (i1 >= lv.sum.Length) { g = -1e9; break; }
                        g += lv.sum[i1] - lv.sum[i0];
                        x += len + dot;
                    }
                    if (g < 0) continue;
                    long end = s + (long)(units * dot);
                    if (t.Deep && !agree && lv.contrast[Math.Min(lv.contrast.Length - 1, (int)((s - lv.from) / 100))] < MinContrast) continue;
                    cand.Add(new Edge(t.Text, s, end, 2 * g / dot0 + extra, agree, id));
                }
            }
            cand.Sort((p, q) => q.Gain.CompareTo(p.Gain));
            int kept = 0;
            foreach (var e in cand)
            {
                if (e.Gain <= 0 || kept >= 8) break;
                bool dup = false;
                for (int i = edges.Count - kept; i < edges.Count; i++) if (Math.Abs(edges[i].Start - e.Start) < dot0 * 0.4 && Math.Abs(edges[i].End - e.End) < dot0 * 0.4) dup = true;
                if (dup) continue;
                edges.Add(e); kept++;
            }
        }
    }
}
