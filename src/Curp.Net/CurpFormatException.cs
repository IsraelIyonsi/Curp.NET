namespace Curp;

/// <summary>Thrown by <see cref="CurpNumber.Parse(string?)"/> when a CURP is invalid.</summary>
public sealed class CurpFormatException : FormatException
{
    /// <summary>Initializes a new instance for the given failure reason.</summary>
    /// <param name="error">The validation failure.</param>
    public CurpFormatException(CurpError error)
        : base($"Invalid CURP: {error}.")
    {
        Error = error;
    }

    /// <summary>Gets the validation failure.</summary>
    public CurpError Error { get; }
}
