namespace DiasHabilesColombia;

/// <summary>
/// Un festivo de Colombia en un año concreto.
/// </summary>
/// <param name="Nombre">Nombre del festivo, por ejemplo "Reyes Magos".</param>
/// <param name="FechaOriginal">Fecha de la celebración antes de aplicar la Ley 51 de 1983.</param>
/// <param name="Fecha">Fecha en que se descansa (la que cuenta para días hábiles).</param>
public sealed record Festivo(string Nombre, DateOnly FechaOriginal, DateOnly Fecha)
{
    /// <summary>
    /// Indica si la Ley 51 de 1983 trasladó el festivo al lunes siguiente.
    /// </summary>
    public bool Trasladado => Fecha != FechaOriginal;
}
