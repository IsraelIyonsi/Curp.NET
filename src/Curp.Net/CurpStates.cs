namespace Curp;

internal static class CurpStates
{
    internal const string BornAbroadCode = "NE";

    internal static readonly IReadOnlyDictionary<string, string> Names =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["AS"] = "Aguascalientes",
            ["BC"] = "Baja California",
            ["BS"] = "Baja California Sur",
            ["CC"] = "Campeche",
            ["CL"] = "Coahuila",
            ["CM"] = "Colima",
            ["CS"] = "Chiapas",
            ["CH"] = "Chihuahua",
            ["DF"] = "Ciudad de Mexico",
            ["DG"] = "Durango",
            ["GT"] = "Guanajuato",
            ["GR"] = "Guerrero",
            ["HG"] = "Hidalgo",
            ["JC"] = "Jalisco",
            ["MC"] = "Estado de Mexico",
            ["MN"] = "Michoacan",
            ["MS"] = "Morelos",
            ["NT"] = "Nayarit",
            ["NL"] = "Nuevo Leon",
            ["OC"] = "Oaxaca",
            ["PL"] = "Puebla",
            ["QT"] = "Queretaro",
            ["QR"] = "Quintana Roo",
            ["SP"] = "San Luis Potosi",
            ["SL"] = "Sinaloa",
            ["SR"] = "Sonora",
            ["TC"] = "Tabasco",
            ["TS"] = "Tamaulipas",
            ["TL"] = "Tlaxcala",
            ["VZ"] = "Veracruz",
            ["YN"] = "Yucatan",
            ["ZS"] = "Zacatecas",
            [BornAbroadCode] = "Nacido en el Extranjero",
        };
}
