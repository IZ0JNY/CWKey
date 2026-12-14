using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using HfSunSdr.Morse;
using Xunit;

namespace HfSunSdr.Tests
{
    /// <summary>Modalità AUTO: QSO CW a passi, con il tempo finto.</summary>
    public class AutoQsoTests
    {
        private sealed class Rig
        {
            public readonly AutoQso A;
            public readonly List<string> Tx = new();
            public readonly List<(string call, string rst)> Logged = new();
            public DateTime Now = new(2026, 12, 10, 18, 0, 0, DateTimeKind.Utc);
            private DateTime _busyUntil;

            public Rig()
            {
                A = new AutoQso
                {
                    MyCall = "IZ0JNY", Rst = "599", MyName = "IVAN",
                    IsCall = w => Regex.IsMatch(w, "^[A-Z0-9]{1,3}[0-9][A-Z]{1,4}$"),
                    InDatabase = w => w is "OH2BH" or "DL1ABC",
                };
                A.Transmit += t => { Tx.Add(t); _busyUntil = Now.AddSeconds(3); };
                A.Log += (c, r) => Logged.Add((c, r));
            }

            /// <summary>Passa il tempo (a passi di 40 ms come la finestra).</summary>
            public void Wait(double seconds)
            {
                var end = Now.AddSeconds(seconds);
                while (Now < end) { Now = Now.AddMilliseconds(40); A.Tick(Now, Now < _busyUntil); }
            }

            /// <summary>L'altra stazione trasmette: il testo arriva un po' alla volta.</summary>
            public void Hear(string text)
            {
                foreach (var w in text.Split(' ')) { Wait(0.4); A.AddRx(w + " ", Now); }
            }
        }

        private const string CqRep = "OH2BH DE IZ0JNY GM TNX CALL BT UR 599 599 BT OP IVAN BT HW CPY? OH2BH DE IZ0JNY K";
        private const string AnsRep = "R TU UR 599 599 BT OP IVAN BT HW CPY? DL1ABC DE IZ0JNY K";

        [Fact]
        public void Cq_QsoCompleto()
        {
            var r = new Rig();
            r.A.StartCq("CQ CQ DE IZ0JNY IZ0JNY K", r.Now);
            Assert.Equal(new[] { "CQ CQ DE IZ0JNY IZ0JNY K" }, r.Tx);
            Assert.Equal(1, r.A.Step);
            r.Wait(4);
            Assert.Equal(2, r.A.Step);
            r.Hear("IZ0JNY DE OH2BH OH2BH K");
            r.Wait(1);
            Assert.Equal("OH2BH", r.A.Call);
            Assert.Equal(CqRep, r.Tx.Last());
            Assert.Equal(3, r.A.Step);
            r.Wait(4);
            Assert.Equal(4, r.A.Step);
            r.Hear("R IZ0JNY DE OH2BH TNX UR 5NN 5NN BT OP MARTTI QTH HELSINKI BT HW CPY? BK");
            r.Wait(1);
            Assert.Equal("599", r.A.RstRcvd);
            Assert.Equal("MARTTI", r.A.HisName);
            Assert.Equal("HELSINKI", r.A.HisQth);
            Assert.Equal("TNX QSO MARTTI 73 OH2BH DE IZ0JNY EE", r.Tx.Last());
            r.Wait(4);
            Assert.True(r.A.Finished);
            Assert.Equal(new[] { ("OH2BH", "599") }, r.Logged);
            Assert.False(r.A.Running);
            Assert.Equal(3, r.Tx.Count);
        }

        [Fact]
        public void Cq_NessunoRisponde_TreVolteEPoiSiFerma()
        {
            var r = new Rig();
            r.A.StartCq("CQ DE IZ0JNY K", r.Now);
            r.Wait(80);
            Assert.Equal(AutoQso.MaxCalls, r.Tx.Count);
            Assert.All(r.Tx, t => Assert.Equal("CQ DE IZ0JNY K", t));
            Assert.False(r.A.Running);
            Assert.Equal("no-reply", r.A.Why);
        }

        [Fact]
        public void Cq_NominativoIncerto_NonTrasmetteMaAspettaIlDoppioClic()
        {
            var r = new Rig();
            r.A.StartCq("CQ DE IZ0JNY K", r.Now);
            r.Wait(4);
            r.Hear("EA4ZZ");          // una volta sola, non nel database, senza il mio nominativo
            r.Wait(5);
            Assert.Single(r.Tx);
            Assert.Equal("EA4ZZ", r.A.Maybe);
            Assert.True(r.A.CallPicked("EA4ZZ", r.Now));
            Assert.StartsWith("EA4ZZ DE IZ0JNY GM TNX CALL", r.Tx.Last());
        }

