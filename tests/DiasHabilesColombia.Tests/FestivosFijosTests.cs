namespace DiasHabilesColombia.Tests;

// Comportamiento: los festivos fijos se celebran el mismo día, aunque caigan en fin de semana.
public class FestivosFijosTests
{
    [Theory]
    [InlineData(2026, 1, 1, "Año Nuevo")]
    [InlineData(2026, 5, 1, "Día del Trabajo")]
    [InlineData(2026, 7, 20, "Día de la Independencia")]
    [InlineData(2027, 8, 7, "Batalla de Boyacá")] // sábado: no se traslada
    [InlineData(2026, 12, 8, "Inmaculada Concepción")]
    [InlineData(2026, 12, 25, "Navidad")]
    public void FestivoFijo_SeQuedaEnSuFecha(int año, int mes, int dia, string nombre)
    {
        var fecha = new DateOnly(año, mes, dia);

        Festivo festivo = Assert.Single(CalendarioColombia.ObtenerFestivos(año), f => f.Nombre == nombre);

        Assert.Equal(fecha, festivo.Fecha);
        Assert.False(festivo.Trasladado);
        Assert.True(CalendarioColombia.EsFestivo(fecha));
    }
}
