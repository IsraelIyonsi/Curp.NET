namespace Curp;

/// <summary>The decoded content of a valid CURP.</summary>
/// <param name="Value">The normalized (upper-case, trimmed) 18-character CURP.</param>
/// <param name="DateOfBirth">The date of birth, with the century resolved from the differentiator.</param>
/// <param name="Sex">The sex marker.</param>
/// <param name="StateCode">The two-letter federal entity code, or NE for born abroad.</param>
/// <param name="StateName">A friendly ASCII name for the federal entity.</param>
/// <param name="BornAbroad">True when the entity code is NE (nacido en el extranjero).</param>
public sealed record CurpInfo(
    string Value,
    DateOnly DateOfBirth,
    CurpSex Sex,
    string StateCode,
    string StateName,
    bool BornAbroad);
