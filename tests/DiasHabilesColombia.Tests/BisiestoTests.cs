namespace DiasHabilesColombia.Tests;

// Comportamiento: en un año bisiesto (2024) los festivos de la Pascua siguen cayendo en lunes
// y el 29 de febrero es un día normal.
public class BisiestoTests
{
    [Theory]
    [InlineData("Ascensión del Señor", 5, 13)]
    [InlineData("Corpus Christi", 6, 3)]
    [InlineData("Sagrado Corazón", 6, 10)]
    public void FestivoDePascua2024_CaeEnLunes(string nombre, int mes, int dia)
    {
        Assert.Equal(new DateOnly(2024, 3, 31), CalendarioColombia.CalcularPascua(2024));

        Festivo festivo = Assert.Single(CalendarioColombia.ObtenerFestivos(2024), f => f.Nombre == nombre);

        Assert.Equal(new DateOnly(2024, mes, dia), festivo.Fecha);
        Assert.Equal(DayOfWeek.Monday, festivo.Fecha.DayOfWeek);
    }

    [Fact]
    public void VeintinueveDeFebrero2024_EsDiaHabil()
    {
        Assert.True(DiasHabiles.EsDiaHabil(new DateOnly(2024, 2, 29)));
    }
}
