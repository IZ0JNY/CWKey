using System;
using HfSunSdr.Logging;
using HfSunSdr.Morse;
using Xunit;

namespace HfSunSdr.Tests
{
    public class ContestScoreTests
    {
        private static readonly CtyDat Cty = CtyDat.Load("nessun-file.dat");
        private static readonly DateTime T0 = new(2026, 11, 28, 12, 0, 0, DateTimeKind.Utc);

        [Fact]
        public void Moltiplicatori_e_colori_per_banda()
        {
            var s = new ContestScore(Cty, "IZ0JNY");
            Assert.Equal(MultStatus.NewCountry, s.Status("DL1ABC", "40m"));
            Assert.True(s.Add("DL1ABC", "40m", T0));
            Assert.Equal(MultStatus.Dupe, s.Status("dl1abc", "40m"));
            // stesso paese e stessa zona (14): niente di nuovo
            Assert.Equal(MultStatus.None, s.Status("DL2XYZ", "40m"));
            // su un'altra banda è di nuovo un moltiplicatore
            Assert.Equal(MultStatus.NewCountry, s.Status("DL2XYZ", "20m"));
            // K1 (zona 5) e poi W6 (zona 3): stesso paese, zona nuova
            Assert.True(s.Add("K1ABC", "40m", T0.AddMinutes(1)));
            Assert.Equal(MultStatus.NewZone, s.Status("W6XYZ", "40m"));
            Assert.False(s.Add("DL1ABC", "40m", T0.AddMinutes(2)));   // doppio: non conta
            Assert.Equal(2, s.Qsos);
            Assert.Equal(2, s.Countries);
            Assert.Equal(2, s.Zones);
            // DL stesso continente = 1, K altro continente = 3
            Assert.Equal(4, s.Points);
            Assert.Equal(16, s.Score);
        }

        [Fact]
        public void Punti_cq_ww()
        {
            var it = Cty.Lookup("IZ0JNY")!;
            Assert.Equal(0, ContestScore.QsoPoints(it, Cty.Lookup("IK0ABC")!));
            Assert.Equal(1, ContestScore.QsoPoints(it, Cty.Lookup("F5XX")!));
            Assert.Equal(3, ContestScore.QsoPoints(it, Cty.Lookup("JA1XYZ")!));
            Assert.Equal(2, ContestScore.QsoPoints(Cty.Lookup("K1ABC"), Cty.Lookup("VE3ABC")!));
        }

        [Fact]
        public void Rate_e_file_dal_inizio_del_contest()
        {
            string adi = Adif.Header
                + Adif.Record(new Qso { Call = "OH2BH", FrequencyHz = 7_020_000, StartUtc = T0.AddDays(-10), EndUtc = T0.AddDays(-10) }) + "\n"
                + Adif.Record(new Qso { Call = "JA1XYZ", FrequencyHz = 7_020_000, StartUtc = T0.AddMinutes(5), EndUtc = T0.AddMinutes(5) }) + "\n"
                + Adif.Record(new Qso { Call = "VK2ABC", FrequencyHz = 14_020_000, StartUtc = T0.AddMinutes(90), EndUtc = T0.AddMinutes(90) }) + "\n";
            string path = System.IO.Path.GetTempFileName();
            System.IO.File.WriteAllText(path, adi);
            var s = ContestScore.FromFile(path, T0, Cty, "IZ0JNY");
            System.IO.File.Delete(path);
            Assert.Equal(2, s.Qsos);                        // il QSO di 10 giorni prima non conta
            Assert.Equal(MultStatus.NewCountry, s.Status("OH2BH", "40m"));
            Assert.Equal(MultStatus.Dupe, s.Status("JA1XYZ", "40m"));
            Assert.Equal(1, s.Rate(T0.AddMinutes(100)));    // nell'ultima ora solo VK2ABC
            Assert.Equal(6, s.Points);
        }
    }
}
