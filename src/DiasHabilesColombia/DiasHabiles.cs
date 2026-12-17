namespace DiasHabilesColombia;

/// <summary>
/// Operaciones con días hábiles en Colombia.
/// </summary>
public static class DiasHabiles
{
    private static readonly OpcionesDiasHabiles OpcionesPorDefecto = new();

    /// <summary>
    /// Indica si la fecha es día hábil: no es domingo, no es festivo
    /// y, si <see cref="OpcionesDiasHabiles.SabadoEsHabil"/> es false, no es sábado.
    /// </summary>
    public static bool EsDiaHabil(DateOnly fecha, OpcionesDiasHabiles? opciones = null)
    {
        opciones ??= OpcionesPorDefecto;

        if (fecha.DayOfWeek == DayOfWeek.Sunday)
        {
            return false;
        }

        if (fecha.DayOfWeek == DayOfWeek.Saturday && !opciones.SabadoEsHabil)
        {
            return false;
        }

        return !CalendarioColombia.EsFestivo(fecha);
    }

    /// <summary>
    /// Suma días hábiles a una fecha. El conteo empieza el día siguiente a <paramref name="inicio"/>,
    /// porque el día de inicio no es uno de los días del plazo (por ejemplo, los 15 días hábiles
    /// de una PQR, Ley 142 de 1994, art. 158).
    /// Con 0 días devuelve la misma fecha, sin contar nada.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Si <paramref name="dias"/> es negativo.</exception>
    public static DateOnly SumarDiasHabiles(DateOnly inicio, int dias, OpcionesDiasHabiles? opciones = null)
    {
        if (dias < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(dias), dias,
                "La cantidad de días hábiles no puede ser negativa.");
        }

        DateOnly fecha = inicio;
        int contados = 0;

        while (contados < dias)
        {
            fecha = fecha.AddDays(1);

            if (EsDiaHabil(fecha, opciones))
            {
                contados++;
            }
        }

        return fecha;
    }
}
