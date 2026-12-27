// HF-Sun-SDR — decodificatore e keyer CW per SunSDR2 DX via TCI
// Copyright (C) 2026 IZ0JNY
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace HfSunSdr
{
    /// <summary>
    /// Lingua dell'interfaccia: italiano, inglese, spagnolo, francese, russo o tedesco, scritte nel codice, più le lingue
    /// che arrivano da un file di lingua («lang/xx.txt», vedi <see cref="LangFile"/>), per esempio il romeno.
    /// Si sceglie in ⚙, con l'installer di Windows (file «language.ini» accanto al programma) o, se nessuno dei due la indica,
    /// dalla lingua del sistema.
    /// </summary>
    public static class Lang
    {
        private static string _code = "it";
        private static LangFile? _file;

        /// <summary>Codice della lingua: «it», «en», «es», «fr», «ru», «de» o quello di un file di lingua (per esempio «ro»).</summary>
        public static string Code
        {
            get => _code;
            set { _code = value; _file = Files.TryGetValue(value ?? "", out var f) ? f : null; }
        }
        public static bool English { get => Code == "en"; set => Code = value ? "en" : "it"; }
        public static bool Spanish => Code == "es";

        /// <summary>Il testo nella lingua scelta (spagnolo, francese, russo, tedesco: se manca, inglese).</summary>
        /// <remarks>Con una lingua da file il testo si cerca nel file partendo dall'inglese; se manca, resta l'inglese.</remarks>
        public static string T(string it, string en, string? es = null, string? fr = null, string? ru = null, string? de = null) => _code switch
        {
            "en" => en, "es" => es ?? en, "fr" => fr ?? en, "ru" => ru ?? en, "de" => de ?? en, "it" => it,
            _ => _file != null ? _file.Translate(en) : it,
        };

        private static bool BuiltIn(string c) => c is "it" or "en" or "es" or "fr" or "ru" or "de";
        private static bool Known(string c) => BuiltIn(c) || Files.ContainsKey(c);

        // ---- lingue da file ----

        private static Dictionary<string, LangFile>? _files;

        /// <summary>
        /// Le lingue da file, per codice: quelle incorporate nel programma (risorse «Lang.xx.txt»), poi quelle nella cartella
        /// «lang» accanto al programma, poi quelle in Documenti › CWKey › lang (queste vincono: servono a provare una traduzione
        /// senza ricompilare). Le sei lingue scritte nel codice non si possono sostituire.
        /// </summary>
        public static IReadOnlyDictionary<string, LangFile> Files => _files ??= LoadFiles();

        /// <summary>Le lingue da file per il menu di ⚙: codice e nome nella lingua stessa, in ordine di nome.</summary>
        public static IReadOnlyList<(string Code, string Name)> FileLanguages =>
            Files.Values.OrderBy(f => f.Name, StringComparer.CurrentCultureIgnoreCase).Select(f => (f.Code, f.Name)).ToList();

        /// <summary>Le traduzioni di un testo inglese in tutte le lingue da file (per riconoscere nomi di macro e campi già tradotti).</summary>
        public static IEnumerable<string> FileTranslations(string en) =>
            Files.Values.Select(f => f.Translate(en)).Where(t => t != en);

        private static Dictionary<string, LangFile> LoadFiles()
        {
            var d = new Dictionary<string, LangFile>(StringComparer.OrdinalIgnoreCase);
            void Add(LangFile? f) { if (f != null && f.Code.Length >= 2 && !BuiltIn(f.Code)) d[f.Code] = f; }
            try
            {
                var asm = typeof(Lang).Assembly;
                foreach (var name in asm.GetManifestResourceNames().Where(n => n.StartsWith("Lang.", StringComparison.Ordinal) && n.EndsWith(".txt", StringComparison.Ordinal)))
                {
                    using var st = asm.GetManifestResourceStream(name);
                    if (st == null) continue;
                    using var r = new StreamReader(st, Encoding.UTF8);
                    Add(LangFile.Parse(r.ReadToEnd(), name["Lang.".Length..^".txt".Length]));
                }
            }
            catch { }
            foreach (var dir in new[] { Path.Combine(AppContext.BaseDirectory, "lang"), Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "CWKey", "lang") })
            {
                try
                {
                    if (!Directory.Exists(dir)) continue;
                    foreach (var f in Directory.GetFiles(dir, "*.txt"))
                        Add(LangFile.Parse(File.ReadAllText(f, Encoding.UTF8), Path.GetFileNameWithoutExtension(f)));
                }
                catch { }
            }
            return d;
        }

        /// <summary>Imposta la lingua: «it», «en», «es», «fr», «ru», «de» o vuoto (installer, poi sistema).</summary>
        public static void Init(string? setting)
        {
            string code = (setting ?? "").Trim().ToLowerInvariant();
            if (!Known(code))
            {
                // l'installer offre italiano, inglese e le lingue da file: un sistema in spagnolo, francese, russo o tedesco vince
                string sys = FromSystem();
                code = sys is "es" or "fr" or "ru" or "de" ? sys : FromInstaller() ?? sys;
            }
            Code = Known(code) ? code : "en";
        }

        /// <summary>language.ini scritto dall'installer accanto all'eseguibile: una riga «it», «en», «es», «fr», «ru» o «de» (anche «language=en»).</summary>
        public static string? FromInstaller()
        {
            try
            {
                string f = Path.Combine(AppContext.BaseDirectory, "language.ini");
                if (!File.Exists(f)) return null;
                foreach (var raw in File.ReadAllLines(f))
                {
                    string l = raw.Trim().ToLowerInvariant();
                    int eq = l.IndexOf('=');
                    if (eq >= 0) l = l[(eq + 1)..].Trim();
                    if (Known(l)) return l;
                }
            }
            catch { }
            return null;
        }

        [DllImport("kernel32.dll")]
        private static extern ushort GetUserDefaultUILanguage();

        /// <summary>Lingua del sistema se è una di quelle del programma, altrimenti inglese.</summary>
        public static string FromSystem()
        {
            try
            {
                if (OperatingSystem.IsWindows())
                {
                    ushort id = GetUserDefaultUILanguage();
                    return (id & 0x3FF) switch { 0x10 => "it", 0x0A => "es", 0x0C => "fr", 0x19 => "ru", 0x07 => "de", _ => FileLanguageOf(id) };
                }
                string env = new[] { "LC_ALL", "LC_MESSAGES", "LANG" }.Select(Environment.GetEnvironmentVariable).FirstOrDefault(v => !string.IsNullOrEmpty(v)) ?? "";
                if (env.Length >= 2 && !env.StartsWith("C", StringComparison.Ordinal) && !env.StartsWith("POSIX", StringComparison.Ordinal))
                    return Pick(env);
                if (OperatingSystem.IsMacOS())
                {
                    var p = Process.Start(new ProcessStartInfo("defaults", "read -g AppleLocale") { RedirectStandardOutput = true, UseShellExecute = false });
                    string o = p?.StandardOutput.ReadToEnd() ?? "";
                    p?.WaitForExit(2000);
                    if (o.Trim().Length >= 2) return Pick(o.Trim());
                }
            }
            catch { }
            return "it";
        }

        /// <summary>La lingua da file che corrisponde a una lingua di Windows (per esempio 0x0418 → «ro»), altrimenti inglese.</summary>
        private static string FileLanguageOf(int lcid)
        {
            try
            {
                string c = new CultureInfo(lcid).TwoLetterISOLanguageName;
                return Files.ContainsKey(c) ? c : "en";
            }
            catch { return "en"; }
        }

        private static string Pick(string locale)
        {
            string c = locale.Length >= 2 ? locale[..2].ToLowerInvariant() : "";
            return Known(c) ? c : "en";
        }
    }

    /// <summary>
    /// Un file di lingua: testo semplice UTF-8 con coppie di righe «EN:» (il testo inglese del programma) e «TR:» (la traduzione).
    /// Righe vuote e righe che cominciano con «#» si ignorano. In testa «@code xx» e «@name Nome» (nella lingua stessa).
    /// Nei testi: «\n» è un a capo, «\\» una barra; {0}, {1}… sono le parti che cambiano (numeri, frequenze, nominativi…),
    /// nello stesso significato nell'inglese e nella traduzione ma anche in ordine diverso; «{{» e «}}» sono parentesi graffe vere.
    /// Un testo che non c'è nel file resta in inglese: così le versioni nuove del programma funzionano subito,
    /// e i testi nuovi si traducono dopo, solo nel file.
    /// </summary>
    public sealed class LangFile
    {
        public string Code { get; private set; } = "";
        public string Name { get; private set; } = "";
        public int Count => _exact.Count + _templates.Count;

        private readonly Dictionary<string, string> _exact = new(StringComparer.Ordinal);
        private readonly List<(Regex re, string tr)> _templates = new();
        private readonly ConcurrentDictionary<string, string> _cache = new(StringComparer.Ordinal);
        private static readonly Regex Hole = new(@"\{(\d+)\}", RegexOptions.Compiled);

        public static LangFile? Parse(string text, string fallbackCode)
        {
            var f = new LangFile { Code = fallbackCode.Trim().ToLowerInvariant() };
            string? en = null;
            var templates = new List<(string en, string tr)>();
            foreach (var raw in text.Replace("\r\n", "\n").Split('\n'))
            {
                string l = raw.TrimEnd('\r');
                if (l.Length == 0 || l.StartsWith('#')) continue;
                if (l.StartsWith("@code ", StringComparison.Ordinal)) { f.Code = l[6..].Trim().ToLowerInvariant(); continue; }
                if (l.StartsWith("@name ", StringComparison.Ordinal)) { f.Name = l[6..].Trim(); continue; }
                if (l.StartsWith("EN:", StringComparison.Ordinal)) { en = Unescape(OneSpace(l[3..])); continue; }
                if (l.StartsWith("TR:", StringComparison.Ordinal) && en != null)
                {
                    string tr = Unescape(OneSpace(l[3..]));
                    if (Hole.IsMatch(en)) templates.Add((en, tr));
                    else f._exact[en.Replace("{{", "{").Replace("}}", "}")] = tr.Replace("{{", "{").Replace("}}", "}");
                    en = null;
                }
            }
            // prima i modelli con più testo fisso: sono i più precisi
            foreach (var (en2, tr) in templates.OrderByDescending(t => Hole.Replace(t.en, "").Length))
            {
                try { f._templates.Add((new Regex("^" + ToPattern(en2) + "$", RegexOptions.Singleline | RegexOptions.CultureInvariant), tr)); }
                catch { }
            }
            if (f.Name.Length == 0) f.Name = f.Code;
            return f.Count > 0 ? f : null;
        }

        /// <summary>La traduzione di un testo inglese già composto; se non c'è, il testo inglese.</summary>
        public string Translate(string en)
        {
            if (string.IsNullOrEmpty(en)) return en;
            if (_exact.TryGetValue(en, out var t)) return t;
            if (_cache.TryGetValue(en, out t)) return t;
            t = en;
            foreach (var (re, tr) in _templates)
            {
                var m = re.Match(en);
                if (!m.Success) continue;
                t = Hole.Replace(tr, h => { int i = int.Parse(h.Groups[1].Value, CultureInfo.InvariantCulture); var g = m.Groups["h" + i]; return g.Success ? g.Value : h.Value; })
                        .Replace("{{", "{").Replace("}}", "}");
                break;
            }
            if (_cache.Count > 4000) _cache.Clear();   // testi con numeri sempre diversi (frequenze, contatori)
            _cache[en] = t;
            return t;
        }

        private static string ToPattern(string en)
        {
            var sb = new StringBuilder();
            var seen = new HashSet<int>();
            int pos = 0;
            foreach (Match h in Hole.Matches(en))
            {
                sb.Append(Regex.Escape(en[pos..h.Index].Replace("{{", "{").Replace("}}", "}")));
                int i = int.Parse(h.Groups[1].Value, CultureInfo.InvariantCulture);
                sb.Append(seen.Add(i) ? $"(?<h{i}>.*?)" : $"\\k<h{i}>");
                pos = h.Index + h.Length;
            }
            sb.Append(Regex.Escape(en[pos..].Replace("{{", "{").Replace("}}", "}")));
            return sb.ToString();
        }

        /// <summary>Toglie solo lo spazio dopo «EN:»/«TR:»: così restano gli spazi iniziali dei testi (« · TX su …»).</summary>
        private static string OneSpace(string s) => s.StartsWith(' ') ? s[1..] : s;

        private static string Unescape(string s)
        {
            if (s.IndexOf('\\') < 0) return s;
            var sb = new StringBuilder(s.Length);
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (c == '\\' && i + 1 < s.Length)
                {
                    char n = s[++i];
                    sb.Append(n switch { 'n' => '\n', 't' => '\t', _ => n });
                }
                else sb.Append(c);
            }
            return sb.ToString();
        }
    }
}
