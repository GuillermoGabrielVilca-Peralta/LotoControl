# 0000 · Estructura de la solución
## Contexto
Creo aqui para el contexto se analizaría que sistema deseamos crear es decir si es básico estilo prueba para conocmiento o armar un sistema escalado que a inicio sea básico o de golpe trabajar un sistema nivel empresarial mediante eso y los requerimientos empezar a elegir como lo trabajaremos que patrones entidades todo eso.

Actualmente se sabe que un trabajador debe tener rol autorizado y conocimiento de LOTO para colocar un candado.
Un candado personal solo puede retirarlo el dueño.
Un candado no puede estar en 2 lugares al mismo tiempo.
No se puede pasar a intervencion sin verificar energía cero en todos los puntos de aislamiento.
Un equipo no puede liberarse mientras quede algun candado colocado.
Un equipo no puede tener 2 bloqueos activos.
El retiro forzado exige un supervisor distinto dedl dueño del candado.
Toda accion queda en auditoría.
Cada aislamiento con 1 fuenten de energía del equipo.
La verificación de energiía cero depende del tipo de energía.

## Opciones consideradas
las opciones principales como se dijo en contexto puede ser que nivel de sistema vamos a querer y para que.

Un proyecto puede tener ventaja de unificar todo en uno solo es decir monolito eficaz desde hace mucho tiempo pero en la actualidad no rinde de la misma manera frente a otras arquitecturas de sistemas
El tener el código modularizado facilita el mantenimiento y escalamiento de este pero a su vez se debe conocer a detalle los patrones utilizados y como modulariza el sistema el código.


## Decisión
Elegimos implmenetar tests ya que permite ver poco a poco como anvazará el codigo, sobre elegir la estructura plana como hoy permite para hacer pruebas el afianzar conocimiento no tanto más que eso el ya implementar carpetas src o test son mas para sistemas que se piensan escalar para ir probando validaciones diferentes errores que puedan marcar al sistema sin que lo afecte todo pero si existan errores y sobre un proyecto o por serparado es mucho mejor el separarlo debido a que el conocimiento que tuve y lo que hicimos ahora dominio tiene sus propias funciones y consola tambien al igual creo que existe apllication o infrastructure que es mas avanzado pero si es mucho mejor dividirlo ya que permite tener mejor control del codigo y optimizacion de este
## Consecuencias
Consecuencias creo que seria caer en la mala practica de no eespecificar donded está cada codigo lo malo de un solo proyeto es quue tendremos toodo en un proyecto entonces estará muy cargado y para buscar errores es un poco mas complicado mientras que al dividirlo tambien puede haber errores si es que no se especificac o si es que no conocen el patron que estamos llevando para fragmentar o modular el ccodigo.
El tener un sistema modularizado en parte optimiza el escalamiento de este pero a su vez se debe tener conocimiento y lógica para repartir el código de manera adecuada lo cuál esto sería más notorio en una API ya con diferentes proyectos dentro fusionar hexagonal con diferentes patrones y personalizarla al sistema y conocimiento que tengamos lo cuál ese es el riesgo que se tendría
### Cuando?
Esto sería visible en una API o un poco más de escalamiento a diferencia de este lab0 que es una pequeña introducción para empezar a crear la API
