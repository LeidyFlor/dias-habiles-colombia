# dias-habiles-colombia

Librería pública en C# (.NET 10) que, para cualquier año desde 1984:

- Calcula los festivos de Colombia.
- Indica si una fecha es día hábil.
- Suma días hábiles a una fecha, por ejemplo para calcular el vencimiento de una PQR (15 días hábiles).

Usa `DateOnly` en vez de `DateTime`, porque representa solo la fecha y no cambia de día por la zona horaria.

> Esta librería es informativa y no constituye asesoría legal. Verifica los plazos con la norma vigente.

## Requisitos

- [SDK de .NET 10](https://dotnet.microsoft.com/download)

## Compilar y probar

Desde la carpeta del repositorio:

```powershell
dotnet build
dotnet test
```

`dotnet test` descarga xUnit la primera vez y ejecuta las pruebas de `tests/DiasHabilesColombia.Tests`.

## Usarla en otro proyecto

Mientras no esté publicada en NuGet, agrega una referencia al proyecto:

```powershell
dotnet add referencia\a\tu\proyecto.csproj reference src\DiasHabilesColombia\DiasHabilesColombia.csproj
```

## Ejemplos

```csharp
using DiasHabilesColombia;

// Festivos de un año
foreach (Festivo festivo in CalendarioColombia.ObtenerFestivos(2026))
{
    Console.WriteLine($"{festivo.Fecha:yyyy-MM-dd} {festivo.Nombre}");
}

// ¿Es festivo? ¿Es día hábil?
bool esFestivo = CalendarioColombia.EsFestivo(new DateOnly(2026, 7, 20));   // true
bool esHabil = DiasHabiles.EsDiaHabil(new DateOnly(2026, 7, 21));            // true

// Vencimiento de una PQR presentada el viernes 26 de junio de 2026
DateOnly vence = DiasHabiles.SumarDiasHabiles(new DateOnly(2026, 6, 26), 15);
// vence = 2026-07-22
```

## El sábado

Por defecto, el sábado **no** se cuenta como día hábil. Superservicios indica que, para las PQR, depende del horario de atención de cada empresa. Si tu empresa atiende al público los sábados, usa:

```csharp
var opciones = new OpcionesDiasHabiles { SabadoEsHabil = true };
DateOnly vence = DiasHabiles.SumarDiasHabiles(new DateOnly(2026, 6, 26), 15, opciones);
// vence = 2026-07-16
```

## Cómo cuenta los días hábiles

- No son hábiles: domingos, festivos y, por defecto, sábados.
- El conteo empieza **el día siguiente** a la fecha de inicio: el día de presentación no es uno de los días del plazo. El art. 158 de la Ley 142 de 1994 (subrogado por el art. 123 del Decreto 2150 de 1995) fija 15 días hábiles "contados a partir de la fecha de su presentación".
- Si la fecha de inicio es festivo o fin de semana, también se empieza a contar desde el día siguiente.
- Sumar 0 días devuelve la misma fecha, sin contar nada.
- Un número negativo de días lanza `ArgumentOutOfRangeException`.

## Festivos que calcula

| Tipo | Festivos |
|---|---|
| Fijos (no se trasladan) | 1 de enero, 1 de mayo, 20 de julio, 7 de agosto, 8 de diciembre, 25 de diciembre, Jueves Santo y Viernes Santo |
| Se trasladan al lunes siguiente (Ley 51 de 1983) | 6 de enero, 19 de marzo, 29 de junio, 15 de agosto, 12 de octubre, 1 de noviembre, 11 de noviembre y, desde 2026, 9 de julio (Ley 2578 de 2026) |
| Dependen de la Pascua | Ascensión (Pascua + 43 días), Corpus Christi (+ 64) y Sagrado Corazón (+ 71), que ya caen en lunes |

Cada `Festivo` tiene `Nombre`, `FechaOriginal` (la fecha de la celebración), `Fecha` (el día que se descansa) y `Trasladado`.

Si dos festivos caen el mismo día, la lista los devuelve los dos, pero ese día se cuenta una sola vez como no hábil. Pasó en 2025: el Sagrado Corazón y San Pedro y San Pablo cayeron el 30 de junio (18 festivos en 17 días distintos).

La Pascua se calcula con el algoritmo gregoriano anónimo (Meeus/Jones/Butcher).

## Años soportados

- De **1984** a **9999**. Para años anteriores a 1984 la librería lanza `ArgumentOutOfRangeException`, porque la Ley 51 de 1983 aplica desde ese año.
- El festivo de la Virgen de Chiquinquirá (9 de julio) solo existe desde 2026.
- La Ley 2578 de 2026 está demandada ante la Corte Constitucional. Si la Corte la anula, se publicará una nueva versión (ver `CHANGELOG.md`).

## Fuentes

- [Ley 142 de 1994](https://normas.cra.gov.co/Gestor/Docs/ley_0142_1994.htm), art. 158, subrogado por el art. 123 del Decreto 2150 de 1995 (plazo de 15 días hábiles).
- [Ley 51 de 1983](https://funcionpublica.gov.co/eva/gestornormativo/norma_pdf.php?i=4954) (traslado de festivos al lunes).
- [Ley 2578 de 2026](https://www.alcaldiabogota.gov.co/sisjur/normas/Norma1.jsp?i=193309) (festivo de la Virgen de Chiquinquirá).
- [Superservicios, Concepto 735 de 2019](https://www.ambitojuridico.com/sites/default/files/BancoMedios/Archivos/cpto-735ss-19.pdf) (el sábado como día hábil).
- [Microsoft Learn, DateOnly y TimeOnly](https://learn.microsoft.com/dotnet/standard/datetime/how-to-use-dateonly-timeonly).

## Reportar errores

Abre un [issue](https://github.com/LeidyFlor/dias-habiles-colombia/issues) con la fecha, el resultado que obtuviste y el que esperabas, y si es posible la norma que lo respalda.

## Licencia

[MIT](LICENSE) © 2026 Leidy Marcela Flor López
