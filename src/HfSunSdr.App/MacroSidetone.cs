// CWK for ICOM - Local macro sidetone
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Collections.Generic;

namespace HfSunSdr.App
{
    internal static class MacroSidetone
    {
        internal static async System.Threading.Tasks.Task PlayAsync(
            LocalSidetone tone,
            string text,
            double unitMs,
            System.Diagnostics.Stopwatch clock,
            System.Threading.CancellationToken ct)
        {
            double targetMs = 0;

            try
            {
                foreach (var step in Build(text))
                {
                    ct.ThrowIfCancellationRequested();

                    tone.SetKey(step.Down);
                    targetMs += step.Units * unitMs;

                    double remaining =
                        targetMs - clock.Elapsed.TotalMilliseconds;

                    if (remaining > 0)
                        await System.Threading.Tasks.Task.Delay(
                            System.Math.Max(1,
                                (int)System.Math.Ceiling(remaining)),
                            ct).ConfigureAwait(false);
                }
            }
            finally
            {
                tone.SetKey(false);
            }
        }

        internal static IEnumerable<(bool Down, int Units)>
            Build(string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];

                if (c == ' ')
                {
                    yield return (false, 4);
                    continue;
                }

                string code;

                if (c == '^' && i + 2 < text.Length)
                {
                    Morse.MorseCode.Encode.TryGetValue(
                        text[i + 1], out var a);
                    Morse.MorseCode.Encode.TryGetValue(
                        text[i + 2], out var b);

                    code = (a ?? "") + (b ?? "");
                    i += 2;

                    if (code.Length == 0)
                    {
                        yield return (false, 3);
                        continue;
                    }
                }
                else if (Morse.MorseCode.Encode.TryGetValue(
                    c, out var symbol))
                {
                    code = symbol;
                }
                else
                {
                    yield return (false, 8);
                    continue;
                }

                for (int k = 0; k < code.Length; k++)
                {
                    yield return (true,
                        code[k] == '-' ? 3 : 1);

                    yield return (false,
                        k == code.Length - 1 ? 3 : 1);
                }
            }
        }
    }
}