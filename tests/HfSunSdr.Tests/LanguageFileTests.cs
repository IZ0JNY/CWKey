using System.Linq;
using HfSunSdr.Settings;
using Xunit;

namespace HfSunSdr.Tests
{
    /// <summary>Lingue da file (Lang/xx.txt): il romeno incorporato, testi esatti, testi con parti variabili, testi mancanti.</summary>
    [Collection("Lang")]
    public class LanguageFileTests
    {
        [Fact]
        public void Romanian_file_is_embedded_and_listed()
        {
            Assert.True(Lang.Files.ContainsKey("ro"));
            Assert.Contains(Lang.FileLanguages, l => l.Code == "ro" && l.Name == "Română");
            Assert.True(Lang.Files["ro"].Count > 400);
        }

        [Fact]
        public void Texts_come_from_the_file_and_fall_back_to_english()
        {
            string old = Lang.Code;
            try
            {
                Lang.Init("ro");
                Assert.Equal("ro", Lang.Code);
                Assert.Equal("Setări", Lang.T("Impostazioni", "Settings", "Ajustes", "Réglages", "Настройки", "Einstellungen"));
                Assert.Equal("A text that is not in the file", Lang.T("Un testo che non c'è", "A text that is not in the file"));
                // testo con parti variabili
                Assert.Equal("QSO cu YO7SY înregistrat: Log4OM (UDP 2237) și fișier",
                    Lang.T("x", "QSO with YO7SY logged: Log4OM (UDP 2237) and file"));
                Lang.Init("de");
                Assert.Equal("Einstellungen", Lang.T("Impostazioni", "Settings", "Ajustes", "Réglages", "Настройки", "Einstellungen"));
            }
            finally { Lang.Code = old; }
        }

        [Fact]
        public void Template_holes_can_change_order()
        {
            var f = LangFile.Parse("@code xx\n@name Test\nEN: {0} on {1}\nTR: {1}: {0}\n\nEN: Hello\nTR: Salut\n", "xx")!;
            Assert.Equal("14.025: YO7SY", f.Translate("YO7SY on 14.025"));
            Assert.Equal("Salut", f.Translate("Hello"));
            Assert.Equal("Bye", f.Translate("Bye"));
        }

        [Fact]
        public void Romanian_macro_fields_are_recognised()
        {
            string old = Lang.Code;
            try
            {
                Lang.Init("ro");
                var s = new AppSettings { MyCall = "YO7SY" };
                string friendly = s.ToFriendly("{CALL} DE {MYCALL} {NR}");
                Assert.Contains("«INDICATIV»", friendly);
                Assert.Contains("«NUMĂR»", friendly);
                Assert.Equal("{CALL} DE {MYCALL} {NR}", s.FromFriendly(friendly));
            }
            finally { Lang.Code = old; }
        }
    }
}
