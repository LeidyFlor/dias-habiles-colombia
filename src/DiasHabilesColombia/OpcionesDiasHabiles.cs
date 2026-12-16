namespace DiasHabilesColombia;

/// <summary>
/// Opciones para decidir qué días cuentan como hábiles.
/// </summary>
public sealed class OpcionesDiasHabiles
{
    /// <summary>
    /// Por defecto el sábado NO cuenta como día hábil.
    /// Cambiar a true si la empresa atiende al público los sábados
    /// (Superservicios, Concepto 735 de 2019: depende del horario de cada prestador).
    /// </summary>
    public bool SabadoEsHabil { get; set; } = false;
}
