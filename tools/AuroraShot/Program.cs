// Anteprima del programma «CW via aurora» che legge una registrazione vera: AuroraShot file.wav uscita.png [secondi]
// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Threading;
using HfSunSdr;
using HfSunSdr.Aurora;
using HfSunSdr.Dsp;
using HfSunSdr.Rig;

// AuroraShot sim usb|net uscita.png secondi porta radio: il collegamento Icom vero con la radio simulata (fake905.py, fakenet.py)
if (args[0] == "sim") { Sim(args); Environment.Exit(0); }
// AuroraShot apri uscita.png lingua file [file…]: «Apri file» senza radio
if (args[0] == "apri") { Open(args); Environment.Exit(0); }
var (x, rate) = WavFile.ReadMono(args[0]);
double tail = args.Length > 2 ? double.Parse(args[2], CultureInfo.InvariantCulture) : 4;
AuroraSettings.FileOverride = Path.Combine(Path.GetTempPath(), "aurora-shot.json");
AppBuilder.Configure<AuroraApp>().UseSkia().WithInterFont().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
Lang.Code = args.Length > 3 ? args[3] : "it";
var w = new MainWindow(new AuroraSettings());
w.Engine.RadioFactory = () => new FileRadio(x, rate);
Big(w);
w.Show();
void Run(double s)
{
    using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(s));
    var t = new DispatcherTimer(TimeSpan.FromMilliseconds(30), DispatcherPriority.Render, (_, _) => AvaloniaHeadlessPlatform.ForceRenderTimerTick());
    t.Start(); Dispatcher.UIThread.MainLoop(cts.Token); t.Stop(); Dispatcher.UIThread.RunJobs(); AvaloniaHeadlessPlatform.ForceRenderTimerTick();
}
// il doppio dei punti, per un'immagine nitida
void Big(Window t, Size? size = null)
{
    var c = (Control)t.Content!; t.Content = null;
    t.Content = new LayoutTransformControl { LayoutTransform = new Avalonia.Media.ScaleTransform(2, 2), Child = c };
    t.SizeToContent = SizeToContent.Manual;
    t.Width = 2 * (size?.Width ?? t.Width); t.Height = 2 * (size?.Height ?? t.Height);
}
void Save(TopLevel t, string f) => t.CaptureRenderedFrame()?.Save(f);
w.ToggleConnection();
Run(x.Length / (double)rate + tail);
Save(w, args[1]);
var sw = new SettingsWindow(new AuroraSettings());
Big(sw, new Size(420, 0)); sw.SizeToContent = SizeToContent.Height; sw.Show(); Run(0.6);
Save(sw, Path.ChangeExtension(args[1], null) + "-collegamento.png");
var sn = new SettingsWindow(new AuroraSettings { Net = true, Host = "192.168.1.50", User = "user", Password = "password" });
Big(sn, new Size(420, 0)); sn.SizeToContent = SizeToContent.Height; sn.Show(); Run(0.6);
Save(sn, Path.ChangeExtension(args[1], null) + "-rete.png");
Environment.Exit(0);

void Open(string[] a)
{
    AuroraSettings.FileOverride = Path.Combine(Path.GetTempPath(), $"aurora-open-{Environment.ProcessId}.json");
    AppBuilder.Configure<AuroraApp>().UseSkia().WithInterFont().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
    Lang.Code = a[2];
    var m = new MainWindow(new AuroraSettings());
    Big(m); m.Show();
    foreach (var f in a[3..])
    {
        var clock = Stopwatch.StartNew();
        var t = m.OpenFile(f);
        while (!t.IsCompleted) Run(0.2);
        Run(0.5);
        Console.WriteLine($"{Path.GetFileName(f)} [{clock.Elapsed.TotalSeconds:0.0} s, file {m.Engine.FileLength:0.0} s]\n{m.PlainText}\n{m.Message}");
    }
    Save(m, a[1]);
}

