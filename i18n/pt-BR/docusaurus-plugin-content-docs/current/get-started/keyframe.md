---
title: Quadros-chave
description: Como usar a animação por quadros-chave no Beutl
sidebar_position: 6
---

No Beutl, você pode animar as propriedades dos objetos usando quadros-chave e expressões.

Este guia pressupõe que você já conhece o conceito básico de quadros-chave.

## Preparação {/* #preparation */}

Para ativar a animação em uma propriedade:

1. Clique no ︙ (reticências verticais) ao lado da propriedade que você quer animar.
2. Selecione **Editar animação na exibição embutida** ou **Editar animação**.
3. A animação é ativada e o ícone ︙ muda para ◇ (losango). Clique com o botão direito no ícone ◇ a qualquer momento para abrir o menu de animação.

<video controls muted playsInline title="" src="_images/6.keyframe/enable-animation.mp4" />

## Adicionar e remover quadros-chave {/* #addingremoving-keyframes */}

Para adicionar um quadro-chave no quadro atual, clique no ícone ◇. Ele muda para ◆ para mostrar que há um quadro-chave. Você também pode adicionar um quadro-chave arrastando e soltando uma suavização da lista de suavizações.

Clique no ícone ◆ novamente para remover o quadro-chave.

<video controls muted playsInline title="" src="_images/6.keyframe/edit-keyframe.mp4" />

## Navegar até os quadros-chave {/* #navigating-to-keyframes */}

Quando a animação está ativada em uma propriedade, botões de navegação aparecem ao lado do ícone de quadro-chave:

![Um editor de propriedades com a animação ativada](_images/6.keyframe/property.png)

Clique em `<` ou `>` para ir ao quadro-chave anterior ou ao próximo.

## Suavização {/* #easing */}

![Curvas de suavização disponíveis na Biblioteca](../reference/tool-tabs/_images/easings.png)

![Quadros-chave e uma curva spline no Editor de gráfico](../reference/tool-tabs/_images/graph-editor.png)

Abra o editor de animação pelo menu **Editar animação** para ajustar as curvas de suavização. Para alterar a suavização de um quadro-chave existente, arraste e solte sobre ele uma suavização da lista de suavizações.

A suavização padrão é a suavização spline, que permite ajustar com precisão a aceleração e a desaceleração por meio dos pontos de controle circulares verdes.

A lista de suavizações também inclui a suavização **Manter**, que mantém um valor constante até o próximo quadro-chave (interpolação em degraus). Use-a quando quiser trocas instantâneas entre estados, sem movimento intermediário.

<video controls muted playsInline title="" src="_images/6.keyframe/easing.mp4" />

:::tip
Se um ponto de controle se sobrepõe a um marcador de quadro-chave e é difícil de pegar, mantenha `Alt` pressionada ao arrastar para mover o ponto de controle.
:::

## Animar os componentes separadamente {/* #separate-components */}

As propriedades com vários valores, como o X e o Y de uma posição ou os canais de uma cor, compartilham por padrão um único conjunto de tempos de quadros-chave e suavizações. Para dar a cada valor a própria animação:

1. Clique no ︙ da propriedade. Se ela já estiver animada, clique com o botão direito no ◇.
2. Clique em __Separar componentes__.

Cada componente passa a ter a própria linha e o próprio menu para quadros-chave, suavização e expressões. Os quadros-chave e as suavizações existentes são mantidos. Pontos e retângulos com valores relativos mantêm um seletor de unidade compartilhado, **Relativo (1 = 100%)** ou **Absoluto (px)**.

__Reunir componentes__ mantém o valor no instante atual e remove os quadros-chave e as expressões dos componentes. Desfazer os restaura.

