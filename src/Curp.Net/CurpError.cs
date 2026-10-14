namespace Curp;

/// <summary>The reason a CURP failed validation.</summary>
public enum CurpError
{
    /// <summary>The CURP is valid.</summary>
    None = 0,

    /// <summary>The input was null, empty or whitespace.</summary>
    Empty,

    /// <summary>The input is not exactly 18 characters long.</summary>
    InvalidLength,

    /// <summary>The name letters (positions 1 to 4) are not letters, or the second character is not a vowel or X.</summary>
    InvalidNameLetters,

    /// <summary>The birth date block (positions 5 to 10) is not six digits.</summary>
    InvalidBirthDateFormat,

    /// <summary>The birth date block is not a real calendar date.</summary>
    InvalidBirthDate,

    /// <summary>The sex character (position 11) is not H, M or X.</summary>
    InvalidSex,

    /// <summary>The federal entity code (positions 12 and 13) is not one of the 32 entities or NE.</summary>
    InvalidStateCode,

    /// <summary>The internal consonants (positions 14 to 16) are not three consonants.</summary>
    InvalidConsonants,

    /// <summary>The differentiator (position 17) is not a digit or a letter.</summary>
    InvalidDifferentiator,

    /// <summary>The check digit (position 18) is not a digit or does not match the computed value.</summary>
    InvalidCheckDigit,
}
