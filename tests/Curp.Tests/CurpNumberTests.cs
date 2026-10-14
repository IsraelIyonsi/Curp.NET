using Curp;

namespace Curp.Tests;

// Check-digit algorithm (RENAPO Instructivo Normativo): table 0123456789ABCDEFGHIJKLMN(N-tilde)OPQRSTUVWXYZ,
// value = index (A=10 ... N=23, N-tilde=24, O=25 ... Z=36); weights 18 down to 2 over the first 17 characters;
// check digit = (10 - (sum mod 10)) mod 10.
//
// Hand computation 1: SABC560626MDFLRN0 (published check digit 1). value*weight per character:
//   S=29*18=522  A=10*17=170  B=11*16=176  C=12*15=180  5*14=70  6*13=78  0*12=0  6*11=66  2*10=20  6*9=54
//   M=22*8=176   D=13*7=91    F=15*6=90    L=21*5=105  R=28*4=112  N=23*3=69  0*2=0
//   sum = 1979; 1979 mod 10 = 9; (10 - 9) mod 10 = 1. Matches the published digit.
//
// Hand computation 2: HEGG560427MVZRRL0 (published check digit 4):
//   H=17*18=306  E=14*17=238  G=16*16=256  G=16*15=240  5*14=70  6*13=78  0*12=0  4*11=44  2*10=20  7*9=63
//   M=22*8=176   V=32*7=224   Z=36*6=216   R=28*5=140   R=28*4=112  L=21*3=63  0*2=0
//   sum = 2246; 2246 mod 10 = 6; (10 - 6) mod 10 = 4. Matches the published digit.
//
// Vector sources:
//   HEGG560427MVZRRL04  python-stdnum test suite (stdnum.mx.curp)
//   LORX350217HNEPDV08, SABC560626MDFLRN01  fitorec/identidad-curp (checksum tests)
//   RACW050729MMCSHNA2  Spanish Wikipedia, article on the CURP
//   MOTR930411HJCRMN03  validate-curp (npm) README; its README also lists the bad-date, XX-state and
//                       wrong-check-digit negatives used below
public class CurpNumberTests
{
    public static TheoryData<string, string, int, int, int, CurpSex, string, string, bool> ValidVectors => new()
    {
        { "HEGG560427MVZRRL04", "HEGG560427MVZRRL04", 1956, 4, 27, CurpSex.Female, "VZ", "Veracruz", false },
        { "LORX350217HNEPDV08", "LORX350217HNEPDV08", 1935, 2, 17, CurpSex.Male, "NE", "Nacido en el Extranjero", true },
        { "SABC560626MDFLRN01", "SABC560626MDFLRN01", 1956, 6, 26, CurpSex.Female, "DF", "Ciudad de Mexico", false },
        { "RACW050729MMCSHNA2", "RACW050729MMCSHNA2", 2005, 7, 29, CurpSex.Female, "MC", "Estado de Mexico", false },
        { "MOTR930411HJCRMN03", "MOTR930411HJCRMN03", 1993, 4, 11, CurpSex.Male, "JC", "Jalisco", false },
        { "  motr930411hjcrmn03 ", "MOTR930411HJCRMN03", 1993, 4, 11, CurpSex.Male, "JC", "Jalisco", false },
    };

    [Theory]
    [MemberData(nameof(ValidVectors))]
    public void Decodes_published_vectors(
        string input, string value, int year, int month, int day, CurpSex sex, string code, string name, bool abroad)
    {
        Assert.True(CurpNumber.IsValid(input));
        CurpInfo info = CurpNumber.Parse(input);
        Assert.Equal(value, info.Value);
        Assert.Equal(new DateOnly(year, month, day), info.DateOfBirth);
        Assert.Equal(sex, info.Sex);
        Assert.Equal(code, info.StateCode);
        Assert.Equal(name, info.StateName);
        Assert.Equal(abroad, info.BornAbroad);
    }

    // Synthetic cases (check digits hand-verified with an independent script, not the library):
    // X sex per RENAPO non-binary rollout, 2000 leap day with letter differentiator, 1900 non-leap with digit.
    [Theory]
    [InlineData("HEGG560427XVZRRL08", 1956, 4, 27, CurpSex.NonBinary)]
    [InlineData("HEGG000229MVZRRLA6", 2000, 2, 29, CurpSex.Female)]
    public void Decodes_synthetic_valid(string input, int year, int month, int day, CurpSex sex)
    {
        CurpInfo info = CurpNumber.Parse(input);
        Assert.Equal(new DateOnly(year, month, day), info.DateOfBirth);
        Assert.Equal(sex, info.Sex);
    }

