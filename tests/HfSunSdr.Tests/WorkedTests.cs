using System;
using HfSunSdr.Logging;
using HfSunSdr.Settings;
using HfSunSdr.Spots;
using Xunit;

[Collection("Lang")]
public class WorkedTests
{
    [Fact]
    public void ParsesAdifAndGivesStatus()
    {
        var q1 = new Qso { Call = "ik0abc", FrequencyHz = 14_025_000, Name = "Città" };
        var q2 = new Qso { Call = "DL1AA", FrequencyHz = 7_012_000 };
        string adi = Adif.Header + Adif.Record(q1) + "\n" + Adif.Record(q2) + "\n<CALL:5>K1ABC <FREQ:9>21.025000 <EOR>\n";
        string path = System.IO.Path.GetTempFileName();
        System.IO.File.WriteAllText(path, adi);
        var w = new WorkedLog();
        Assert.Equal(3, w.Load(path));
        Assert.Equal(WorkedStatus.Dupe, w.Status("IK0ABC", "20m"));
        Assert.Equal(WorkedStatus.OtherBand, w.Status("ik0abc", "40m"));
        Assert.Equal(WorkedStatus.Dupe, w.Status("K1ABC", "15m"));
        Assert.Equal(WorkedStatus.New, w.Status("OH2BH", "20m"));
        w.Add("OH2BH", "20m");
        Assert.Equal(WorkedStatus.Dupe, w.Status("OH2BH", "20m"));
        Assert.Equal(WorkedStatus.New, new WorkedLog().Status("X", "20m"));
        Assert.Equal(0, new WorkedLog().Load(path + ".missing"));
        System.IO.File.Delete(path);
    }

    [Fact]
    public void SerialFormat()
    {
        var s = new AppSettings { Nr = 7 };
        Assert.Equal("007", s.SerialText());
        s.ContestMode = true;
        Assert.Equal("TT7", s.SerialText());
        s.Nr = 1090; Assert.Equal("1TNT", s.SerialText());
        s.CutNumbers = false; Assert.Equal("1090", s.SerialText());
        s.CqZone = "15"; s.ItuZone = "28";
        Assert.Equal("5NN 15 28", s.Expand("5nn {CQZ} {ITUZ}"));
    }

    [Fact]
    public void MacroFriendlyText()
    {
        HfSunSdr.Lang.English = false;
        var s = new AppSettings { MyCall = "IZ0JNY", Rst = "599", CqZone = "15" };
        Assert.Equal("«NOMINATIVO» DE IZ0JNY 599 «NUMERO» 15 «MIO NOME»", s.ToFriendly("{CALL} DE {MYCALL} {RST} {NR} {CQZ} {NAME}"));
        Assert.Equal("{CALL} DE {MYCALL} 5NN {NR} 15", s.FromFriendly("«nominativo» de iz0jny 5nn «NUMERO» 15"));
        Assert.Equal("CQ IZ0JNY/P", s.FromFriendly("CQ IZ0JNY/P"));
        Assert.Equal(1, new AppSettings { Radio = "mb1" }.RadioIndex);
        Assert.True(new AppSettings { Radio = "mb1", CatEnabled = true }.CatActive);
        Assert.False(new AppSettings { Radio = "sunsdr", CatEnabled = true }.CatActive);
    }

    [Fact]
    public void SupportWindowTiming()
    {
        var now = DateTime.UtcNow;
        var s = new AppSettings { FirstUseUtc = now };
        for (int i = 1; i <= 5; i++) { s.ContestUses = i; Assert.False(s.SupportDue(now)); }
        s.ContestUses = 6; Assert.True(s.SupportDue(now));
        s.ContestUses = 1; Assert.True(s.SupportDue(now.AddDays(31)));
        s.SupportHidden = true; Assert.False(s.SupportDue(now.AddDays(31)));
    }

    [Fact]
    public void PileupPatterns()
    {
        var t = DateTime.UtcNow;
        var p = new Pileup599();
        p.Add(14_025_000, t); p.Add(14_026_000, t);
        Assert.Equal(1000, p.Spacing);
        Assert.Equal(PileupPattern.None, p.Analyze().pattern);
        p.Add(14_027_100, t);
        var a = p.Analyze();
        Assert.Equal(PileupPattern.StepUp, a.pattern);
        Assert.InRange(a.nextHz, 14_028_000, 14_028_300);

        p.Clear();
        p.Add(14_030_000, t); p.Add(14_028_000, t); p.Add(14_026_000, t);
        Assert.Equal(PileupPattern.StepDown, p.Analyze().pattern);

        p.Clear();
        p.Add(14_025_000, t); p.Add(14_027_000, t); p.Add(14_025_100, t); p.Add(14_027_050, t);
        var z = p.Analyze();
        Assert.Equal(PileupPattern.ZigZag, z.pattern);
        Assert.Equal(14_025_100, z.nextHz);

        p.Clear();
        p.Add(14_025_000, t); p.Add(14_025_120, t); p.Add(14_025_000, t);
        Assert.Equal(PileupPattern.Fixed, p.Analyze().pattern);
        // dopo 10 minuti la storia ricomincia
        p.Add(14_030_000, t.AddMinutes(11));
        Assert.Single(p.History);
    }
}

