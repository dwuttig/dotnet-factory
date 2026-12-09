using App.Server.Application;

namespace App.Server.Application.Tests;

public class AmountInWordsConverterTests
{
    private readonly AmountInWordsConverter _converter = new();

    [TestCase("1,20", "one dollar and twenty cents")]
    [TestCase("1.20", "one dollar and twenty cents")]
    [TestCase(" 1,20 ", "one dollar and twenty cents")]
    [TestCase("1,20\n", "one dollar and twenty cents")]
    [TestCase("0,01", "zero dollars and one cent")]
    [TestCase("0,00", "zero dollars")]
    [TestCase("0,2", "zero dollars and twenty cents")]
    [TestCase("2,00", "two dollars")]
    [TestCase("2", "two dollars")]
    [TestCase("21,05", "twenty-one dollars and five cents")]
    [TestCase("101", "one hundred one dollars")]
    [TestCase("1000", "one thousand dollars")]
    [TestCase("1234567,89", "one million two hundred thirty-four thousand five hundred sixty-seven dollars and eighty-nine cents")]
    [TestCase("999999999,99", "nine hundred ninety-nine million nine hundred ninety-nine thousand nine hundred ninety-nine dollars and ninety-nine cents")]
    public void Convert_English_ReturnsWords(string amount, string expected) =>
        Assert.That(_converter.Convert(amount, "en"), Is.EqualTo(expected));

    [TestCase("1,20", "ein Euro und zwanzig Cent")]
    [TestCase("1.20", "ein Euro und zwanzig Cent")]
    [TestCase("0,01", "null Euro und ein Cent")]
    [TestCase("0,00", "null Euro")]
    [TestCase("2,00", "zwei Euro")]
    [TestCase("21,05", "einundzwanzig Euro und fünf Cent")]
    [TestCase("16,17", "sechzehn Euro und siebzehn Cent")]
    [TestCase("101", "einhunderteins Euro")]
    [TestCase("1000", "eintausend Euro")]
    [TestCase("21001", "einundzwanzigtausendeins Euro")]
    [TestCase("1001", "eintausendeins Euro")]
    [TestCase("100000", "einhunderttausend Euro")]
    [TestCase("1000000", "eine Million Euro")]
    [TestCase("1000001", "eine Million eins Euro")]
    [TestCase("1001000", "eine Million eintausend Euro")]
    [TestCase("2000001", "zwei Millionen eins Euro")]
    [TestCase("101000000", "einhunderteine Millionen Euro")]
    [TestCase("21000000", "einundzwanzig Millionen Euro")]
    [TestCase("2000000", "zwei Millionen Euro")]
    [TestCase("1234567,89", "eine Million zweihundertvierunddreißigtausendfünfhundertsiebenundsechzig Euro und neunundachtzig Cent")]
    [TestCase("999999999,99", "neunhundertneunundneunzig Millionen neunhundertneunundneunzigtausendneunhundertneunundneunzig Euro und neunundneunzig Cent")]
    public void Convert_German_ReturnsWords(string amount, string expected) =>
        Assert.That(_converter.Convert(amount, "de"), Is.EqualTo(expected));

    [TestCase("1000000000")]
    [TestCase("-1")]
    [TestCase("1,234")]
    [TestCase("1.000,00")]
    [TestCase("1,")]
    [TestCase(",5")]
    [TestCase("abc")]
    [TestCase("١")]
    [TestCase("1 ,20")]
    [TestCase(" ")]
    [TestCase("")]
    public void Convert_InvalidAmount_Throws(string amount) =>
        Assert.That(() => _converter.Convert(amount, "en"), Throws.ArgumentException);

    [Test]
    public void Convert_UnknownLanguage_Throws() =>
        Assert.That(() => _converter.Convert("1", "fr"), Throws.ArgumentException.With.Message.Contains("fr"));

    [Test]
    public void Languages_Always_EnglishThenGerman() =>
        Assert.That(_converter.Languages, Is.EqualTo(new[] { ("en", "English"), ("de", "German") }));
}
