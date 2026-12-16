using System.Collections.Concurrent;

namespace DiasHabilesColombia;

/// <summary>
/// Calcula los festivos de Colombia para cualquier año desde 1984.
/// </summary>
public static class CalendarioColombia
{
    /// <summary>
    /// Primer año soportado. La Ley 51 de 1983 (traslado de festivos al lunes) aplica desde 1984.
    /// </summary>
    public const int AñoMinimo = 1984;

    /// <summary>
    /// Último año soportado: el máximo que admite <see cref="DateOnly"/>.
    /// </summary>
    public const int AñoMaximo = 9999;

    /// <summary>
    /// Primer año con el festivo de la Virgen de Chiquinquirá (Ley 2578 de 2026).
    /// </summary>
    public const int AñoInicioChiquinquira = 2026;

    // Guarda los festivos ya calculados para no repetir el cálculo en cada día.
    private static readonly ConcurrentDictionary<int, IReadOnlyList<Festivo>> Cache = new();

    /// <summary>
    /// Calcula el Domingo de Pascua con el algoritmo gregoriano anónimo (Meeus/Jones/Butcher).
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Si el año está fuera de 1984 a 9999.</exception>
    public static DateOnly CalcularPascua(int año)
    {
        ValidarAño(año);

        int a = año % 19, b = año / 100, c = año % 100;
        int d = b / 4, e = b % 4, f = (b + 8) / 25, g = (b - f + 1) / 3;
        int h = (19 * a + b - d - g + 15) % 30;
        int i = c / 4, k = c % 4;
        int l = (32 + 2 * e + 2 * i - h - k) % 7;
        int m = (a + 11 * h + 22 * l) / 451;
        int mes = (h + l - 7 * m + 114) / 31;
        int dia = (h + l - 7 * m + 114) % 31 + 1;

        return new DateOnly(año, mes, dia);
    }

    /// <summary>
    /// Devuelve todos los festivos del año, ordenados por fecha.
    /// Si dos festivos caen el mismo día (como en 2025), se devuelven los dos.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Si el año está fuera de 1984 a 9999.</exception>
    public static IReadOnlyList<Festivo> ObtenerFestivos(int año)
    {
        ValidarAño(año);
        return Cache.GetOrAdd(año, CalcularFestivos);
    }

    /// <summary>
    /// Indica si la fecha es festivo en Colombia.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Si el año de la fecha es anterior a 1984.</exception>
    public static bool EsFestivo(DateOnly fecha)
    {
        foreach (Festivo festivo in ObtenerFestivos(fecha.Year))
        {
            if (festivo.Fecha == fecha)
            {
                return true;
            }
        }

        return false;
    }

    private static IReadOnlyList<Festivo> CalcularFestivos(int año)
    {
        var festivos = new List<Festivo>();
        DateOnly pascua = CalcularPascua(año);

        // Festivos fijos: se celebran el mismo día aunque caigan en fin de semana.
        AgregarFijo(festivos, "Año Nuevo", new DateOnly(año, 1, 1));
        AgregarFijo(festivos, "Jueves Santo", pascua.AddDays(-3));
        AgregarFijo(festivos, "Viernes Santo", pascua.AddDays(-2));
        AgregarFijo(festivos, "Día del Trabajo", new DateOnly(año, 5, 1));
        AgregarFijo(festivos, "Día de la Independencia", new DateOnly(año, 7, 20));
        AgregarFijo(festivos, "Batalla de Boyacá", new DateOnly(año, 8, 7));
        AgregarFijo(festivos, "Inmaculada Concepción", new DateOnly(año, 12, 8));
        AgregarFijo(festivos, "Navidad", new DateOnly(año, 12, 25));

        // Festivos de la Ley 51 de 1983: si no caen en lunes, pasan al lunes siguiente.
        AgregarTrasladable(festivos, "Reyes Magos", new DateOnly(año, 1, 6));
        AgregarTrasladable(festivos, "San José", new DateOnly(año, 3, 19));
        AgregarTrasladable(festivos, "San Pedro y San Pablo", new DateOnly(año, 6, 29));
        AgregarTrasladable(festivos, "Asunción de la Virgen", new DateOnly(año, 8, 15));
        AgregarTrasladable(festivos, "Día de la Raza", new DateOnly(año, 10, 12));
        AgregarTrasladable(festivos, "Todos los Santos", new DateOnly(año, 11, 1));
        AgregarTrasladable(festivos, "Independencia de Cartagena", new DateOnly(año, 11, 11));

        // Ley 2578 de 2026. Está demandada ante la Corte Constitucional:
        // si la Corte la anula, hay que quitar este festivo y publicar una nueva versión.
        if (año >= AñoInicioChiquinquira)
        {
            AgregarTrasladable(festivos, "Virgen de Chiquinquirá", new DateOnly(año, 7, 9));
        }

        // Festivos que dependen de la Pascua. Al sumar estos días ya caen en lunes,
        // por eso la fecha original es el jueves o viernes de la celebración religiosa.
        AgregarDesdePascua(festivos, "Ascensión del Señor", pascua, 39, 43);
        AgregarDesdePascua(festivos, "Corpus Christi", pascua, 60, 64);
        AgregarDesdePascua(festivos, "Sagrado Corazón", pascua, 68, 71);

        return festivos
            .OrderBy(festivo => festivo.Fecha)
            .ThenBy(festivo => festivo.FechaOriginal)
            .ToList()
            .AsReadOnly();
    }

    private static void AgregarFijo(List<Festivo> festivos, string nombre, DateOnly fecha)
    {
        festivos.Add(new Festivo(nombre, fecha, fecha));
    }

    private static void AgregarTrasladable(List<Festivo> festivos, string nombre, DateOnly fecha)
    {
        festivos.Add(new Festivo(nombre, fecha, SiguienteLunes(fecha)));
    }

    private static void AgregarDesdePascua(List<Festivo> festivos, string nombre, DateOnly pascua,
        int diasCelebracion, int diasFestivo)
    {
        festivos.Add(new Festivo(nombre, pascua.AddDays(diasCelebracion), pascua.AddDays(diasFestivo)));
    }

    // Devuelve la misma fecha si ya es lunes; si no, el lunes siguiente.
    private static DateOnly SiguienteLunes(DateOnly fecha)
    {
        int diasHastaLunes = ((int)DayOfWeek.Monday - (int)fecha.DayOfWeek + 7) % 7;
        return fecha.AddDays(diasHastaLunes);
    }

    private static void ValidarAño(int año)
    {
        if (año < AñoMinimo || año > AñoMaximo)
        {
            throw new ArgumentOutOfRangeException(nameof(año), año,
                $"El año debe estar entre {AñoMinimo} y {AñoMaximo}. " +
                "Antes de 1984 no aplicaba la Ley 51 de 1983.");
        }
    }
}
