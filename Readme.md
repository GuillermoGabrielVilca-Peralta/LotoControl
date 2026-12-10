# LotoControl

Sistema para gestionar bloqueos LOTO (Lockout/Tagout): el procedimiento que aísla las fuentes
de energía de una máquina y la bloquea con candados personales antes de que alguien la intervenga.

**Estado:** v0.1 · en desarrollo. Hoy es una aplicación de consola; la API viene después.

## ¿Qué problema resuelve?
En mantenimiento industrial, la mayoría de los accidentes graves con máquinas ocurren porque alguien
la energiza mientras otra persona todavía está trabajando en ella. El procedimiento LOTO lo evita,
pero en muchas plantas se controla en papel: se pierden registros, no se sabe quién tiene un candado
puesto y se liberan equipos con gente adentro.

LotoControl lleva las reglas del procedimiento al código. Por ejemplo:
- solo el dueño de un candado puede retirarlo;
- no se interviene un equipo sin verificar energía cero en todos sus puntos de aislamiento;
- un equipo no se libera mientras quede un candado puesto.

## Requisitos
- [SDK de .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0)

## Cómo ejecutarlo
```bash
git clone https://github.com/GuillermoGabrielVilca-Peralta/LotoControl.git
cd LotoControl
dotnet run --project LotoControl.Consola
```
Salida esperada:
```
LotoControl v0.1 - sistema de gestión de bloqueos LOTO
```

## Estructura
| Proyecto | Tipo | Qué contiene |
|---|---|---|
| `LotoControl.Dominio` | Biblioteca de clases | Las entidades y las reglas del negocio LOTO. No depende de ningún otro proyecto. |
| `LotoControl.Consola` | Aplicación de consola | La interfaz de texto. Usa el dominio; el dominio no la conoce a ella. |

## Hoja de ruta
- [x] v0.1 · Solución con dominio y consola
- [ ] v0.2 · Entidades `Equipo`, `Trabajador`, `Candado` y `Bloqueo`
- [ ] v0.3 · Reglas del procedimiento y estados del bloqueo, con pruebas unitarias
- [ ] v1.0 · API REST con base de datos

## Decisiones de arquitectura
Las decisiones importantes y su porqué están en [docs/decisiones](docs/decisiones).
