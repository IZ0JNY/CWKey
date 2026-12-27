using HfSunSdr.Update;
using Xunit;

public class DonorsTests
{
    [Fact]
    public void ParseSkipsCommentsAndBlankLines()
    {
        var l = Donors.Parse("# commento\nAntonio I0NUM\n\n  Claudio IK0ZIO  \r\n");
        Assert.Equal(new[] { "Antonio I0NUM", "Claudio IK0ZIO" }, l);
    }

    [Fact]
    public void ParseRejectsEmptyOrHtml()
    {
        Assert.Null(Donors.Parse("# solo commenti\n\n"));
        Assert.Null(Donors.Parse("<html>404</html>"));
        Assert.Null(Donors.Parse(null));
    }
}
