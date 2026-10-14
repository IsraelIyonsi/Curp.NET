# Curp.Net

Zero-dependency validator and decoder for the Mexican **CURP** (Clave Unica de Registro de Poblacion). There was no dedicated CURP validator and decoder on NuGet; this package validates the full structure and check digit of an existing CURP and decodes it into date of birth, sex and state of birth. AOT-compatible, targets .NET 8.

## Install

```
dotnet add package Curp.Net
```

## Usage

```csharp
using Curp;

bool ok = CurpNumber.IsValid("HEGG560427MVZRRL04"); // true

if (CurpNumber.TryParse("HEGG560427MVZRRL04", out CurpInfo? info, out CurpError error))
{
    info.DateOfBirth; // 1956-04-27
    info.Sex;         // CurpSex.Female
    info.StateCode;   // "VZ"
    info.StateName;   // "Veracruz"
    info.BornAbroad;  // false
}
else
{
    Console.WriteLine(error); // e.g. InvalidCheckDigit
}

CurpInfo parsed = CurpNumber.Parse("HEGG560427MVZRRL04"); // throws CurpFormatException when invalid
```

Input is trimmed and upper-cased before validation.

## What it checks

| Position | Content | Rule |
|---|---|---|
| 1-4 | Name letters | Letters; the 2nd is a vowel or X |
| 5-10 | Date of birth, YYMMDD | Real calendar date |
| 11 | Sex | `H` (hombre), `M` (mujer), `X` (no binario) |
| 12-13 | Federal entity | One of the 32 entity codes, or `NE` (born abroad) |
| 14-16 | Internal consonants | Three consonants |
| 17 | Differentiator | Digit means born 1900-1999, letter means born 2000-2099; resolves the century |
| 18 | Check digit | Weighted mod-10 over the first 17 characters |

Check digit: each of the first 17 characters is mapped by its index in the table `0123456789ABCDEFGHIJKLMN`, N-tilde, `OPQRSTUVWXYZ` (A=10, N=23, N-tilde=24, O=25, Z=36), multiplied by weights 18 down to 2, and summed; the digit is `(10 - sum mod 10) mod 10`.

Distinct failures are reported through `CurpError`: `Empty`, `InvalidLength`, `InvalidNameLetters`, `InvalidBirthDateFormat`, `InvalidBirthDate`, `InvalidSex`, `InvalidStateCode`, `InvalidConsonants`, `InvalidDifferentiator`, `InvalidCheckDigit`.

## Scope

This package **validates and decodes** an existing CURP. It does **not generate** a CURP from a person's name: that requires the RENAPO name rules and the inconvenient-words table, and is out of scope. It also does not check that the CURP is registered with RENAPO; use RENAPO's service for that.

## Sources

- Instructivo Normativo para la asignacion de la Clave Unica de Registro de Poblacion, Diario Oficial de la Federacion (2018, modified 2021): https://sidof.segob.gob.mx/notas/5632965
- Spanish Wikipedia, CURP article (sex H/M/X, NE, differentiator rule): https://es.wikipedia.org/wiki/Clave_%C3%9Anica_de_Registro_de_Poblaci%C3%B3n
- python-stdnum `stdnum.mx.curp` (entity codes, alphabet, century rule): https://github.com/arthurdejong/python-stdnum
- fitorec/identidad-curp checksum tests: https://git.mx-os.mx/fitorec/identidad-curp
- validate-curp (npm) README examples: https://www.npmjs.com/package/validate-curp

## License

MIT
