# 0000 · Estructura de la solución

- **Estado:** Aceptada
- **Fecha:** 2026-12-09

## Contexto
- LotoControl empieza como aplicación de consola, pero la hoja de ruta incluye una API REST
  con base de datos.
- Las reglas del procedimiento LOTO (solo el dueño retira su candado, no se interviene sin
  energía cero verificada, no se libera un equipo con candados puestos) son el corazón del
  sistema. Deben seguir iguales cuando la interfaz cambie de consola a API.
- Hay un solo desarrollador y el sistema todavía es pequeño.

Necesitamos una estructura que permita reemplazar la interfaz sin reescribir las reglas,
y que no sea más compleja de lo que el proyecto necesita hoy.

## Opciones consideradas
**A) Un solo proyecto de consola con todo adentro.**
- A favor: lo más simple de crear y de entender.
- En contra: las reglas quedan mezcladas con la lectura y la escritura en consola. Para pasar a una API habría que separarlas a mano.

**B) Dos proyectos en la raíz: `LotoControl.Dominio` (biblioteca de clases) y `LotoControl.Consola`, que referencia a Dominio.**
- A favor: las reglas quedan aisladas, y el compilador impide que dependan de la interfaz. La consola se puede reemplazar por una API.
- En contra: un proyecto más que mantener, y hay que respetar la separación: nada de lógica de negocio en la consola.

**C) Estructura por capas con carpetas `src/` y `tests/` (Domain, Application, Infrastructure, Api).**
- A favor: es la estructura habitual en sistemas grandes, y está lista para crecer.
- En contra: hoy no hay base de datos, ni API, ni casos de uso. Serían proyectos vacíos que suman complejidad sin beneficio.

## Decisión
Elegimos la **opción B**: dos proyectos en la raíz de la solución, donde `LotoControl.Consola`
referencia a `LotoControl.Dominio` y nunca al revés.

Así separamos lo que no cambia (las reglas LOTO) de lo que sí va a cambiar (la interfaz),
sin pagar todavía el costo de una arquitectura por capas que el sistema aún no necesita.

## Consecuencias
- ✅ Las reglas se pueden probar y reutilizar sin la consola.
- ✅ Pasar a una API implica agregar un proyecto, no reescribir el dominio.
- ⚠️ Hay que vigilar que no se escriba lógica de negocio en `LotoControl.Consola`.
- ⚠️ La raíz plana se va a llenar a medida que se agreguen proyectos.

La solución sigue siendo un **monolito**: se compila y se ejecuta como un solo programa.
Dividir el código en proyectos es organización interna; no equivale a separarlo en servicios.

**Revisaremos esta decisión** cuando se agregue el proyecto de pruebas o la API.
Lo probable es migrar a `src/` y `tests/`, con un ADR nuevo que reemplace a este.