        [Fact]
        public void Cq_RapportoNonCapito_AgnUnaVoltaPoiSiFerma()
        {
            var r = new Rig();
            r.A.StartCq("CQ DE IZ0JNY K", r.Now);
            r.Wait(4);
            r.Hear("IZ0JNY DE OH2BH OH2BH K");
            r.Wait(5);
            Assert.Equal(2, r.Tx.Count);
            r.Wait(40);
            Assert.Equal("AGN?", r.Tx.Last());
            r.Wait(40);
            Assert.Equal(3, r.Tx.Count);
            Assert.False(r.A.Running);
            Assert.Equal("no-report", r.A.Why);
            Assert.Empty(r.Logged);
        }

        [Fact]
        public void Risposta_QsoCompleto()
        {
            var r = new Rig();
            r.A.StartAnswer("DL1ABC", r.Now);
            Assert.Equal("DL1ABC DE IZ0JNY IZ0JNY K", r.Tx.Last());
            r.Wait(4);
            r.Hear("IZ0JNY DE DL1ABC GM TNX CALL UR 5NN 5NN BT OP JOHN JOHN QTH LIBERTY NC LIBERTY NC BK");
            r.Wait(3);
            Assert.Equal("R TU JOHN UR 599 599 BT OP IVAN BT HW CPY? DL1ABC DE IZ0JNY K", r.Tx.Last());
            Assert.Equal("LIBERTY NC", r.A.HisQth);
            r.Wait(4);
            Assert.False(r.A.Finished);
            r.Hear("R TU IVAN 73 EE");
            r.Wait(3);
            Assert.Equal("TNX QSO JOHN 73 DL1ABC DE IZ0JNY EE", r.Tx.Last());
            r.Wait(4);
            Assert.True(r.A.Finished);
            Assert.Equal(5, r.A.Step);
            Assert.Equal(new[] { ("DL1ABC", "599") }, r.Logged);
        }

        [Fact]
        public void Risposta_ChiedeCpy_RipetoIlPasso3UnaVolta()
        {
            var r = new Rig();
            r.A.StartAnswer("W3KHG", r.Now);
            r.Wait(4);
            r.Hear("IZ0JNY DE W3KHG GM TNX CALL BT UR 5NN 5NN BT OP JOHN JOHN NQTH LIBERTY NC LIBERTY NC BK");
            r.Wait(3);
            Assert.Equal("JOHN", r.A.HisName);
            Assert.Equal("LIBERTY NC", r.A.HisQth);
            int n = r.Tx.Count;
            r.Wait(4);
            r.Hear("IZ0JNY DE W3KHG CPY? BK");
            r.Wait(3);
            Assert.Equal(n + 1, r.Tx.Count);
            Assert.StartsWith("R TU JOHN UR 599 599", r.Tx.Last());
            r.Wait(4);
            r.Hear("CPY? BK");      // ancora: tocca all'operatore
            r.Wait(3);
            Assert.Equal(n + 1, r.Tx.Count);
            Assert.False(r.A.Running);
        }

        [Fact]
        public void Testi_SegnapostoVuoti_SparisconoConLaParola()
        {
            var a = new AutoQso { MyCall = "IZ0JNY", Rst = "599" };
            a.SetCall("W3KHG", DateTime.UtcNow);
            Assert.Equal("R TU UR 599 599 BT HW CPY? W3KHG DE IZ0JNY K", a.Fill(AutoQso.DefaultAnswerReportText));
            Assert.Equal("R TU UR 599 599 BT OP IVAN QTH ROMA BT HW CPY? W3KHG DE IZ0JNY K", a.Fill("R TU {HISNAME} UR {RST} {RST} BT OP IVAN QTH ROMA BT HW CPY? {CALL} DE {MYCALL} K"));
        }

        [Theory]
        [InlineData("GM TNX CALL UR 5NN 5NN BT OP JOHN JOHN QTH LIBERTY NC LIBERTY NC BK", "JOHN", "LIBERTY NC")]
        [InlineData("UR 599 NAME IS HANS HANS QTH IS BERLIN BERLIN = HW?", "HANS", "BERLIN")]
        [InlineData("UR 579 579 BT NAME ANTONIO QTH ROMA ES RIG IC7300", "ANTONIO", "ROMA")]
        [InlineData("UR 5NN QTH? BK", "", "")]
        public void NomeEQth(string text, string name, string qth) => Assert.Equal((name, qth), AutoQso.NameQth(AutoQso.Words(text)));

        [Fact]
        public void Risposta_LuiLavoraUnAltro_NonRispondo()
        {
            var r = new Rig();
            r.A.StartAnswer("DL1ABC", r.Now);
            r.Wait(4);
            r.Hear("OH2BH OH2BH 5NN TU");
            r.Wait(20);
            // non ha mandato il rapporto finale: ha richiamato
            Assert.DoesNotContain(r.Tx, t => t.Contains("73"));
            Assert.Equal("DL1ABC DE IZ0JNY IZ0JNY K", r.Tx.Last());
        }

        [Fact]
        public void Stop_FermaTutto()
        {
            var r = new Rig();
            r.A.StartCq("CQ DE IZ0JNY K", r.Now);
            r.A.Stop("stop");
            r.Wait(60);
            Assert.Single(r.Tx);
            Assert.False(r.A.Running);
        }

