using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Curp;

/// <summary>Validates and decodes Mexican CURP (Clave Unica de Registro de Poblacion) numbers.</summary>
public static class CurpNumber
{
    /// <summary>The length of a CURP.</summary>
    public const int Length = 18;

    private const int PayloadLength = 17;
    private const int FirstWeight = 18;
    private const int Modulus = 10;

    private const int NameLettersEnd = 4;
    private const int SecondCharIndex = 1;
    private const int DateStart = 4;
    private const int DatePartLength = 2;
    private const int MonthStart = 6;
    private const int DayStart = 8;
    private const int SexIndex = 10;
    private const int StateStart = 11;
    private const int StateLength = 2;
    private const int ConsonantsStart = 13;
    private const int ConsonantsEnd = 16;
    private const int DifferentiatorIndex = 16;
    private const int CheckDigitIndex = 17;

    private const int LastMonth = 12;
    private const int TwentiethCenturyBase = 1900;
    private const int TwentyFirstCenturyBase = 2000;

    private const string Vowels = "AEIOU";

    // Official character table: the index is the value. N is 23, the letter N-tilde (U+00D1) is 24, O is 25, Z is 36.
    private static readonly string CheckAlphabet = "0123456789ABCDEFGHIJKLMNÑOPQRSTUVWXYZ";

    /// <summary>Returns true when <paramref name="input"/> is a structurally and arithmetically valid CURP.</summary>
    /// <param name="input">The CURP; surrounding whitespace and letter case are ignored.</param>
    /// <returns>True if valid.</returns>
    public static bool IsValid(string? input) => TryParse(input, out _, out _);

    /// <summary>Tries to validate and decode a CURP.</summary>
    /// <param name="input">The CURP; surrounding whitespace and letter case are ignored.</param>
    /// <param name="info">The decoded record when valid.</param>
    /// <returns>True if valid.</returns>
    public static bool TryParse(string? input, [NotNullWhen(true)] out CurpInfo? info) =>
        TryParse(input, out info, out _);

    /// <summary>Tries to validate and decode a CURP, reporting why it failed.</summary>
    /// <param name="input">The CURP; surrounding whitespace and letter case are ignored.</param>
    /// <param name="info">The decoded record when valid.</param>
    /// <param name="error">The failure reason, or <see cref="CurpError.None"/>.</param>
    /// <returns>True if valid.</returns>
    public static bool TryParse(string? input, [NotNullWhen(true)] out CurpInfo? info, out CurpError error)
    {
        info = null;
        if (string.IsNullOrWhiteSpace(input))
        {
            error = CurpError.Empty;
            return false;
        }

        string curp = input.Trim().ToUpperInvariant();
        error = Check(curp, out info);
        return error == CurpError.None;
    }

    /// <summary>Validates and decodes a CURP, throwing when it is invalid.</summary>
    /// <param name="input">The CURP; surrounding whitespace and letter case are ignored.</param>
    /// <returns>The decoded record.</returns>
    /// <exception cref="CurpFormatException">The CURP is invalid.</exception>
    public static CurpInfo Parse(string? input) =>
        TryParse(input, out CurpInfo? info, out CurpError error) ? info : throw new CurpFormatException(error);

    /// <summary>Computes the check digit for the first 17 characters of a CURP.</summary>
    /// <param name="first17">The first 17 characters, upper case.</param>
    /// <returns>The check digit character, or null if the input is not 17 characters from the CURP alphabet.</returns>
    public static char? ComputeCheckDigit(string? first17)
    {
        if (first17 is null || first17.Length != PayloadLength)
        {
            return null;
        }

        int sum = 0;
        for (int i = 0; i < PayloadLength; i++)
        {
            int value = CheckAlphabet.IndexOf(first17[i]);
            if (value < 0)
            {
                return null;
            }

            sum += value * (FirstWeight - i);
        }

        return (char)('0' + ((Modulus - (sum % Modulus)) % Modulus));
    }

    private static CurpError Check(string curp, out CurpInfo? info)
    {
        info = null;
        if (curp.Length != Length)
        {
            return CurpError.InvalidLength;
        }

        for (int i = 0; i < NameLettersEnd; i++)
        {
            if (!IsUpperLetter(curp[i]))
            {
                return CurpError.InvalidNameLetters;
            }
        }

        char second = curp[SecondCharIndex];
        if (!Vowels.Contains(second) && second != 'X')
        {
            return CurpError.InvalidNameLetters;
        }

        for (int i = DateStart; i < SexIndex; i++)
        {
            if (!char.IsAsciiDigit(curp[i]))
            {
                return CurpError.InvalidBirthDateFormat;
            }
        }

        CurpSex sex;
        switch (curp[SexIndex])
        {
            case 'H':
                sex = CurpSex.Male;
                break;
            case 'M':
                sex = CurpSex.Female;
                break;
            case 'X':
                sex = CurpSex.NonBinary;
                break;
            default:
                return CurpError.InvalidSex;
        }

        string state = curp.Substring(StateStart, StateLength);
        if (!CurpStates.Names.TryGetValue(state, out string? stateName))
        {
            return CurpError.InvalidStateCode;
        }

        for (int i = ConsonantsStart; i < ConsonantsEnd; i++)
        {
            if (!IsUpperLetter(curp[i]) || Vowels.Contains(curp[i]))
            {
                return CurpError.InvalidConsonants;
            }
        }

        char differentiator = curp[DifferentiatorIndex];
        if (!char.IsAsciiDigit(differentiator) && !IsUpperLetter(differentiator))
        {
            return CurpError.InvalidDifferentiator;
        }

        int century = char.IsAsciiDigit(differentiator) ? TwentiethCenturyBase : TwentyFirstCenturyBase;
        int year = century + Number(curp, DateStart);
        int month = Number(curp, MonthStart);
        int day = Number(curp, DayStart);
        if (month < 1 || month > LastMonth || day < 1 || day > DateTime.DaysInMonth(year, month))
        {
            return CurpError.InvalidBirthDate;
        }

        char checkDigit = curp[CheckDigitIndex];
        if (!char.IsAsciiDigit(checkDigit) || ComputeCheckDigit(curp.Substring(0, PayloadLength)) != checkDigit)
        {
            return CurpError.InvalidCheckDigit;
        }

        info = new CurpInfo(
            curp,
            new DateOnly(year, month, day),
            sex,
            state,
            stateName,
            state == CurpStates.BornAbroadCode);
        return CurpError.None;
    }

    private static bool IsUpperLetter(char c) => c is >= 'A' and <= 'Z';

    private static int Number(string s, int start) =>
        int.Parse(s.AsSpan(start, DatePartLength), NumberStyles.None, CultureInfo.InvariantCulture);
}
