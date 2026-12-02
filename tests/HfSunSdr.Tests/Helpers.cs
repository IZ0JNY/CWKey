using System;
using System.Text;
using HfSunSdr.Dsp;

namespace HfSunSdr.Tests
{
    internal static class Helpers
    {
        public static string Decode(float[] x, int rate, double pitch = 600, double width = 100, bool autoTrack = false)
        {
            var rx = new CwReceiver(pitch, width) { AutoTrack = autoTrack };
            var sb = new StringBuilder();
            rx.Decoder.Text += s => sb.Append(s);
            // a blocchi come arriva dal TCI
            int block = rate / 50;
            for (int i = 0; i < x.Length; i += block)
            {
                int n = Math.Min(block, x.Length - i);
                rx.Process(x[i..(i + n)], n, rate);
            }
            return Normalize(sb.ToString());
        }

        public static string Normalize(string s) => string.Join(' ', s.Split(' ', StringSplitOptions.RemoveEmptyEntries));

        /// <summary>Distanza di Levenshtein sui caratteri, divisa per la lunghezza del testo atteso.</summary>
        public static double ErrorRate(string expected, string actual)
        {
            int n = expected.Length, m = actual.Length;
            var d = new int[n + 1, m + 1];
            for (int i = 0; i <= n; i++) d[i, 0] = i;
            for (int j = 0; j <= m; j++) d[0, j] = j;
            for (int i = 1; i <= n; i++)
                for (int j = 1; j <= m; j++)
                    d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + (expected[i - 1] == actual[j - 1] ? 0 : 1));
            return n == 0 ? m : (double)d[n, m] / n;
        }
    }
}