    [Theory]
    [InlineData("HEGG560427MVZRRL05", CurpError.InvalidCheckDigit)]
    [InlineData("MOTR930411HJCRMN09", CurpError.InvalidCheckDigit)]
    [InlineData("HEGG560427MVZRRL0A", CurpError.InvalidCheckDigit)]
    [InlineData("MOTR930411HXXRMN03", CurpError.InvalidStateCode)]
    [InlineData("MOTR935511HJCRMN03", CurpError.InvalidBirthDate)]
    [InlineData("HEGG000229MVZRRL06", CurpError.InvalidBirthDate)]
    [InlineData("HEGG561327MVZRRL04", CurpError.InvalidBirthDate)]
    [InlineData("MOTR930411ZJCRMN03", CurpError.InvalidSex)]
    [InlineData("MOTR930411FJCRMN03", CurpError.InvalidSex)]
    [InlineData("MOTR930411HJCRMN0", CurpError.InvalidLength)]
    [InlineData("MOTR930411HJCRMN033", CurpError.InvalidLength)]
    [InlineData("MOTR93O411HJCRMN03", CurpError.InvalidBirthDateFormat)]
    [InlineData("MO1R930411HJCRMN03", CurpError.InvalidNameLetters)]
    [InlineData("MOTR930411HJCAMN03", CurpError.InvalidConsonants)]
    [InlineData("MOTR930411HJC1MN03", CurpError.InvalidConsonants)]
    [InlineData("MBTR930411HJCRMN03", CurpError.InvalidNameLetters)]
    [InlineData("M0TR930411HJCRMN03", CurpError.InvalidNameLetters)]
    [InlineData("MOTR930411HJCRMN-3", CurpError.InvalidDifferentiator)]
    [InlineData("This is not a CURP", CurpError.InvalidNameLetters)]
    [InlineData("", CurpError.Empty)]
    [InlineData("   ", CurpError.Empty)]
    [InlineData(null, CurpError.Empty)]
    public void Rejects_with_distinct_reason(string? input, CurpError expected)
    {
        Assert.False(CurpNumber.IsValid(input));
        Assert.False(CurpNumber.TryParse(input, out CurpInfo? info, out CurpError error));
        Assert.Null(info);
        Assert.Equal(expected, error);
        CurpFormatException ex = Assert.Throws<CurpFormatException>(() => CurpNumber.Parse(input));
        Assert.Equal(expected, ex.Error);
    }

    [Fact]
    public void Every_federal_entity_is_accepted_and_unknown_codes_rejected()
    {
        string[] codes =
        [
            "AS", "BC", "BS", "CC", "CL", "CM", "CS", "CH", "DF", "DG", "GT", "GR", "HG", "JC", "MC", "MN", "MS",
            "NT", "NL", "OC", "PL", "QT", "QR", "SP", "SL", "SR", "TC", "TS", "TL", "VZ", "YN", "ZS", "NE",
        ];
        Assert.Equal(33, codes.Length);
        foreach (string code in codes)
        {
            string payload = "HEGG560427M" + code + "RRL0";
            char digit = CurpNumber.ComputeCheckDigit(payload)!.Value;
            CurpInfo info = CurpNumber.Parse(payload + digit);
            Assert.Equal(code, info.StateCode);
            Assert.Equal(code == "NE", info.BornAbroad);
        }

        foreach (string bad in new[] { "XX", "AA", "ZZ", "DC", "EM" })
        {
            string payload = "HEGG560427M" + bad + "RRL0";
            char digit = CurpNumber.ComputeCheckDigit(payload)!.Value;
            Assert.False(CurpNumber.TryParse(payload + digit, out _, out CurpError error));
            Assert.Equal(CurpError.InvalidStateCode, error);
        }
    }

    [Theory]
    [InlineData("SABC560626MDFLRN0", '1')]
    [InlineData("HEGG560427MVZRRL0", '4')]
    [InlineData("LORX350217HNEPDV0", '8')]
    [InlineData("RACW050729MMCSHNA", '2')]
    [InlineData("MOTR930411HJCRMN0", '3')]
    public void Computes_check_digit(string first17, char expected) =>
        Assert.Equal(expected, CurpNumber.ComputeCheckDigit(first17));

    [Theory]
    [InlineData(null)]
    [InlineData("SHORT")]
    [InlineData("SABC560626MDFLRN0!")]
    [InlineData("SABC560626MDFLRN-")]
    public void Check_digit_rejects_bad_payloads(string? input) =>
        Assert.Null(CurpNumber.ComputeCheckDigit(input));

    [Fact]
    public void N_tilde_in_table_is_the_real_letter_with_value_24()
    {
        // Payload with the real U+00D1 at the weight-18 position: 24*18 = 432 contributes only to the sum.
        string withTilde = "Ñ" + "ABC560626MDFLRN0";
        string withN = "N" + "ABC560626MDFLRN0";
        char? tilde = CurpNumber.ComputeCheckDigit(withTilde);
        char? plainN = CurpNumber.ComputeCheckDigit(withN);
        Assert.NotNull(tilde);
        Assert.NotNull(plainN);
        // N=23, N-tilde=24: the difference of 18 in the sum shifts the digit by 2 (mod 10).
        Assert.Equal((plainN!.Value - '0' + 10 - 8) % 10, tilde!.Value - '0');
    }
}
