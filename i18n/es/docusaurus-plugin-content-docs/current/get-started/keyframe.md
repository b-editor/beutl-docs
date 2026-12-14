---
title: Fotogramas clave
description: Cómo usar la animación con fotogramas clave en Beutl
sidebar_position: 6
---

En Beutl puedes animar las propiedades de los objetos mediante fotogramas clave y expresiones.

Esta guía da por hecho que ya conoces el concepto básico de los fotogramas clave.

## Preparación {/* #preparation */}

Para activar la animación en una propiedad:

1. Haz clic en el icono ︙ (puntos suspensivos verticales) que hay junto a la propiedad que quieres animar.
2. Selecciona **Editar animación en vista en línea** o **Editar animación**.
3. La animación se activa y el icono ︙ cambia a ◇ (rombo). Haz clic con el botón derecho en el icono ◇ en cualquier momento para abrir el menú de animación.

<video controls muted playsInline title="" src="_images/6.keyframe/enable-animation.mp4" />

## Agregar y quitar fotogramas clave {/* #addingremoving-keyframes */}

Para agregar un fotograma clave en el fotograma actual, haz clic en el icono ◇. Cambia a ◆ para indicar que hay un fotograma clave. También puedes agregar un fotograma clave arrastrando y soltando un suavizado desde la lista de suavizados.

Haz clic de nuevo en el icono ◆ para quitar el fotograma clave.

<video controls muted playsInline title="" src="_images/6.keyframe/edit-keyframe.mp4" />

## Navegar entre fotogramas clave {/* #navigating-to-keyframes */}

Cuando la animación está activada en una propiedad, aparecen botones de navegación junto al icono del fotograma clave:

![Panel de propiedades con la animación activada](_images/6.keyframe/property.png)

Haz clic en `<` o `>` para saltar al fotograma clave anterior o al siguiente.

## Suavizado {/* #easing */}

![Ajustes preestablecidos de suavizado disponibles en la Biblioteca](../reference/tool-tabs/_images/easings.png)

![Fotogramas clave y una curva spline en el Editor de gráficos](../reference/tool-tabs/_images/graph-editor.png)

Abre el editor de animación desde el menú **Editar animación** para ajustar las curvas de suavizado. Para cambiar el suavizado de un fotograma clave existente, arrastra y suelta sobre él un suavizado de la lista de suavizados.

El suavizado predeterminado es el suavizado spline, que te permite afinar la aceleración y la desaceleración con los puntos de control circulares verdes.

La lista de suavizados también incluye el suavizado **Mantener**, que mantiene constante un valor hasta el siguiente fotograma clave (interpolación escalonada). Úsalo cuando quieras cambios instantáneos entre estados, sin movimiento intermedio.

<video controls muted playsInline title="" src="_images/6.keyframe/easing.mp4" />

:::tip
Si un punto de control se superpone con un marcador de fotograma clave y es difícil de agarrar, mantén pulsado `Alt` mientras arrastras para mover el punto de control.
:::

## Animar los componentes por separado {/* #separate-components */}

Las propiedades con varios valores, como la X y la Y de una posición o los canales de un color, comparten de forma predeterminada un único conjunto de tiempos de fotogramas clave y de suavizados. Para dar a cada valor su propia animación:

1. Haz clic en ︙ en la propiedad. Si ya está animada, haz clic con el botón derecho en ◇.
2. Haz clic en __Separar componentes__.

Cada componente tiene entonces su propia fila y su propio menú para fotogramas clave, suavizado y expresiones. Se conservan los fotogramas clave y el suavizado existentes. Los puntos y los rectángulos con valores relativos mantienen un selector de unidad compartido, **Relativa (1 = 100%)** o **Absoluta (px)**.

__Deshacer separación de componentes__ conserva el valor en el instante actual y elimina los fotogramas clave y las expresiones de los componentes. Deshacer los restaura.

