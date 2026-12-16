namespace DiasHabilesColombia.Tests;

// Comportamiento: casos de borde al contar días hábiles y al pedir festivos.
public class CasosDeBordeTests
{
    [Theory]
    [InlineData(2026, 7, 17, 2026, 7, 21)]   // viernes; el lunes 20 de julio es festivo
    [InlineData(2026, 7, 20, 2026, 7, 21)]   // empieza en festivo: cuenta desde el día siguiente
    [InlineData(2026, 12, 24, 2026, 12, 28)] // cruza Navidad y fin de semana
    public void SumarUnDiaHabil_SaltaFinesDeSemanaYFestivos(int a1, int m1, int d1, int a2, int m2, int d2)
    {
        DateOnly resultado = DiasHabiles.SumarDiasHabiles(new DateOnly(a1, m1, d1), 1);

        Assert.Equal(new DateOnly(a2, m2, d2), resultado);
    }

    [Theory]
    [InlineData(2026, 6, 26)] // viernes hábil
    [InlineData(2026, 7, 20)] // festivo
    [InlineData(2026, 6, 28)] // domingo
    public void SumarCeroDias_DevuelveLaMismaFecha(int año, int mes, int dia)
    {
        var fecha = new DateOnly(año, mes, dia);

        Assert.Equal(fecha, DiasHabiles.SumarDiasHabiles(fecha, 0));
    }

    [Fact]
    public void SumarDiasNegativos_LanzaError()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => DiasHabiles.SumarDiasHabiles(new DateOnly(2026, 6, 26), -1));
    }

    [Theory]
    [InlineData(1983)]
    [InlineData(10000)]
    public void AñoFueraDeRango_LanzaError(int año)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CalendarioColombia.ObtenerFestivos(año));
    }

    [Fact]
    public void Chiquinquira_NoExisteAntesDe2026()
    {
        Assert.DoesNotContain(CalendarioColombia.ObtenerFestivos(2025), f => f.Nombre == "Virgen de Chiquinquirá");
        Assert.False(CalendarioColombia.EsFestivo(new DateOnly(2025, 7, 14)));
    }

    [Fact]
    public void Año2025_TieneDosFestivosElMismoDia()
    {
        IReadOnlyList<Festivo> festivos = CalendarioColombia.ObtenerFestivos(2025);

        Assert.Equal(18, festivos.Count);
        Assert.Equal(17, festivos.Select(f => f.Fecha).Distinct().Count());
        Assert.Equal(2, festivos.Count(f => f.Fecha == new DateOnly(2025, 6, 30)));
    }

    [Fact]
    public void Año2025_ElDiaDobleSeCuentaUnaSolaVez()
    {
        // Viernes 27 de junio + 1 día hábil: el lunes 30 es festivo (dos veces), sigue el martes 1 de julio.
        DateOnly resultado = DiasHabiles.SumarDiasHabiles(new DateOnly(2025, 6, 27), 1);

        Assert.Equal(new DateOnly(2025, 7, 1), resultado);
    }
}