public class PileupDetectorTests
{
    [Fact]
    public void FindsDxWorkingUp()
    {
        var ch = new System.Collections.Generic.List<(long, string, string?)>
        {
            (7_021_660, "9A44A UP 5NN TU 9A44A UP IK0ABC 5NN TU", "IK0ABC"),
            (7_023_100, "DL1AA DL1AA", "DL1AA"), (7_024_000, "OH2BH", "OH2BH"), (7_025_200, "K1ABC K1ABC", "K1ABC"), (7_026_700, "IK0ABC 5NN", "IK0ABC"), (7_027_300, "SP5AA", "SP5AA"),
            (7_010_000, "CQ DE F5XX", "F5XX"),
        };
        var p = HfSunSdr.Spots.PileupDetector.Detect(ch);
        Assert.NotNull(p);
        Assert.Equal(7_021_660, p!.DxHz);
        Assert.True(p.Up);
        Assert.Equal("9A44A", p.DxCall);
        Assert.Equal("IK0ABC", p.LastWorked);
        Assert.Null(HfSunSdr.Spots.PileupDetector.Detect(new System.Collections.Generic.List<(long, string, string?)> { (7_010_000, "CQ DE F5XX", "F5XX"), (7_012_000, "CQ TEST DL1AA", "DL1AA") }));
    }

    [Fact]
        public void RepeatedBeaconBlock_WithoutCall_IsHidden()
        {
            Assert.True(HfSunSdr.Morse.NoiseText.IsNoise("EEXV KWEITEEN STRTUITEEEEXV KWEITEEN STRTUITEEEEXV KWEITEENE"));
            Assert.True(HfSunSdr.Morse.NoiseText.IsNoise("HI DE QO1 0 0 QRA DK 0SB HI DE QO1 0 0 QRA DK 0SB HI DE QO1"));
            // un CQ ripetuto con il nominativo resta
            Assert.False(HfSunSdr.Morse.NoiseText.IsNoise("CQ DE IK0ABC IK0ABC K CQ DE IK0ABC IK0ABC K", hasCall: true));
            Assert.False(HfSunSdr.Morse.NoiseText.IsNoise("CQ TEST DL1XYZ CQ TEST DL1XYZ D CQ TEST"));
        }

        [Fact]
    public void LoneUpInNoise_IsNotAPileup()
    {
        // dalla schermata di Ivan: un «UP» in mezzo a lettere a caso, nessun pile-up vero
        var ch = new System.Collections.Generic.List<(long, string, string?)>
        {
            (10_100_560, "K 3KXWVE 3 5W551AJLN6 BS552 V 55552 JJASB 1Q 553 L0L S 4R/84", "TM4L"),
            (10_101_030, "M5NS TETU N 3 PT EO NN6IFT0? 90Z B6 TNT XH6 6Y EI N ?HV 5N U", null),
            (10_112_000, "NIESATSM O 5N D UP MG S P S0 U ZTEH A UTE MA 08 TUZAHJ OHTT", "EI6FR"),
            (10_112_940, "AO8SK A KO8SC KO8SC RR 5NNT 161EE", "KO8SC"),
            (10_113_080, "I 6FR EI6FREI6FR EI6FR EI6FR EI6FR EIBFR DE JH1IFS T EIBFR", "EI6FR"),
        };
        Assert.Null(HfSunSdr.Spots.PileupDetector.Detect(ch));
    }
}

namespace HfSunSdr.Tests
{
    public class NoiseTextTests
    {
        [Xunit.Theory]
        [Xunit.InlineData("I EI EEE EE IE EE")]
        [Xunit.InlineData("ES E E EEI EE EI I E EE E E E EE EEI E EEE I E I IE IE IE IE")]
        [Xunit.InlineData("N A T TIE")]
        [Xunit.InlineData("T T M T")]
        [Xunit.InlineData("ESIESIESIESIEDIESIESIESIESIEDIESIESIESIESIEDIESI E I E E SIE")]
        [Xunit.InlineData("ISNEINUNSNSNSNUNSNSNSNSNSNSNSNSNSNSNUNSNSNSNSNSNSNSNSNI E ET")]
        [Xunit.InlineData("T D A *E T")]
        [Xunit.InlineData("UN M")]
        [Xunit.InlineData("I I I I E EE EI UE E E IE EE E EE E EE ES I E I E EEE EI E E")]
        public void Noise_IsHidden(string t) => Xunit.Assert.True(HfSunSdr.Morse.NoiseText.IsNoise(t));

        [Xunit.Theory]
        [Xunit.InlineData("CQ DE IK0ABC IK0ABC K")]
        [Xunit.InlineData("R TU 5NN")]
        [Xunit.InlineData("WK 9N CALL AGN CALL KN")]
        [Xunit.InlineData("TKT DF3T DUE3KT J RRROK5NNNE")]
        [Xunit.InlineData("SM5ANA TEST")]
        [Xunit.InlineData("TNX ES 73")]
        [Xunit.InlineData("M0 TKS TSSO BT 73")]
        [Xunit.InlineData("K R7OIT R7OITDEF8GGVGETSUR55TE 55N 55N OP MISHO MISHO HW?BK")]
        [Xunit.InlineData("RQ CQ CQ CQ CQ CQ DE G0 GSY G0 G0GSY G0 GSY PSE K ME")]
        public void RealText_IsKept(string t) => Xunit.Assert.False(HfSunSdr.Morse.NoiseText.IsNoise(t));

        [Xunit.Fact]
        public void ShortWithCall_IsKept() => Xunit.Assert.False(HfSunSdr.Morse.NoiseText.IsNoise("R TU", hasCall: true));

        [Xunit.Fact]
        public void BogusCallInNoise_IsHidden() => Xunit.Assert.True(HfSunSdr.Morse.NoiseText.IsNoise("* T *S S EE E E  T G E EAE ET E E EEN N A T T M", hasCall: true));
    }
}
