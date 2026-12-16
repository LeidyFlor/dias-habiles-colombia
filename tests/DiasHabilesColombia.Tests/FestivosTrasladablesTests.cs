namespace DiasHabilesColombia.Tests;

// Comportamiento: Ley 51 de 1983. Si el festivo cae en lunes se queda; si no, pasa al lunes siguiente.
public class FestivosTrasladablesTests
{
    [Theory]
    [InlineData(2026, "San Pedro y San Pablo", 2026, 6, 29)] // 29 jun 2026 es lunes: se queda
    [InlineData(2025, "San Pedro y San Pablo", 2025, 6, 30)] // 29 jun 2025 es domingo: pasa al 30
    [InlineData(2026, "Reyes Magos", 2026, 1, 12)]           // 6 ene 2026 es martes
    [InlineData(2026, "Virgen de Chiquinquirá", 2026, 7, 13)] // 9 jul 2026 es jueves
    public void FestivoTrasladable_QuedaEnLunes(int año, string nombre, int añoEsperado, int mes, int dia)
    {
        Festivo festivo = Assert.Single(CalendarioColombia.ObtenerFestivos(año), f => f.Nombre == nombre);

        Assert.Equal(new DateOnly(añoEsperado, mes, dia), festivo.Fecha);
        Assert.Equal(DayOfWeek.Monday, festivo.Fecha.DayOfWeek);
    }

    [Fact]
    public void FestivoEnLunes_NoSeMarcaComoTrasladado()
    {
        Festivo sanPedro = Assert.Single(CalendarioColombia.ObtenerFestivos(2026), f => f.Nombre == "San Pedro y San Pablo");

        Assert.False(sanPedro.Trasladado);
    }
}
