using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace HfSunSdr
{
    internal static class SmartRstInput
    {
        public static void Attach(TextBox box)
        {
            box.MaxLength = 3;

            box.GotFocus += (_, _) =>
            {
                box.SelectAll();
            };

            box.AddHandler(
                InputElement.TextInputEvent,
                (_, e) =>
                {
                    e.Handled = true;

                    string input = e.Text ?? "";
                    if (input.Length == 0) return;

                    foreach (char ch in input)
                        if (ch < '0' || ch > '9') return;

                    string current = box.Text ?? "";
                    if (current.Length != 3)
                        current = "599";

                    int pos = Math.Min(
                        box.SelectionStart,
                        box.SelectionEnd);

                    if (box.SelectionStart == box.SelectionEnd)
                        pos = box.CaretIndex;

                    pos = Math.Clamp(pos, 0, 2);

                    char[] digits = current.ToCharArray();

                    foreach (char ch in input)
                    {
                        if (pos >= 3) break;
                        digits[pos++] = ch;
                    }

                    box.Text = new string(digits);
                    box.CaretIndex = pos;
                    box.SelectionStart = pos;
                    box.SelectionEnd = pos;
                },
                RoutingStrategies.Tunnel);

            box.AddHandler(
                InputElement.KeyDownEvent,
                (_, e) =>
                {
                    if (e.Key == Key.Back ||
                        e.Key == Key.Delete ||
                        e.Key == Key.Insert)
                        e.Handled = true;

                    if (e.Key == Key.X &&
                        e.KeyModifiers.HasFlag(KeyModifiers.Control))
                        e.Handled = true;
                },
                RoutingStrategies.Tunnel);
        }
    }
}