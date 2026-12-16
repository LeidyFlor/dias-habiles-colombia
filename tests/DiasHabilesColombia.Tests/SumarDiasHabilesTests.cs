namespace DiasHabilesColombia.Tests;

// Comportamiento: vencimiento de una PQR a 15 días hábiles (Ley 142 de 1994, art. 158).
public class SumarDiasHabilesTests
{
    [Fact]
    public void Pqr15Dias_SabadoNoHabil_VenceEl22DeJulio()
    {
        var presentada = new DateOnly(2026, 6, 26); // viernes

        DateOnly vence = DiasHabiles.SumarDiasHabiles(presentada, 15);

        Assert.Equal(new DateOnly(2026, 7, 22), vence);
    }

    [Fact]
    public void Pqr15Dias_SabadoHabil_VenceEl16DeJulio()
    {
        var presentada = new DateOnly(2026, 6, 26);
        var opciones = new OpcionesDiasHabiles { SabadoEsHabil = true };

        DateOnly vence = DiasHabiles.SumarDiasHabiles(presentada, 15, opciones);

        Assert.Equal(new DateOnly(2026, 7, 16), vence);
    }
}
