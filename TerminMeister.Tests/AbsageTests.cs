using TerminMeister.Daten;

namespace TerminMeister.Tests;

public class AbsageTests
{
    [Fact]
    public void MailLink_enthaelt_Termin_und_Absender()
    {
        var termin = new Termin { Email = "praxis@example.com", Beginn = new DateTime(2030, 3, 4, 9, 5, 0) };
        var link = Absage.MailLink(termin, "Anna & Ben");

        Assert.StartsWith("mailto:praxis%40example.com?subject=", link);
        Assert.Equal(2, link.Split('&').Length); // "&" im Namen darf kein neues Feld beginnen
        var text = Uri.UnescapeDataString(link);
        Assert.Contains("Montag, 4. März 2030 um 09:05 Uhr", text);
        Assert.EndsWith("Anna & Ben", text);
    }

    [Theory]
    [InlineData("praxis@example.com", true)]
    [InlineData("", false)]
    [InlineData("praxis", false)]
    [InlineData("Praxis <praxis@example.com>", false)]
    public void IstGueltig(string email, bool erwartet) => Assert.Equal(erwartet, Absage.IstGueltig(email));
}
