using System.IO;
using HfSunSdr.Settings;
using Xunit;

namespace HfSunSdr.Tests
{
    public class SettingsTests
    {
        [Fact]
        public void Vecchie_impostazioni_con_8_macro_ricevono_il_secondo_banco()
        {
            string path = Path.Combine(Path.GetTempPath(), $"hfsun-{System.Guid.NewGuid():N}.json");
            var old = new AppSettings();
            old.Macros.RemoveRange(8, old.Macros.Count - 8);
            old.Macros[0].Text = "CQ TEST";
            old.Save(path);
            var s = AppSettings.Load(path);
            File.Delete(path);
            Assert.Equal(AppSettings.MacroCount, s.Macros.Count);
            Assert.Equal("CQ TEST", s.Macros[0].Text);       // le macro dell'utente restano
            Assert.Equal("TEST", s.Macros[8].Name);           // Maiusc + F1
        }
    }
}
