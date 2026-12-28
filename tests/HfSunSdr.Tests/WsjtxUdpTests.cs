using System;
using System.Buffers.Binary;
using System.Text;
using HfSunSdr.Logging;
using Xunit;

namespace HfSunSdr.Tests
{
    public class WsjtxUdpTests
    {
        private sealed class Reader
        {
            private readonly byte[] _b; private int _p;
            public Reader(byte[] b) { _b = b; }
            public uint U32() { uint v = BinaryPrimitives.ReadUInt32BigEndian(_b.AsSpan(_p)); _p += 4; return v; }
            public long I64() { long v = BinaryPrimitives.ReadInt64BigEndian(_b.AsSpan(_p)); _p += 8; return v; }
            public ulong U64() { ulong v = BinaryPrimitives.ReadUInt64BigEndian(_b.AsSpan(_p)); _p += 8; return v; }
            public byte U8() => _b[_p++];
            public string Utf8() { uint n = U32(); var s = Encoding.UTF8.GetString(_b, _p, (int)n); _p += (int)n; return s; }
            public DateTime When() { long jd = I64(); uint ms = U32(); Assert.Equal(1, U8()); return new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddDays(jd - 2440588).AddMilliseconds(ms); }
            public bool End => _p == _b.Length;
        }

        private static Qso Sample() => new()
        {
            Call = "IK0ABC", StartUtc = new DateTime(2026, 11, 28, 8, 30, 5, DateTimeKind.Utc), EndUtc = new DateTime(2026, 11, 28, 8, 33, 0, DateTimeKind.Utc),
            FrequencyHz = 7_025_040, RstSent = "599", RstRcvd = "579", StationCall = "IZ0JNY",
        };

        [Fact]
        public void Logged_ADIF_come_WSJTX()
        {
            var r = new Reader(WsjtxUdp.LoggedAdif(Sample()));
            Assert.Equal(0xADBCCBDAu, r.U32());
            Assert.Equal(2u, r.U32());
            Assert.Equal(12u, r.U32());
            Assert.Equal("CWKey", r.Utf8());
            string adif = r.Utf8();
            Assert.True(r.End);
            Assert.Contains("<EOH>", adif);
            Assert.Contains("<CALL:6>IK0ABC", adif);
            Assert.EndsWith("<EOR>", adif);
        }

        [Fact]
        public void QSO_Logged_come_WSJTX()
        {
            var r = new Reader(WsjtxUdp.QsoLogged(Sample()));
            Assert.Equal(0xADBCCBDAu, r.U32()); r.U32();
            Assert.Equal(5u, r.U32());
            Assert.Equal("CWKey", r.Utf8());
            Assert.Equal(new DateTime(2026, 11, 28, 8, 33, 0, DateTimeKind.Utc), r.When());
            Assert.Equal("IK0ABC", r.Utf8());
            Assert.Equal("", r.Utf8());
            Assert.Equal(7_025_040ul, r.U64());
            Assert.Equal("CW", r.Utf8());
            Assert.Equal("599", r.Utf8());
            Assert.Equal("579", r.Utf8());
            r.Utf8(); r.Utf8(); r.Utf8();
            Assert.Equal(new DateTime(2026, 11, 28, 8, 30, 5, DateTimeKind.Utc), r.When());
            Assert.Equal("IZ0JNY", r.Utf8());
            Assert.Equal("IZ0JNY", r.Utf8());
            r.Utf8(); r.Utf8(); r.Utf8(); r.Utf8();
            Assert.True(r.End);
        }

        [Fact]
        public void Status_porta_il_nominativo()
        {
            var r = new Reader(WsjtxUdp.Status(7_025_000, "ik0abc", "IZ0JNY"));
            Assert.Equal(0xADBCCBDAu, r.U32()); Assert.Equal(2u, r.U32()); Assert.Equal(1u, r.U32());
            Assert.Equal("CWKey", r.Utf8());
            Assert.Equal(7_025_000ul, r.U64());
            Assert.Equal("CW", r.Utf8());
            Assert.Equal("IK0ABC", r.Utf8());
            Assert.Equal("", r.Utf8()); Assert.Equal("CW", r.Utf8());
            Assert.Equal(0, r.U8()); Assert.Equal(0, r.U8()); Assert.Equal(0, r.U8());
            Assert.Equal(0u, r.U32()); Assert.Equal(0u, r.U32());
            Assert.Equal("IZ0JNY", r.Utf8());
            Assert.Equal("", r.Utf8()); Assert.Equal("", r.Utf8());
            Assert.Equal(0, r.U8()); Assert.Equal("", r.Utf8()); Assert.Equal(0, r.U8()); Assert.Equal(0, r.U8());
            Assert.Equal(uint.MaxValue, r.U32()); Assert.Equal(uint.MaxValue, r.U32());
            Assert.Equal("CWKey", r.Utf8()); Assert.Equal("", r.Utf8());
            Assert.True(r.End);
        }
    }
}
