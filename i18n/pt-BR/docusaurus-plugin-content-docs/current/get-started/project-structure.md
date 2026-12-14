---
title: Estrutura do projeto
description: Explicação dos arquivos gerados em um projeto do Beutl
sidebar_position: 3
---

Quando você cria um projeto chamado `MyProject`, o Beutl cria esta estrutura de diretórios:

```text
MyProject/
├── MyProject.bep
└── MyProject/
    └── MyProject.scene
```

Os dados de projeto, cena e elemento são JSON. A mídia e os metadados do Git têm formatos próprios.

## `MyProject.bep` {/* #myprojectbep */}

O arquivo do projeto registra as cenas do projeto.

## `MyProject.palettes.json` {/* #palettes-file */}

As [paletas de cores](../reference/tool-tabs/element-property.md#picking-colors-and-palettes) do projeto, aquelas salvas com **Salvar neste projeto**, ficam neste arquivo ao lado do arquivo do projeto, e não dentro dele, já que o arquivo do projeto guarda apenas o que o projeto renderiza. O Beutl cria o arquivo quando a primeira paleta desse tipo é salva e o remove junto com a última.

## `MyProject.scene` {/* #myprojectscene */}

O arquivo da cena armazena o tamanho, a taxa de quadros, a taxa de amostragem, a [disposição dos alto-falantes](./multichannel-audio.md), o tempo, o volume principal e os elementos da linha do tempo da cena. Cada cena de um projeto tem a própria taxa de quadros, taxa de amostragem e disposição dos alto-falantes.

## `*.belm` {/* #belm */}

Cada arquivo de elemento armazena a posição na linha do tempo, a duração, a camada, o nome e as configurações de desenho, som e efeitos.

## `.beutl` {/* #beutl */}

O Beutl armazena aqui o estado local da interface, incluindo a disposição dos painéis e o estado de exibição do editor, e a miniatura que a tela inicial mostra para o projeto, em `.beutl/thumbnails`.

Quando um projeto é fechado, o Beutl registra a cena que estava selecionada em `.beutl/view-state/<nome do arquivo do projeto>.config`, e o projeto abre nessa cena da próxima vez. Sem esse registro, ou quando o projeto não tem mais essa cena, o projeto abre na última cena. O registro é gravado apenas quando o projeto é fechado, então, após uma falha, o projeto abre na cena do último fechamento normal.

## Arquivos do Git {/* #git-files */}

Quando o [controle de versão](../reference/tool-tabs/version-control.md) está ativado, o projeto usa um repositório Git padrão. Um repositório criado para o projeto tem um diretório `.git`; um projeto dentro de um repositório existente pode usar esse repositório que o contém.

O estado local da interface em `.beutl` é excluído do histórico do projeto. Consulte [Controle de versão](../reference/tool-tabs/version-control.md) para gravar e restaurar versões.

## Arquivos alterados fora do Beutl {/* #changed-on-disk */}

Outro programa, como o Git, uma ferramenta de sincronização ou as próprias ferramentas de um agente de IA, pode reescrever um arquivo de cena ou arquivos de elementos enquanto o projeto está aberto. O Beutl verifica isso quando o projeto é exibido de novo e antes de cada salvamento, inclusive o salvamento automático.

- Quando o projeto é exibido de novo e a cena não tem edições não salvas, o Beutl lê os arquivos novamente e avisa. Você pode desfazer isso como uma única etapa.
- Quando a cena tem edições não salvas, os arquivos não podem ser lidos ou a alteração afeta um elemento bloqueado, o aviso **Alterado no disco** oferece **Ler novamente** e **Sobrescrever**. O mesmo aviso aparece no lugar de um salvamento que gravaria por cima da outra alteração.

O arquivo do projeto (`.bep`), incluindo a lista de cenas dele, não é lido novamente.

## Compatibilidade de versões {/* #version-compatibility */}

**Os projetos salvos na 2.0.0-preview.17 ou posterior exigem a 2.0.0-preview.17 ou posterior.** Se você precisar abrir um projeto na preview.16 ou anterior, faça backup de toda a pasta do projeto antes de atualizar.

- **preview.20 (mínimo: 2.0.0-preview.17)**: a versão mínima não mudou, então os projetos salvos na preview.20 ainda abrem na preview.17. As versões anteriores à preview.20 ignoram a **Origem do contorno** da [Extrusão](../reference/library/3d-objects/extrusion.md) e extrudam apenas formas e texto.
- **preview.18 (mínimo: 2.0.0-preview.17)**: a versão mínima não mudou, então a preview.17 abre os projetos salvos na preview.18. Ela ignora as novas configurações de chanfro e de desenho 2D de uma [Extrusão](../reference/library/3d-objects/extrusion.md) e não consegue desenhar uma cena que [mostra a si mesma](../reference/library/references/scene-reference-video.md#referenced-scene-referencedscene).
- **preview.17 (mínimo: 2.0.0-preview.17)**: a taxa de quadros, a taxa de amostragem e a disposição dos alto-falantes passaram do nível do projeto para cada cena. A versão mínima foi elevada porque a preview.16 e as anteriores leem esses valores do arquivo do projeto e, de outra forma, reproduziriam todas as cenas a 30 fps, 44,1 kHz e estéreo. Quando a preview.17 abre um projeto mais antigo, as cenas sem configurações próprias herdam os valores do projeto, e o primeiro salvamento atualiza os campos de versão do arquivo do projeto.
- **preview.16 (mínimo: 2.0.0-preview.15)**: as expressões em componentes separados agora podem referenciar `Value` e `ValueAtTime`, que a preview.14 e as anteriores descartariam ao salvar. Consulte [Separar componentes](./keyframe.md#separate-components).
- **preview.11 – preview.15 (mínimo: 2.0.0-preview.11)**: as linhas de propriedades combinadas (como X e Y de Mover) salvam a expressão em um novo formato que as versões mais antigas perderiam ao salvar. Os arquivos de projeto, cena e elemento registram a versão mínima necessária, para que as compilações mais antigas se recusem a abri-los, mesmo que nenhuma expressão combinada seja usada. Consulte [Valores exibidos em uma única linha](./keyframe.md#joined-rows).
- **preview.10**: a ordem de desenho do efeito [Contorno](../reference/library/filter-effects/stroke.md) passou de `Style` para a **Ordem do contorno** da caneta. Os valores de `Style` salvos são convertidos ao carregar, mas as versões mais antigas ignoram a nova configuração e desenham os contornos por cima do conteúdo. Como a **Ordem do contorno** não é animável, as propriedades `Style` animadas são carregadas com o valor base.
- **preview.9**: os tempos da linha do tempo e da mídia são armazenados internamente como contagens inteiras de flicks (as cadeias de tempo antigas são convertidas ao carregar, enquanto o editor continua mostrando tempos legíveis). Da preview.9 à preview.16, a taxa de quadros e a taxa de amostragem eram armazenadas como configurações do projeto, preservando as taxas de quadros fracionárias como números racionais.

## Documentos relacionados {/* #related-documents */}

- [Criar um projeto](./create-project.md)
- [Controle de versão](../reference/tool-tabs/version-control.md)
- [Recuperar elementos danificados](./edit-element.md#recovering-damaged-elements)

## Fonte {/* #source */}

- [`ProjectService.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl/Services/ProjectService.cs)
- [`Project.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Core/Project.cs)
- [`Scene.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.ProjectSystem/ProjectSystem/Scene.cs)
- [`Element.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.ProjectSystem/ProjectSystem/Element.cs)
- [`EditorConstants.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Editor/EditorConstants.cs)
- [`GitCliVersionControlService.cs`](https://github.com/b-editor/beutl/blob/v2.0.0-preview.8/src/Beutl.Editor/VersionControl/GitCliVersionControlService.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl.Core/Serialization/FileFormat.cs)
- [`ProjectViewState.cs`](https://github.com/b-editor/beutl/blob/9953a97c9925706428da0095756c4736f216cd76/src/Beutl/Services/ProjectViewState.cs)
- [`ComponentExpression.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl.Engine/Engine/Expressions/ComponentExpression.cs)
- [`ProjectColorPaletteFile.cs`](https://github.com/b-editor/beutl/blob/48658e4918efab9d95204015c41a36864ca60dbc/src/Beutl.Core/ProjectColorPaletteFile.cs) / [`ProjectColorPaletteHost.cs`](https://github.com/b-editor/beutl/blob/48658e4918efab9d95204015c41a36864ca60dbc/src/Beutl/Services/ProjectColorPaletteHost.cs) / [`ProjectThumbnailService.cs`](https://github.com/b-editor/beutl/blob/dadee0db956ddb874ab88f48329bc84a5ce5cf6b/src/Beutl/Services/ProjectThumbnailService.cs)
- [`MediaTimeJsonConverter.cs`](https://github.com/b-editor/beutl/blob/f9cbaeef9da0077f6745010a2d69955e12c45187/src/Beutl.Core/JsonConverters/MediaTimeJsonConverter.cs)
- [`StrokeEffect.cs`](https://github.com/b-editor/beutl/blob/fb0eb00b07159f8c1a96c308b38958e29590686a/src/Beutl.Engine/Graphics/FilterEffects/StrokeEffect.cs)
- [`FileFormat.cs`](https://github.com/b-editor/beutl/blob/3c91433e54ac8a83c96bf80e899ec590a1c23c16/src/Beutl.Core/Serialization/FileFormat.cs)
- [`EditViewModel.DiskChanges.cs`](https://github.com/b-editor/beutl/blob/97ec3fb0e4a778a68c5de64aec537ec862dfdc5e/src/Beutl/ViewModels/EditViewModel.DiskChanges.cs)