        [Fact]
        public void TestoDuranteIlTx_NonConta()
        {
            var r = new Rig();
            r.A.StartCq("CQ DE IZ0JNY K", r.Now);
            r.A.AddRx("IZ0JNY DE OH2BH OH2BH K ", r.Now);   // mentre trasmetto: ignorato
            r.Wait(20);
            Assert.All(r.Tx, t => Assert.StartsWith("CQ", t));
        }

        [Fact]
        public void Clic_SceltaStazione_NonTrasmette_ePoiVaAvanti()
        {
            var r = new Rig();
            r.A.StartAnswer("DL1ABC", r.Now);
            r.Wait(4);
            // ne sento un altro: un clic, AUTO lavora con lui senza trasmettere
            r.A.SetCall("R85ZKP", r.Now);
            Assert.Single(r.Tx);
            Assert.Equal("R85ZKP", r.A.Call);
            r.Hear("IZ0JNY DE R85ZKP UR 599 599 BK");
            r.Wait(3);
            Assert.Equal("R TU UR 599 599 BT OP IVAN BT HW CPY? R85ZKP DE IZ0JNY K", r.Tx.Last());
            r.Wait(4);
            r.Hear("TU 73");
            r.Wait(6);
            Assert.Equal(new[] { ("R85ZKP", "599") }, r.Logged);
        }

        [Fact]
        public void Clic_DaFermo_PassoUnoChiamaLaStazione()
        {
            var r = new Rig();
            r.A.SetCall("F5MPN", r.Now);
            Assert.Empty(r.Tx);
            Assert.Equal(AutoQso.Flow.Answer, r.A.Mode);
            Assert.True(r.A.DoStep(1, r.Now));
            Assert.Equal("F5MPN DE IZ0JNY IZ0JNY K", r.Tx.Last());
        }

        [Fact]
        public void Passi_RifattiAMano()
        {
            var r = new Rig();
            r.A.StartAnswer("DL1ABC", r.Now);
            r.Wait(4);
            r.Hear("IZ0JNY DE DL1ABC UR 599 599 BK");
            r.Wait(8);
            r.Hear("TU 73 EE");
            r.Wait(8);
            Assert.True(r.A.Finished);
            // lui non ha sentito i saluti: passo 4 di nuovo
            Assert.True(r.A.DoStep(4, r.Now));
            Assert.Equal("TNX QSO 73 DL1ABC DE IZ0JNY EE", r.Tx.Last());
            r.Wait(4);
            Assert.Single(r.Logged);   // già nel log: non si registra due volte
            // passo 3: rapporto, nome e QTH di nuovo
            Assert.True(r.A.DoStep(3, r.Now));
            Assert.Equal(AnsRep, r.Tx.Last());
            // passo 5: log subito, senza trasmettere
            int tx = r.Tx.Count;
            Assert.True(r.A.DoStep(5, r.Now));
            Assert.Equal(tx, r.Tx.Count);
            Assert.Single(r.Logged);
            // passo 1: lo richiamo; passo 2: solo ascolto
            Assert.True(r.A.DoStep(1, r.Now));
            Assert.Equal("DL1ABC DE IZ0JNY IZ0JNY K", r.Tx.Last());
            tx = r.Tx.Count;
            Assert.True(r.A.DoStep(2, r.Now));
            Assert.Equal(tx, r.Tx.Count);
            Assert.True(r.A.Running);
        }

        [Fact]
        public void Passi_Cq_RapportoRifatto()
        {
            var r = new Rig();
            r.A.StartCq("CQ DE IZ0JNY K", r.Now);
            r.Wait(4);
            r.Hear("IZ0JNY DE OH2BH OH2BH K");
            r.Wait(8);
            Assert.Equal(CqRep, r.Tx.Last());
            Assert.True(r.A.DoStep(3, r.Now));
            Assert.Equal(3, r.Tx.Count);
            Assert.Equal(CqRep, r.Tx.Last());
            Assert.True(r.A.DoStep(1, r.Now));
            Assert.Equal("CQ DE IZ0JNY K", r.Tx.Last());
        }

        [Fact]
        public void Passo_SenzaStazione_NonTrasmette()
        {
            var r = new Rig();
            Assert.False(r.A.DoStep(3, r.Now));
            Assert.Empty(r.Tx);
        }

        [Theory]
        [InlineData("R85ZKP", true)]
        [InlineData("F5MPN", true)]
        [InlineData("US5ZCF", true)]
        [InlineData("IZ0JNY/P", true)]
        [InlineData("5NN", false)]
        [InlineData("599", false)]
        [InlineData("TU", false)]
        [InlineData("CQ", false)]
        [InlineData("PSE", false)]
        public void FormaDiNominativo(string w, bool ok) => Assert.Equal(ok, AutoQso.LooksLikeCall(w));

        [Theory]
        [InlineData("UR 5NN TU", "599")]
        [InlineData("RST 579 579", "579")]
        [InlineData("UR 55N", "559")]
        [InlineData("NAME IVAN", "")]
        public void Rapporto(string text, string rst) => Assert.Equal(rst, AutoQso.Report(AutoQso.Words(text)));
    }
}
