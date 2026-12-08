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
            Assert.Equal("Nome QTH", s.Macros[8].Name);       // F9
            Assert.Equal("TEST", s.Macros[12].Name);          // Maiusc + F1
        }

        [Fact]
        public void Impostazioni_con_16_macro_ricevono_F9_F12_e_tengono_il_secondo_banco()
        {
            string path = Path.Combine(Path.GetTempPath(), $"hfsun-{System.Guid.NewGuid():N}.json");
            var old = new AppSettings();
            old.Macros.RemoveRange(8, 4);                     // come fino alla 1.2: F1–F8 e ⇧F1–⇧F8
            old.Macros.RemoveRange(16, 4);
            old.Macros[8].Text = "MIA SHIFT F1";
            old.Macros[15].Text = "MIA SHIFT F8";
            old.ContestMacros.RemoveRange(8, 4);
            old.ContestMacros.RemoveRange(16, 4);
            Assert.Equal(16, old.Macros.Count);
            old.Save(path);
            var s = AppSettings.Load(path);
            File.Delete(path);
            Assert.Equal(AppSettings.MacroCount, s.Macros.Count);
            Assert.Equal("QRS PSE", s.Macros[11].Text);       // F12
            Assert.Equal("MIA SHIFT F1", s.Macros[12].Text);  // ⇧F1 com'era
            Assert.Equal("MIA SHIFT F8", s.Macros[19].Text);  // ⇧F8 com'era
            Assert.Equal("", s.Macros[20].Text);              // ⇧F9 vuoto
            Assert.Equal(AppSettings.MacroCount, s.ContestMacros.Count);
            Assert.Equal("NR", s.ContestMacros[12].Name);     // ⇧F1 del contest com'era
        }

        [Fact]
        public void Il_mio_QTH_entra_nella_macro()
        {
            var s = new AppSettings { MyCall = "IK0ZIO", Name = "CLAUDIO", MyQth = "ROMA", Call = "IK0ABC" };
            Assert.Equal("IK0ABC DE IK0ZIO = TNX FER CALL = UR RST 599 599 = NAME CLAUDIO CLAUDIO = QTH ROMA ROMA = HW? IK0ABC DE IK0ZIO KN", s.Expand(s.Macros[8].Text));
        }
    }
}
