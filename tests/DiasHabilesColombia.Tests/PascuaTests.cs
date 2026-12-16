namespace DiasHabilesColombia.Tests;

// Comportamiento: la Pascua en dos años distintos y los festivos que dependen de ella.
public class PascuaTests
{
    [Theory]
    [InlineData(2026, 4, 5)]
    [InlineData(2027, 3, 28)]
    public void CalcularPascua_DevuelveElDomingoCorrecto(int año, int mes, int dia)
    {
        DateOnly pascua = CalendarioColombia.CalcularPascua(año);

        Assert.Equal(new DateOnly(año, mes, dia), pascua);
        Assert.Equal(DayOfWeek.Sunday, pascua.DayOfWeek);
    }

    [Theory]
    [InlineData(2026, "Jueves Santo", 4, 2)]
    [InlineData(2026, "Viernes Santo", 4, 3)]
    [InlineData(2027, "Jueves Santo", 3, 25)]
    [InlineData(2027, "Viernes Santo", 3, 26)]
    public void SemanaSanta_SeCalculaDesdeLaPascua(int año, string nombre, int mes, int dia)
    {
        Festivo festivo = Assert.Single(CalendarioColombia.ObtenerFestivos(año), f => f.Nombre == nombre);

        Assert.Equal(new DateOnly(año, mes, dia), festivo.Fecha);
    }
}