No [Editor de gráfico](../reference/tool-tabs/graph-editor.md#properties-with-multiple-components), o botão à esquerda do botão de cronômetro de uma propriedade faz o mesmo.

## Valores exibidos em uma única linha {/* #joined-rows */}

Alguns valores que andam juntos são armazenados como propriedades separadas, como o X e o Y de um Mover ou a Largura e a Altura de uma forma. O painel de propriedades os mostra em uma única linha, com uma caixa para cada um, e a exibição embutida e o [Editor de gráfico](../reference/tool-tabs/graph-editor.md) os mostram como uma única faixa ou linha, com um canal para cada valor. Cada propriedade continua tendo o próprio valor, os próprios quadros-chave e a própria expressão.

- Um valor digitado vai para a própria propriedade e respeita o intervalo dela.
- Redefinir e os comandos de quadro-chave da linha (o botão ◇, os botões `<` e `>`, e editar ou excluir a animação) atuam sobre todos os valores como uma única etapa de desfazer.
- Uma linha aceita uma expressão que retorna os valores juntos, como `new Point(Sin(Time) * 100, 0)` para uma posição ou `new Size(Sin(Time) * 100, 100)` para um tamanho. Os três valores de uma Rotação 3D aceitam um `System.Numerics.Vector3`, como `new System.Numerics.Vector3((float)Sin(Time) * 100, 100, 100)`.
- No menu da linha, **Copiar caminho da propriedade** e **Copiar código GetProperty** abrem um submenu que lista cada propriedade.

Quando os valores diferem nos tempos de quadros-chave, nas suavizações ou no relógio, ou não compartilham uma única expressão, eles ficam separados: o painel de propriedades os lista como linhas simples, como **Largura** e **Altura**, e a exibição embutida e o Editor de gráfico mostram uma faixa ou uma linha para cada um. Eles voltam a se juntar quando passam a coincidir. Você também pode escolher __Separar componentes__ no menu da linha para mostrá-los separados; isso só altera a exibição e não cria etapa de desfazer. Para juntá-los novamente, escolha __Reunir componentes__ no menu de qualquer uma das linhas. A opção fica disponível enquanto os valores têm os mesmos tempos de quadros-chave e suavizações e compartilham uma única expressão ou não têm nenhuma, e mantém todos os valores e quadros-chave. Em um grafo de nós, cada propriedade mantém a própria linha e a própria porta.

| Linha | Propriedades | Objetos |
|-------|--------------|---------|
| Posição | X, Y | Mover, translação do Mapa de deslocamento |
| Escala XY | Escala X, Escala Y | Escala, escala do Mapa de deslocamento |
| Inclinação | Inclinação X, Inclinação Y | Inclinação |
| Rotação | Rotação X, Rotação Y, Rotação Z | Rotação 3D |
| Centro | Centro X, Centro Y (e Centro Z) | Rotação 3D, escala e rotação do Mapa de deslocamento |
| Tamanho | Largura, Altura | Retângulo, Elipse, Retângulo arredondado, suas geometrias, visualizadores de áudio, Plano |
| Tamanho do emissor | Largura do emissor, Altura do emissor | Emissor de partículas |
| Tamanho da renderização | Largura da renderização, Altura da renderização | Cena 3D |
| Tamanho da textura | Largura da textura, Altura da textura | Textura de drawable |
| Raio | Raio X, Raio Y | Expandir, Contrair |
| Intensidade | Intensidade X, Intensidade Y | Tremor |
| Frequência base | Frequência base X, Frequência base Y | Pincel de ruído de Perlin |

Uma expressão combinada é salva como um novo tipo de expressão, e é por isso que os projetos salvos pela 2.0.0-preview.11 não abrem em versões anteriores. Consulte [Compatibilidade de versões](./project-structure.md#version-compatibility).

## Excluir a animação {/* #deleting-animation */}

Para excluir todos os quadros-chave e desativar a animação, clique com o botão direito no ícone ◇ e clique em __Excluir animação__ no menu.

Em cenas complexas, excluir as animações não utilizadas pode melhorar a velocidade de renderização.

## Expressões {/* #expressions */}

Uma expressão calcula o valor de uma propriedade com uma linha de C#, como `Sin(Time) * 100`. Para definir uma:

1. Clique no ︙ da propriedade. Se ela estiver animada, clique com o botão direito no ◇.
2. Clique em __Editar expressão…__, digite a expressão e confirme com ✓ ou `Ctrl + Enter` (`Cmd + Enter` no macOS).

Em uma propriedade sem quadros-chave, o ︙ então se transforma em um ícone fx; clique nele para editar a expressão novamente. Confirmar uma expressão vazia a remove, assim como __Excluir expressão__ no menu.

A aba **Ajuda** do editor lista o que uma expressão pode usar. Entre esses itens:

| Nome | Significado |
|------|-------------|
| `Value` | O valor da propriedade sem a expressão: seus quadros-chave no instante atual ou o valor definido, quando ela não tem nenhum |
| `ValueAtTime(time)` | O mesmo em outro instante |
| `Time`, `Start`, `Duration` | O tempo desde o início do elemento, o início do elemento e a duração dele, em segundos |
| `Progress` | Quanto do elemento o instante atual já percorreu, de `0` a `1` |
| `GetProperty<T>(path)`, `GetProperty<T>(path, time)` | O valor de outra propriedade, agora ou em outro instante. __Copiar código GetProperty__ no menu de uma propriedade copia a chamada correspondente. |
| `Wiggle(frequency, amplitude, octaves = 1, seed = null)` | Um deslocamento aleatório suave |
| `WiggleValue(frequency, amplitude, octaves = 1, seed = null)` | `Value` com um deslocamento aleatório suave em cada um dos componentes |
| `LoopOut(mode = LoopMode.Cycle, keyframes = 0)`, `LoopIn(mode = LoopMode.Cycle, keyframes = 0)` | Os quadros-chave repetidos depois do último ou antes do primeiro. Consulte [Repetir quadros-chave](#looping-keyframes). |

Os tempos estão em segundos desde o início do elemento, como em `Time`. `Value + 10` aumenta uma animação em 10, e `ValueAtTime(Time - 0.5)` segue a animação da própria propriedade com meio segundo de atraso.

Para vincular uma propriedade a outra sem digitar a chamada, escolha __Vincular a outra propriedade__ no menu dela e clique na propriedade a ser vinculada, inclusive em outro elemento. Só podem ser escolhidas propriedades com o mesmo tipo de valor, e `Esc` cancela. O Beutl define a expressão como a chamada `GetProperty` correspondente; __Excluir expressão__ remove o vínculo. O item aparece enquanto um único elemento está sendo editado.

`Wiggle` varia cerca de `frequency` vezes por segundo e permanece dentro de `amplitude` para os dois lados, então `Value + Wiggle(2, 10)` faz um valor tremer até 10 em torno da animação dele. Mais `octaves`, até 16, acrescentam detalhes mais finos. Cada propriedade oscila à sua maneira, e oscila do mesmo jeito na pré-visualização e na exportação. Para fazer várias propriedades oscilarem juntas, dê a elas o mesmo `seed`.

`Wiggle` produz um único número, e chamadas com os mesmos argumentos produzem o mesmo número, então somá-lo ao X e ao Y move uma posição apenas ao longo de uma diagonal. `WiggleValue(frequency, amplitude, octaves = 1, seed = null)` retorna `Value` com um deslocamento separado em cada um dos componentes, então `WiggleValue(2, 40)` em uma posição move X e Y de forma independente, cada um em até 40. Funciona com números e com valores compostos de números, como posições, tamanhos, retângulos e cores, e interrompe a expressão com um erro em outros tipos de valores. Uma cor faz o vermelho, o verde e o azul oscilarem em até `amplitude` na escala de 0 a 255 e mantém a opacidade. Em um único número, `WiggleValue(2, 10)` dá o mesmo resultado que `Value + Wiggle(2, 10)`.

Em uma linha que reúne vários valores, `Value` os contém juntos, como um `Point` para uma posição, então `Value + new Point(10, 0)` move uma posição animada 10 pixels para a direita.

### Quadros-chave e uma expressão juntos {/* #keyframes-and-expressions */}

Uma propriedade pode ter quadros-chave e uma expressão ao mesmo tempo. Adicionar quadros-chave a uma propriedade com expressão mantém a expressão, e o primeiro quadro-chave assume o valor que está por baixo, então nada muda na tela. Definir uma expressão mantém os quadros-chave. A expressão decide o valor; escreva `Value` nela para se basear nos quadros-chave.

O botão da propriedade passa então a mostrar o ◇ com um pequeno selo fx, e a dica dele informa que ambos estão definidos. Um clique nele ainda adiciona ou remove o quadro-chave no indicador de reprodução, e um clique com o botão direito abre o menu. No [Editor de gráfico](../reference/tool-tabs/graph-editor.md), a árvore de propriedades também marca com fx uma propriedade que tem uma expressão.

### Repetir quadros-chave {/* #looping-keyframes */}

`LoopOut` repete os quadros-chave de uma propriedade depois do último quadro-chave, e `LoopIn` antes do primeiro, de modo que poucos quadros-chave podem manter um movimento durante todo o elemento. Defina um deles como a expressão de uma propriedade com quadros-chave:

- `LoopOut(mode = LoopMode.Cycle, keyframes = 0)`
- `LoopIn(mode = LoopMode.Cycle, keyframes = 0)`

`LoopOut` retorna `Value` até o último quadro-chave, e `LoopIn` a partir do primeiro, de modo que os quadros-chave são reproduzidos como estão. `mode` escolhe como a animação continua além deles:

- `LoopMode.Cycle`: reproduz os quadros-chave repetidamente.
- `LoopMode.PingPong`: reproduz-os para trás e para a frente, alternadamente.
- `LoopMode.Offset`: reproduz-os de novo, cada vez começando de onde a vez anterior terminou, de modo que a mudança se acumula.
- `LoopMode.Continue`: continua se movendo na velocidade e na direção que a animação tem no último quadro-chave, ou no primeiro para `LoopIn`. Se a animação desacelera até parar ali, o valor permanece parado.

`keyframes` limita o loop a essa quantidade de tempos de quadros-chave a partir do fim, em `LoopOut`, ou a partir do início, em `LoopIn`; `0` usa todos. Quando os componentes são animados separadamente, ou quando uma linha reúne vários valores, os tempos de quadros-chave de todos eles contam em conjunto. Com menos de dois tempos de quadros-chave, as duas funções retornam `Value`.

Por exemplo:

- `LoopOut()` repete a animação inteira até o elemento terminar.
- `LoopOut(LoopMode.PingPong)` oscila para a frente e para trás entre o primeiro e o último quadro-chave.
- `LoopOut(LoopMode.Offset)` em uma rotação com quadros-chave de `0` a `90` continua girando mais 90 graus a cada vez.
- `LoopOut(LoopMode.Cycle, 2)` reproduz os quadros-chave anteriores uma vez e depois repete apenas os dois últimos.
- `LoopIn(LoopMode.Continue)` mantém um movimento antes do primeiro quadro-chave, na velocidade inicial dele.

`Offset` e `Continue` somam valores, então funcionam com números e com valores compostos de números, como posições, tamanhos e cores. Em outros tipos de valores, como interruptores, eles interrompem a expressão com um erro, e a propriedade mostra o valor sem a expressão. `Cycle` e `PingPong` funcionam com todos os tipos de valores.

### Editar por baixo de uma expressão {/* #editing-under-an-expression */}

Enquanto uma propriedade tem uma expressão, o campo dela mostra o resultado da expressão, e você ainda pode editar o valor que está por baixo:

- Um valor que você digita ou escolhe substitui o valor por baixo da expressão: o quadro-chave no indicador de reprodução ou, entre quadros-chave, o próximo, ou o valor definido quando não há quadros-chave. Entre quadros-chave, o campo mostra o resultado no quadro-chave que está sendo editado.
- Digitar em uma caixa de um ponto, tamanho ou retângulo, ou em uma das caixas R, G e B de uma roda de cores, altera apenas esse componente do valor por baixo da expressão. Os outros componentes mantêm os próprios valores.
- Arrastar uma caixa move o valor por baixo da expressão na quantidade arrastada. Com `Value + 50` sobre `100`, o campo mostra `150`, e arrastá-lo até `160` faz o valor passar a `110`.
- Quando você clica em uma caixa para digitar, ela mostra o valor por baixo da expressão e volta a mostrar o resultado quando você sai dela.

Isso funciona para números, caixas de pontos, tamanhos e retângulos, cores e as rodas de cores da aba [Gradação de cor](../reference/tool-tabs/color-grading.md), interruptores, escolhas, tempos, fontes e suavizações. Os editores que alteram um objeto, como pincéis, canetas, transformações e listas, e os campos de texto permanecem desativados enquanto uma expressão está definida.

## Fonte {/* #source */}

- [`ComponentAnimations.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Animation/ComponentAnimations.cs)
- [`PropertyEditorMenu.axaml`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml)
- [`CombinedEditorAttribute.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Core/CombinedEditorAttribute.cs) / [`PropertyPair.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Editor.Components/PropertyEditors/ViewModels/PropertyPair.cs)
- [`ComponentExpression.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Engine/Engine/Expressions/ComponentExpression.cs)
- [`ExpressionGlobals.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals.cs) / [`ExpressionGlobals{T}.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals%7BT%7D.cs) / [`WiggleNoise.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Engine/Engine/Expressions/WiggleNoise.cs)
- [`ExpressionGlobals{T}.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Engine/Expressions/ExpressionGlobals%7BT%7D.cs) / [`LoopMode.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Engine/LoopMode.cs) / [`KeyFrameContinuation.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Animation/KeyFrameContinuation.cs) / [`ComponentAnimations.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Engine/Animation/ComponentAnimations.cs) (`LoopOut`, `LoopIn` e `WiggleValue`)
- [`VectorValues.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/PropertyEditors/VectorValues.cs) / [`GradingColorComponentsEditor.cs`](https://github.com/b-editor/beutl/blob/2c662378061e338f16e0f6f70e03704c172c5891/src/Beutl.Controls/PropertyEditors/GradingColorComponentsEditor.cs) (edição de um componente por baixo de uma expressão)
- [`PropertyEditorMenu.axaml.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/PropertyEditorMenu.axaml.cs) / [`ExpressionEditorFlyout.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor.Components/PropertyEditors/Views/ExpressionEditorFlyout.cs) / [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs)
- [`Strings.resx`](https://github.com/b-editor/beutl/blob/002aefdf04748db026dfeaf506d5e465576ca08c/src/Beutl.Language/Strings.resx)
