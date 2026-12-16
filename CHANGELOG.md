# Cambios

Todos los cambios importantes de esta librería se anotan aquí. Se usa [versionado semántico](https://semver.org/lang/es/).

## [1.0.0] - 2026-12-16

### Agregado

- Cálculo de los festivos de Colombia desde 1984: fijos, trasladables (Ley 51 de 1983) y los que dependen de la Pascua.
- Festivo de la Virgen de Chiquinquirá desde 2026 (Ley 2578 de 2026).
- `DiasHabiles.EsDiaHabil` y `DiasHabiles.SumarDiasHabiles`, con el sábado no hábil por defecto (`OpcionesDiasHabiles.SabadoEsHabil`).
- Pruebas con xUnit agrupadas por comportamiento.

### Para tener en cuenta

- La Ley 2578 de 2026 está demandada ante la Corte Constitucional. Si la Corte la anula, se quitará el festivo del 9 de julio en una nueva versión.