void Sim(string[] a)
{
    AuroraSettings.FileOverride = Path.Combine(Path.GetTempPath(), "aurora-sim.json");
    AppBuilder.Configure<AuroraApp>().UseSkia().WithInterFont().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
    Lang.Code = "it";
    var m = new MainWindow(new AuroraSettings { Radio = a[5], Net = a[1] == "net", ComPort = a[4], Host = "127.0.0.1", User = "ivan", Password = "segreta" });
    m.Show();
    m.ToggleConnection();
    Run(double.Parse(a[3], CultureInfo.InvariantCulture));
    Save(m, a[2]);
    var r = m.Engine.Radio!;
    Console.WriteLine($"stato: {r.Status}; radio {r.Device}; frequenza {r.FreqA}; modo {r.Modulation}; pronta {r.Ready}; audio {m.Engine.LastAudio(60).Length / (double)AuroraEngine.Rate:0.0} s");
    m.SendText("TEST DE IZ0JNY");
    Run(3);
    r.StopCwAsync().Wait(2000);
    Run(1);
    m.Close();
    Run(1);
}

/// <summary>Radio finta: l'audio è una registrazione, poi silenzio.</summary>
sealed class FileRadio(float[] x, int rate) : IRadio
{
    private readonly CancellationTokenSource _cts = new();
#pragma warning disable CS0067
    public event Action<string>? Log; public event Action? StateChanged; public event Action<float[], int, int>? RxAudio;
    public event Action<float[], int, int, long>? IqData; public event Action<string>? CwMonitor; public event Action? CwQueueEmpty;
#pragma warning restore CS0067
    public string LinkName => "file"; public string Endpoint => ""; public string Status => ""; public bool Connected => true; public bool Ready => true;
    public string Device => "IC-9700"; public long FreqA => 144_050_000; public long FreqB => FreqA; public string Modulation => "cw";
    public bool Trx => false; public bool Split => false; public bool Xit => false; public bool IsCw => true; public bool IsCwLower => false;
    public int CwMacrosSpeed => 15; public int CwMacrosDelay => 0; public int CwPitchHz => 600; public bool RxFilterKnown => false; public int RxFilterLo => 0; public int RxFilterHi => 0; public float RxDbm => float.NaN;
    public void Start() => _ = Task.Run(async () =>
    {
        var sw = Stopwatch.StartNew(); int block = rate / 50; var rnd = new Random(1);
        for (long n = 0; !_cts.IsCancellationRequested; n++)
        {
            var b = new float[block];
            for (int i = 0; i < block; i++) { long k = n * block + i; b[i] = k < x.Length ? x[k] : (float)(rnd.NextDouble() - 0.5) * 1e-5f; }
            RxAudio?.Invoke(b, block, rate);
            long ahead = (n + 1) * 20 - sw.ElapsedMilliseconds;
            if (ahead > 0) await Task.Delay((int)ahead);
        }
    });
    private static Task<bool> Ok => Task.FromResult(true);
    public Task<bool> SetFreqAAsync(long hz) => Ok; public Task<bool> SetFreqBAsync(long hz) => Ok; public Task<bool> SetSplitAsync(bool on) => Ok; public Task<bool> SetXitAsync(bool on, int hz) => Ok;
    public Task<bool> SetModulationAsync(string mode) => Ok; public Task<bool> SetTrxAsync(bool tx) => Ok; public Task<bool> SetCwMacrosSpeedAsync(int wpm) => Ok; public Task<bool> SetCwMacrosDelayAsync(int ms) => Ok;
    public Task<bool> SendCwAsync(string text) => Ok; public Task<bool> StopCwAsync() => Ok; public Task<bool> SpotAsync(string call, long hz, uint argb, string text) => Ok; public Task<bool> SpotDeleteAsync(string call) => Ok;
    public Task StartIqAsync(int r) => Task.CompletedTask; public Task<bool> StopIqAsync() => Ok;
    public void Dispose() => _cts.Cancel();
}
