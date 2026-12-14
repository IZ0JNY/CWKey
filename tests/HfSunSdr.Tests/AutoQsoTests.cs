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
                    MyCall = "IZ0JNY", Rst = "599",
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
            Assert.Equal("OH2BH DE IZ0JNY UR 599 599 BK", r.Tx.Last());
            Assert.Equal(3, r.A.Step);
            r.Wait(4);
            Assert.Equal(4, r.A.Step);
            r.Hear("BK IZ0JNY UR 5NN 5NN TU");
            r.Wait(1);
            Assert.Equal("599", r.A.RstRcvd);
            Assert.Equal("TU 73 DE IZ0JNY EE", r.Tx.Last());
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
            Assert.Equal("EA4ZZ DE IZ0JNY UR 599 599 BK", r.Tx.Last());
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
            r.Hear("IZ0JNY DE DL1ABC UR 599 599 BK");
            r.Wait(3);
            Assert.Equal("BK R TU UR 599 599 73 DE IZ0JNY EE", r.Tx.Last());
            r.Wait(4);
            Assert.True(r.A.Finished);
            Assert.Equal(new[] { ("DL1ABC", "599") }, r.Logged);
        }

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
            Assert.Equal("BK R TU UR 599 599 73 DE IZ0JNY EE", r.Tx.Last());
            r.Wait(4);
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
            Assert.True(r.A.Finished);
            // lui non ha sentito i saluti: passo 3 di nuovo
            Assert.True(r.A.DoStep(3, r.Now));
            Assert.Equal("BK R TU UR 599 599 73 DE IZ0JNY EE", r.Tx.Last());
            r.Wait(4);
            Assert.Single(r.Logged);   // già nel log: non si registra due volte
            // passo 4: log subito, senza trasmettere
            int tx = r.Tx.Count;
            Assert.True(r.A.DoStep(4, r.Now));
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
            Assert.Equal("OH2BH DE IZ0JNY UR 599 599 BK", r.Tx.Last());
            Assert.True(r.A.DoStep(3, r.Now));
            Assert.Equal(3, r.Tx.Count);
            Assert.Equal("OH2BH DE IZ0JNY UR 599 599 BK", r.Tx.Last());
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