En el [Editor de gráficos](../reference/tool-tabs/graph-editor.md#properties-with-multiple-components), el interruptor situado a la izquierda del botón del temporizador de una propiedad hace lo mismo.

## Valores mostrados en una sola fila {/* #joined-rows */}

Algunos valores que van juntos se almacenan como propiedades independientes, como la X y la Y de una Traslación o el Ancho y la Altura de una forma. El panel de propiedades los muestra en una sola fila, con un cuadro para cada uno, y la vista en línea y el [Editor de gráficos](../reference/tool-tabs/graph-editor.md) los muestran como un solo carril o fila con un canal para cada valor. Cada propiedad sigue conservando su propio valor, sus fotogramas clave y su expresión.

- Un valor escrito va a su propia propiedad y sigue el rango de esa propiedad.
- Restablecer y los comandos de fotogramas clave de la fila (el botón ◇, los botones `<` y `>`, y editar o eliminar la animación) actúan sobre todos los valores como un único paso de deshacer.
- Una fila admite una expresión que devuelve los valores juntos, como `new Point(Sin(Time) * 100, 0)` para una posición o `new Size(Sin(Time) * 100, 100)` para un tamaño. Los tres valores de una Rotación 3D admiten un `System.Numerics.Vector3`, como `new System.Numerics.Vector3((float)Sin(Time) * 100, 100, 100)`.
- En el menú de la fila, **Copiar ruta de propiedad** y **Copiar código GetProperty** abren un submenú que lista cada propiedad.

Cuando los valores difieren en los tiempos de los fotogramas clave, en los suavizados o en el reloj, o no comparten una misma expresión, quedan separados: el panel de propiedades los lista como filas independientes, como **Ancho** y **Altura**, y la vista en línea y el Editor de gráficos muestran un carril o una fila para cada uno. Vuelven a unirse cuando coinciden. También puedes elegir __Separar componentes__ en el menú de la fila para mostrarlos por separado; esto solo cambia la vista y no genera ningún paso de deshacer. Para volver a unirlos, elige __Deshacer separación de componentes__ en el menú de cualquiera de las dos filas. Está disponible mientras los valores tengan los mismos tiempos de fotogramas clave y los mismos suavizados y compartan una expresión o no tengan ninguna, y conserva todos los valores y fotogramas clave. En un grafo de nodos, cada propiedad conserva su propia fila y su propio puerto.

| Fila | Propiedades | Objetos |
|-----|------------|---------|
| Posición | X, Y | Traslación, traslación del Mapa de desplazamiento |
| Escala XY | Escala X, Escala Y | Escala, escala del Mapa de desplazamiento |
| Sesgo | Sesgo X, Sesgo Y | Sesgar |
| Rotación | Rotación X, Rotación Y, Rotación Z | Rotación 3D |
| Centro | Centro X, Centro Y (y Centro Z) | Rotación 3D, escala y rotación del Mapa de desplazamiento |
| Tamaño | Ancho, Altura | Rectángulo, Elipse, Rectángulo redondeado, sus geometrías, visualizadores de audio, Plano |
| Tamaño del emisor | Ancho del emisor, Altura del emisor | Emisor de partículas |
| Tamaño de renderizado | Ancho de renderizado, Altura de renderizado | Escena 3D |
| Tamaño de textura | Ancho de textura, Altura de textura | Textura dibujable |
| Radio | Radio X, Radio Y | Dilatar, Erosionar |
| Fuerza | Fuerza X, Fuerza Y | Sacudida |
| Frecuencia base | Frecuencia base X, Frecuencia base Y | Pincel de ruido de Perlin |

Una expresión unida se guarda como un nuevo tipo de expresión, y por eso los proyectos guardados con 2.0.0-preview.11 no se abren en versiones anteriores. Consulta [Compatibilidad de versiones](./project-structure.md#version-compatibility).

## Eliminar la animación {/* #deleting-animation */}

Para eliminar todos los fotogramas clave y desactivar la animación, haz clic con el botón derecho en el icono ◇ y haz clic en __Eliminar animación__ en el menú.

En escenas complejas, eliminar las animaciones que no se usan puede mejorar la velocidad de renderizado.

## Expresiones {/* #expressions */}

Una expresión calcula el valor de una propiedad con una línea de C#, como `Sin(Time) * 100`. Para establecer una:

1. Haz clic en ︙ en la propiedad. Si está animada, haz clic con el botón derecho en ◇.
2. Haz clic en __Editar expresión…__, escribe la expresión y confírmala con ✓ o con `Ctrl + Enter` (`Cmd + Enter` en macOS).

En una propiedad sin fotogramas clave, ︙ se convierte entonces en un icono fx; haz clic en él para volver a editar la expresión. Confirmar una expresión vacía la elimina, igual que __Eliminar expresión__ en el menú.

La pestaña **Ayuda** del editor lista lo que puede usar una expresión. Entre ello:

| Nombre | Significado |
|------|---------|
| `Value` | El valor de la propiedad sin la expresión: sus fotogramas clave en el instante actual, o su valor establecido cuando no tiene ninguno |
| `ValueAtTime(time)` | Lo mismo en otro instante |
| `Time`, `Start`, `Duration` | El tiempo desde el inicio del elemento, el inicio del elemento y su duración, en segundos |
| `Progress` | Cuánto ha avanzado el instante actual dentro del elemento, de `0` a `1` |
| `GetProperty<T>(path)`, `GetProperty<T>(path, time)` | El valor de otra propiedad, ahora o en otro instante. __Copiar código GetProperty__ en el menú de una propiedad copia la llamada correspondiente. |
| `Wiggle(frequency, amplitude, octaves = 1, seed = null)` | Un desplazamiento aleatorio suave |
| `WiggleValue(frequency, amplitude, octaves = 1, seed = null)` | `Value` con un desplazamiento aleatorio suave en cada uno de sus componentes |
| `LoopOut(mode = LoopMode.Cycle, keyframes = 0)`, `LoopIn(mode = LoopMode.Cycle, keyframes = 0)` | Los fotogramas clave repetidos después del último, o antes del primero. Consulta [Repetir fotogramas clave](#looping-keyframes). |

Los tiempos están en segundos desde el inicio del elemento, como `Time`. `Value + 10` eleva una animación en 10, y `ValueAtTime(Time - 0.5)` sigue la propia animación de la propiedad con medio segundo de retraso.

Para vincular una propiedad con otra sin escribir la llamada, elige __Vincular a otra propiedad__ en su menú y haz clic en la propiedad a la que vincular, también en otro elemento. Solo se pueden elegir propiedades con el mismo tipo de valor, y `Esc` cancela. Beutl establece la expresión con la llamada `GetProperty` correspondiente; __Eliminar expresión__ quita el vínculo. El elemento aparece mientras se edita un solo elemento.

`Wiggle` cambia unas `frequency` veces por segundo y se mantiene dentro de `amplitude` en ambos sentidos, así que `Value + Wiggle(2, 10)` sacude un valor hasta 10 alrededor de su animación. Más `octaves`, hasta 16, añaden un detalle más fino. Cada propiedad oscila a su manera, y oscila igual en la vista previa y en la exportación. Para que varias propiedades oscilen juntas, dales la misma `seed`.

`Wiggle` da un único número, y las llamadas con los mismos argumentos dan el mismo, por lo que sumarlo tanto a X como a Y mueve una posición solo a lo largo de una diagonal. `WiggleValue(frequency, amplitude, octaves = 1, seed = null)` devuelve `Value` con un desplazamiento independiente en cada uno de sus componentes, así que `WiggleValue(2, 40)` en una posición mueve X e Y de forma independiente, cada uno hasta 40. Funciona con números y con valores formados por números, como posiciones, tamaños, rectángulos y colores, y detiene la expresión con un error en otros tipos de valores. Un color hace oscilar su rojo, verde y azul hasta `amplitude` en su escala de 0 a 255 y mantiene su opacidad. En un solo número, `WiggleValue(2, 10)` da el mismo resultado que `Value + Wiggle(2, 10)`.

En una fila que une varios valores, `Value` los contiene juntos, como un `Point` para una posición, así que `Value + new Point(10, 0)` mueve 10 píxeles a la derecha una posición animada.

### Fotogramas clave y una expresión a la vez {/* #keyframes-and-expressions */}

Una propiedad puede tener fotogramas clave y una expresión a la vez. Al agregar fotogramas clave a una propiedad con una expresión, se conserva la expresión, y el primer fotograma clave toma el valor que hay debajo, así que no cambia nada en pantalla. Al establecer una expresión se conservan los fotogramas clave. La expresión decide el valor; escribe `Value` en ella para basarte en los fotogramas clave.

El botón de la propiedad muestra entonces el ◇ con una pequeña insignia fx, y su información sobre herramientas indica que están establecidos ambos. Un clic en él sigue agregando o quitando el fotograma clave en el cabezal de reproducción, y un clic con el botón derecho abre el menú. En el [Editor de gráficos](../reference/tool-tabs/graph-editor.md), el árbol de propiedades también marca con fx una propiedad que tiene una expresión.

### Repetir fotogramas clave {/* #looping-keyframes */}

`LoopOut` repite los fotogramas clave de una propiedad después del último fotograma clave, y `LoopIn` antes del primero, de modo que unos pocos fotogramas clave pueden mantener un movimiento durante todo el elemento. Establece una de ellas como expresión de una propiedad con fotogramas clave:

- `LoopOut(mode = LoopMode.Cycle, keyframes = 0)`
- `LoopIn(mode = LoopMode.Cycle, keyframes = 0)`

`LoopOut` devuelve `Value` hasta el último fotograma clave, y `LoopIn` desde el primero en adelante, de modo que los fotogramas clave se reproducen tal cual. `mode` elige cómo continúa la animación más allá de ellos:

- `LoopMode.Cycle`: reproduce los fotogramas clave una y otra vez.
- `LoopMode.PingPong`: los reproduce hacia atrás y hacia delante, alternando.
- `LoopMode.Offset`: los reproduce de nuevo, empezando cada vez donde terminó la anterior, de modo que el cambio se acumula.
- `LoopMode.Continue`: sigue moviéndose a la velocidad y en la dirección que tiene la animación en el último fotograma clave, o en el primero para `LoopIn`. Si la animación se suaviza hasta detenerse ahí, el valor se queda quieto.

`keyframes` limita el bucle a esa cantidad de tiempos de fotogramas clave desde el final para `LoopOut`, o desde el principio para `LoopIn`; `0` usa todos. Cuando los componentes se animan por separado, o una fila une varios valores, cuentan juntos los tiempos de fotogramas clave de todos ellos. Con menos de dos tiempos de fotogramas clave, ambas funciones devuelven `Value`.

Por ejemplo:

- `LoopOut()` repite toda la animación hasta que termina el elemento.
- `LoopOut(LoopMode.PingPong)` oscila de un lado a otro entre el primer y el último fotograma clave.
- `LoopOut(LoopMode.Offset)` en una rotación con fotogramas clave de `0` a `90` sigue girando 90 grados más cada vez.
- `LoopOut(LoopMode.Cycle, 2)` reproduce una vez los fotogramas clave anteriores y después repite solo los dos últimos.
- `LoopIn(LoopMode.Continue)` mantiene un movimiento antes del primer fotograma clave a su velocidad inicial.

`Offset` y `Continue` suman valores, así que funcionan con números y con valores formados por números, como posiciones, tamaños y colores. En otros tipos de valores, como los interruptores, detienen la expresión con un error y la propiedad muestra su valor sin la expresión. `Cycle` y `PingPong` funcionan con todos los tipos de valores.

### Editar bajo una expresión {/* #editing-under-an-expression */}

Mientras una propiedad tiene una expresión, su campo muestra el resultado de la expresión, y aun así puedes editar el valor que hay debajo:

- Un valor que escribas o elijas reemplaza el valor que hay bajo la expresión: el fotograma clave del cabezal de reproducción o, entre fotogramas clave, el siguiente, o el valor establecido cuando no hay fotogramas clave. Entre fotogramas clave, el campo muestra el resultado en el fotograma clave que edita.
- Al escribir en un cuadro de un punto, un tamaño o un rectángulo, o en uno de los cuadros R, G y B de una rueda de color, cambia solo ese componente del valor que hay bajo la expresión. Los demás componentes conservan sus propios valores.
- Al arrastrar un cuadro, se mueve el valor que hay bajo la expresión en la cantidad que arrastres. Con `Value + 50` sobre `100`, el campo muestra `150`, y si lo arrastras a `160`, el valor pasa a ser `110`.
- Al hacer clic en un cuadro para escribir, este muestra el valor que hay bajo la expresión, y vuelve a mostrar el resultado cuando sales de él.

Esto funciona con números, los cuadros de puntos, tamaños y rectángulos, los colores y las ruedas de color de la pestaña [Gradación de color](../reference/tool-tabs/color-grading.md), interruptores, opciones, tiempos, fuentes y suavizados. Los editores que cambian un objeto, como pinceles, lápices, transformaciones y listas, y los campos de texto siguen desactivados mientras hay una expresión establecida.

## Código fuente {/* #source */}

- [`ComponentAnimations.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Animation/ComponentAnimations.cs)
- [`PropertyEditorMenu.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml)
- [`CombinedEditorAttribute.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Core/CombinedEditorAttribute.cs) / [`PropertyPair.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Editor.Components/PropertyEditors/ViewModels/PropertyPair.cs)
- [`ComponentExpression.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Engine/Engine/Expressions/ComponentExpression.cs)
- [`ExpressionGlobals.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals.cs) / [`ExpressionGlobals{T}.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals%7BT%7D.cs) / [`WiggleNoise.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/WiggleNoise.cs)
- [`ExpressionGlobals{T}.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals%7BT%7D.cs) / [`LoopMode.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Engine/LoopMode.cs) / [`KeyFrameContinuation.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Animation/KeyFrameContinuation.cs) / [`ComponentAnimations.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Animation/ComponentAnimations.cs) (`LoopOut`, `LoopIn` y `WiggleValue`)
- [`VectorValues.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/PropertyEditors/VectorValues.cs) / [`GradingColorComponentsEditor.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/PropertyEditors/GradingColorComponentsEditor.cs) (editar un componente bajo una expresión)
- [`PropertyEditorMenu.axaml.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml.cs) / [`ExpressionEditorFlyout.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/ExpressionEditorFlyout.cs) / [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs)
- [`Strings.resx`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Language/Strings.resx)
