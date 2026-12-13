---
title: エディタとの連携
description: 公開された拡張契約を使って、コマンド、プロパティエディタ、MCP ツール、要素のソースを登録し、ブラウザのダウンロードを引き受けます。
sidebar_position: 7
---

Beutl 2.0.0-preview.20 は、これらの契約を `Beutl.Extensibility` から公開しています。[preview.20 の SDK](create-csproj.md) を使い、拡張機能を再ビルドしてください。以前のプレビューでは、名前空間が同じままアセンブリ間を移動した契約型があります。

## コマンド {/* #commands */}

`ViewExtension.ContextCommands` からコマンド定義を返します。各定義には固定の `Id` が必要です。キーマップはこの ID で割り当てを保存します。`IContextCommandHandler` と、以前のコマンド名による振り分けは削除されています。

- 開いているエディタやツールのコンテキストを使う場合は、`ContextCommandDefinition<TContext>` に `ExecuteOnAsync` と、必要に応じて `CanExecuteOn` を設定します。
- 自分のタブが開いていなくても使えるコマンドは、`ContextCommandDefinition` に `Scope = ContextCommandScope.Extension`、`ExecuteAsync`、必要に応じて `CanExecute` を設定します。アクティブなエディタも存在するとは限らないため、使用前に `execution.EditorContext` を確認してください。
- パレットから実行したコマンドは、`execution.Interaction` の `ShowInputAsync` と `ShowQuickPickAsync` で入力や選択を求められます。キーボードからの実行では `null` です。各要求の完了を待ち、結果が `null` なら中止し、`execution.CancellationToken` も確認してください。
- 実行可能な状態が変わるハンドラーは `IContextCommandStateNotifier` を実装します。アクティブなエディタの状態に依存する共有の拡張機能は `IContextCommandEditorStateNotifier` を実装できます。

次のコマンドは、アクティブなエディタの再生位置を先頭へ移します。

```csharp
using Beutl;
using Beutl.Editor.Services;
using Beutl.Extensibility;

[Export]
public sealed class SeekCommands : ViewExtension
{
    public override IEnumerable<ContextCommandDefinition> ContextCommands =>
    [
        new ContextCommandDefinition("example.seekStart", "Go to start")
        {
            Scope = ContextCommandScope.Extension,
            CanExecute = execution =>
                execution.EditorContext?.GetService(typeof(IEditorClock)) is IEditorClock,
            ExecuteAsync = execution =>
            {
                if (execution.EditorContext?.GetService(typeof(IEditorClock)) is IEditorClock clock)
                    clock.Seek(MediaTime.Zero);
                return Task.CompletedTask;
            }
        }
    ];
}
```

別の拡張機能の定義を実行するときは、`CanRun(context, execution)` を確認してから `RunAsync(context, execution)` を呼びます。シーンエディタの再生と一時停止を切り替えるコマンドの ID は `editor.playPause` です。再生を開始するには、代わりに `IPreviewPlayer.Play()` を呼んでください。[再生との連携](pitfalls.md#the-playhead-during-playback)を参照してください。

preview.17 以降、`ToolWindowExtension` も自身の `ContextCommands` から定義を返せます。Beutl は `TryCreateContext` が返した `IToolWindowContext` をウィンドウの `DataContext` に設定し、キー入力がウィンドウに届くと、`ContextCommandDefinition<TContext>` をそのコンテキストで実行します。そのため、`TContext` にはそのコンテキストの型を指定してください。これらのコマンドはキーマップの設定にウィンドウの名前で表示され、ユーザーが割り当てたキーはほかのコマンドと同じように保存されます。

## プロパティエディタ {/* #property-editors */}

拡張機能のアセンブリでは、`RegisterEditors(PropertyEditorRegistry)` を `protected override` でオーバーライドします。以前の `MatchProperty`、`TryCreateContext`、`TryCreateControl` のオーバーライドと `DefaultHandler` は削除されています。

<div style={{ overflowX: 'auto' }}>

| 登録方法 | 用途 | 表示される場所 |
| --- | --- | --- |
| `Register<TValue, TContext>` | 独自の `IPropertyEditorContext` と Avalonia の `Control` | プロパティパネル。ノード、リスト項目、設定では `PropertyEditorOptions` に対応するコントロールのファクトリーを渡した場合のみ |
| `RegisterGroup<TContext>` | 選んだ複数のプロパティアダプターを 1 つのエディタで編集 | プロパティパネル |
| `RegisterValue<TValue, TEdit>` | `IValueEditorContext<TEdit>` と `IValueEditorControl<TEdit>` を組み合わせる標準エディタ | プロパティパネル、ノード、リスト項目、設定 |

</div>

`Register` と `RegisterValue` は、値の型が `TValue` と完全に一致するプロパティを選びます。特定の所有者やプロパティに絞る場合は `PropertyEditorOptions.Match` を設定します。`Register` では `CreateNodeControl`、`CreateListItemControl`、`CreateSettingsControl` で各表示場所に対応します。省略した場所では、次の候補のエディタが選ばれます。

`IPropertyAdapter` と、そのジェネリック・アニメーション・式のインターフェースは **Beutl.Engine アセンブリ**にあり、名前空間は **`Beutl.Extensibility`** です。`GetCoreProperty()` は削除されています。アダプターが元の `Beutl.IProperty` を公開している場合は `GetEngineProperty()` で取得できます。`IAnimatablePropertyAdapter.Animation` は `IKeyFrameAnimation?`、ジェネリック版は `KeyFrameAnimation<T>?` です。

次の登録は、`TextBlock.Text` の既定エディタを包みます。`TryCreateDefault` で内側のコンテキストを作り、`TryCreateControl` で呼ぶたびに新しいコントロールを作ります。内側のエディタの登録を上書きしないよう、ラッパーのコンテキストは別にしてください。visitor、UI 状態の保存・復元、破棄は内側に転送します。

```csharp
using System.Text.Json.Nodes;
using Avalonia;
using Avalonia.Controls;
using Beutl.Extensibility;
using EngineText = Beutl.Graphics.Shapes.TextBlock;

[Export]
public sealed class TextPropertyEditors : PropertyEditorExtension
{
    protected override void RegisterEditors(PropertyEditorRegistry registry)
    {
        registry.Register<string?, WrappedTextContext>(
            property =>
            {
                if (!registry.TryCreateDefault(property, out var inner))
                    throw new InvalidOperationException("No default text editor.");
                return new WrappedTextContext(this, inner);
            },
            context =>
            {
                if (!registry.TryCreateControl(context.Inner, out var control))
                    throw new InvalidOperationException("No control for the text editor.");
                return new Border { Padding = new Thickness(4), Child = control };
            },
            new PropertyEditorOptions
            {
                Match = property => property.ImplementedType == typeof(EngineText)
                    && property.GetEngineProperty()?.Name == nameof(EngineText.Text)
            });
    }
}

public sealed class WrappedTextContext(
    PropertyEditorExtension extension, IPropertyEditorContext inner) : IPropertyEditorContext
{
    public PropertyEditorExtension Extension { get; } = extension;

    public IPropertyEditorContext Inner { get; } = inner;

    public void Accept(IPropertyEditorContextVisitor visitor)
    {
        visitor.Visit(this);
        Inner.Accept(visitor);
    }

    public void ReadFromJson(JsonObject json) => Inner.ReadFromJson(json);

    public void WriteToJson(JsonObject json) => Inner.WriteToJson(json);

    public void Dispose() => Inner.Dispose();
}
```

複数のプロパティを書き換えるエディタでは、[履歴の編集セッション](pitfalls.md#one-undo-step-for-several-changes)を使ってください。複数の表示場所で同じ Avalonia コントロールを共有しないでください。

### 複数の要素を選んだとき {/* #several-selected-elements */}

preview.13 以降、タイムラインで複数の要素を選ぶと、プロパティパネルはそれらをまとめて編集します。パネルは要素の 1 つのコピーを、選んだすべての要素が持つプロパティだけに絞って表示し、要素が 1 つのときと同じように、コピーのプロパティに対してコンテキストを作ります。コピーに書き込んだ変更は、選んだ各要素の対応するプロパティにも繰り返され、1 回の元に戻す操作にまとまります。渡されたプロパティアダプターを通して書き込んでください。プロジェクトから探した別のオブジェクトなどに加えた変更は、繰り返されません。

`PropertyEditorViewModel` から派生したコンテキストは、複数の要素を表しているかどうかを知ることができます。そのとき `EditsSeveralElements` は `true` になり、`ValueDifference.Value` には、ほかの要素の値が表示中の値とどう違うかの説明が入ります。違いがなければ `null` です。値が違う間、エディタのメニューには **「すべての要素をこの値にする」** が表示され、`CanMatchOtherElements` が `true` なら `MatchOtherElements()` を呼びます。`PropertyEditorViewModel<TValue>` は、表示中の値をすべての要素に書き込むようにこの 2 つを実装しています。別の方法で値をそろえる必要があるエディタではオーバーライドしてください。

### 式の下の値を編集する {/* #editing-under-an-expression */}

preview.15 以降、プロパティは式の下にキーフレームや設定値を保持し、式はそれを `Value` として読めます。値のエディタは、欄に式の結果を表示したまま、その値を編集できます。`PropertyEditorViewModel` から派生したコンテキストは、`CanEditUnderExpression` で `true` を返すと、これに対応します。返さない場合は、これまでどおり、プロパティに式がある間 `CanEdit` は `false` のままです。対応させるのは、値全体を置き換えるエディタだけにしてください。ブラシやリストのようにオブジェクトをその場で変更するエディタは、式の結果を編集してしまいます。

式があるとき、入力した値は `ReplaceUnderExpression(underlying, shown, input)` の戻り値として書き込まれます。既定は `input` です。成分ごとに欄があるエディタは `ComponentAnimations.ReplaceEditedComponents(underlying, shown, input)` を返すと、ユーザーが入力しなかった成分にそれぞれの値を残せます。ドラッグやホイールの操作は、欄が動いた分だけ、`OffsetValue(value, from, to)` を通して式の下の値を動かします。既定では、`Point` や `Color` のように `ComponentAnimations` が分離できる型は成分ごとにずらし、それ以外の型では `to` をそのまま使うため、数値のエディタではオーバーライドします。

```csharp
using Beutl.Animation;
using Beutl.Editor.PropertyEditors;
using Beutl.Extensibility;

// Edits a ratio from 0 to 1 as a percentage.
public sealed class PercentEditorContext(IPropertyAdapter<float> property)
    : PropertyEditorViewModel<float, double>(property)
{
    protected override bool CanEditUnderExpression => true;

    // A drag moves the value under the expression by as much as the field moved.
    protected override float OffsetValue(float value, float from, float to) => NumericOffset.Add(value, from, to);

    protected override double ToEdit(float value) => value * 100.0;

    protected override float FromEdit(double edit) => (float)(edit / 100.0);
}
```

このコンテキストは、`Beutl.Controls.PropertyEditors` の `NumberEditor<double>` をコントロールにして、`RegisterValue<float, double>` で登録します。`IValueEditorContext<TEdit>` には既定の実装を持つメンバーが追加され、Beutl のコントロールはこれらを呼びます。`PreviewEdit(value, relative)` は、入力したテキストを `relative` が `false` で、ドラッグとホイールの操作を `true` でプレビューします。`GetIncrementValue(shown)` は次の操作の起点になる値を返し、`TryGetFocusedEditValue` と `PreviewFocusedEdit` は、欄にフォーカスがある間、式の下の値を表示し、受け取ります。独自のコントロールも同じように呼んでください。

入力を欄の表示と比べるだけでは、欄にすでに表示されている値をユーザーが入力したとき、どの成分が入力されたのかを区別できません。preview.16 以降、どの欄を変更したかを知っているコントロールは、成分 `i` のビット `i` を立てた値でそれを `PreviewEdit(value, relative, editedComponents)` に渡します。Beutl のベクトル、相対位置、相対矩形のエディタはこの方法を使います。`PropertyEditorViewModel<TValue, TEdit>` から派生したコンテキストは、続けて `ReplaceUnderExpression(underlying, shown, input, editedComponents)` を呼び、これは既定では成分を受け取らないオーバーロードを呼びます。成分ごとに欄があるエディタは、これをオーバーライドして `ComponentAnimations.ReplaceEditedComponents(underlying, input, editedComponents)` を返してください。これは、印の付いた成分を `input` から取り、`underlying` のほかの成分を残します。

## MCP ツール {/* #mcp-tools */}

`McpToolExtension` を継承すると、Beutl のライブ MCP エンドポイントにツールを追加できます。`McpToolDefinition`、`McpToolCall`、`McpToolResult`、`McpToolContent`、`McpTextContent`、`McpImageContent` は、すべて **`Beutl.Extensibility`** にあります。以前の `Beutl.Editor.Services.Mcp` 名前空間は、拡張機能用の契約ではありません。

`Tools` は毎回同じ定義を返し、UI の状態に依存させないでください。ホストはバックグラウンドスレッドから読むことがあります。衝突を避けるため、ツール名に拡張機能固有の接頭辞を付けてください。名前は 1～128 文字で、ASCII の英数字、`_`、`-`、`.` が使えます。引数のスキーマは `type` が `object` の JSON オブジェクトである必要があります。`instanceId` はホストが予約しています。

`InvokeAsync` は UI スレッドで呼ばれます。重い処理は別のスレッドへ移し、キャンセルを確認してください。`await` の間にエディタが閉じることがあるため、完了後にはサービスを取得し直します。呼び出し側が対処できる失敗は `McpToolResult.Error(...)` で返してください。`McpToolResult.Json(value)` は JSON の値をテキストとして返し、値がオブジェクトのときは構造化コンテンツとしても返します。preview.18 以降、このテキストは 1 行で書き出され、ASCII 以外の文字はそのまま残ります。

`McpToolCall.EditorContext` は呼び出しが対象にするエディターで、対象がないときは `null` です。preview.20 以降、エージェントタブのスレッドからの呼び出しには、そのスレッドのタブのエディターが渡されます。そのプロジェクトは、ウィンドウが別のプロジェクトを表示している間、バックグラウンドで読み込まれているだけのことがあります。ほかのクライアントからの呼び出しには、呼び出しの開始時に Beutl で選択されていたタブのエディターが渡されます。バックグラウンドのプロジェクトのエディターは画面に表示されていません。エディターのサービスを通して操作し、ユーザーが見ていることを前提にしないでください。

```csharp
using Beutl.Editor.Services;
using Beutl.Extensibility;

[Export]
public sealed class PlayheadTool : McpToolExtension
{
    private const string ToolName = "example.read_playhead";

    public override IReadOnlyList<McpToolDefinition> Tools { get; } =
    [
        new(ToolName, "Read the editor playhead as a time span.")
        {
            ReadOnlyHint = true,
            OpenWorldHint = false
        }
    ];

    public override ValueTask<McpToolResult> InvokeAsync(
        McpToolCall call, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (call.Name != ToolName)
            return ValueTask.FromResult(McpToolResult.Error("Unknown tool."));
        if (call.EditorContext?.GetService(typeof(IEditorClock)) is not IEditorClock clock)
            return ValueTask.FromResult(McpToolResult.Error("No scene editor is available."));

        return ValueTask.FromResult(
            McpToolResult.Text(clock.CurrentTime.Value.ToTimeSpan().ToString()));
    }
}
```

## 要素のソース {/* #element-sources */}

`ElementDescription`、`ElementSource` とソースハンドラーの契約は **`Beutl.Extensibility`** にあります。要求は `IElementAdder.AddAsync`（`Beutl.Editor.Services`）に渡します。`Start` は `MediaTime`、`Length` は nullable な `MediaTime` です。`Length: null` ならハンドラーが長さを決めるか維持し、ゼロは明示的に長さゼロを要求します。

組み込みのソースは `ElementSource.File`、`ElementSource.EngineObject`、`ElementSource.ElementTemplate`、`ElementSource.ElementSetTemplate` です。`ElementSetTemplate` は、保存された `ElementSet` から複数の完全な要素とそれらのグループを作成します。名前、長さ、トランスフォームと、互いの開始位置・レイヤーの関係を保つため、名前、長さ、位置を指定した要求は拒否されます。

```csharp
using Beutl;
using Beutl.Editor.Services;
using Beutl.Extensibility;
using Beutl.Graphics.Shapes;

public static class ElementRequests
{
    public static ValueTask<ElementAddResult> AddRectangleAsync(
        IElementAdder adder, CancellationToken cancellationToken)
        => adder.AddAsync(
            [new ElementDescription(
                Start: MediaTime.Zero,
                Length: MediaTime.FromSeconds(1),
                Layer: 0,
                Source: new ElementSource.EngineObject(() => new RectShape()),
                Name: "Rectangle")],
            cancellationToken);
}
```

組み込みのファイルとエンジンオブジェクトのハンドラーは `Length` を必要とします。動画と音声のファイルは、代わりにそのメディアの長さになります。preview.11 以降、トランスフォームのグループが `Drawable` の作成した空のグループのままの新しい描画オブジェクトは、ユーザーが追加する描画オブジェクトと同じく `TranslateTransform`、`RotationTransform`、`ScaleTransform` を持った状態で始まり、`Position` はその `TranslateTransform` に入ります。独自のトランスフォームを設定した描画オブジェクトはそれを保ち、`Position` は `TranslateTransform` を追加します。既存の要素にオブジェクトを追加する `IElementObjectService.Add` と `InsertAt` も、空のグループを同じように埋めます。これらで追加する描画オブジェクトに、独自に `TranslateTransform` を追加しないでください。

preview.11 以降は、2 つのフラグで、要求をバッチ内のほかの要求に対して配置できます。`FollowsPrevious` を指定した要求は、同じ `Layer` にある直前の要求が終わる位置から始まります。この位置は、直前の要求のソースを開くまで決まりません。レイヤーの最初の要求は `Start` から始まります。`StacksAboveScene` を指定した要求は、バッチ内でこの指定を持つ最初の要求が追加される時点で、シーンにあるものより上に置かれ、`Layer` はそこから数えます。ロックされたレイヤーは数えないため、ロックによって拒否される要求はありません。

```csharp
using Beutl;
using Beutl.Editor.Services;
using Beutl.Extensibility;

public static class SequenceRequests
{
    // Places the files one after another on layer 0.
    public static ValueTask<ElementAddResult> AddInSequenceAsync(
        IElementAdder adder, IReadOnlyList<string> files, CancellationToken cancellationToken)
        => adder.AddAsync(
            [.. files.Select(file => new ElementDescription(
                Start: MediaTime.Zero,
                Length: MediaTime.FromSeconds(5),
                Layer: 0,
                Source: new ElementSource.File(file))
            {
                FollowsPrevious = true
            })],
            cancellationToken);
}
```

独自のソースを追加するには、`ElementSource` を継承する record を作り、エクスポートした `ElementSourceHandlerExtension` から `ElementSourceHandlerRegistration` を返します。各 `IElementSourceHandler` は対象の型と完全に一致する `SourceType` を宣言し、次の 2 段階を実装します。

1. `PreflightAsync` は要求を検証し、`ElementSourcePreflightResult.Ready(preflight, targetLayers)` または `Rejected(failure)` を返します。対象レイヤーは最低 1 つ予約してください。返した `IElementSourcePreflight` はホストが所有し、バッチ完了後に非同期で破棄します。
2. `MaterializeAsync` はその状態を使い、`ElementSourceMaterializationResult.Materialized(new ElementMaterialization(...))` または `Rejected(failure)` を返します。結果には主となる要素、付随する要素、グループ、一時リソースのリースを含められます。作成後も必要なリソースは、一時リースではなく、返す要素のグラフに所有させてください。要素どうしの開始位置とレイヤーの関係を保つ場合は `KeepsArrangement` を `true` にします。ホストは要素をまとめて最も近い空き位置へ移動し、そのまま追加します。`false` の場合は、重なりに合わせて要素を 1 つずつ配置します。

登録の既定値は `ElementSourceHandlerRegistrationMode.Add` です。同じソース型の既存ハンドラーを意図的に置き換える場合にだけ `Replace` を使ってください。

## ブラウザのダウンロード {/* #browser-downloads */}

preview.12 以降、`BrowserDownloadExtension` は、[ブラウザ](../reference/tool-tabs/web-browser.md)タブのページがダウンロード用に提供するファイルを引き受け、独自の方法でエディタに追加できます。たとえば、音声合成サイトが生成した音声を、そのセリフとともに配置できます。ページがファイルを提供すると、ブラウザは各 `BrowserDownloadExtension` に順に `Claim` で問い合わせ、最初に引き受けた拡張機能が処理します。拡張機能に問い合わせるのは、保存済みのプロジェクトにある保存済みのシーンに、エディタがファイルを追加できる間だけです。それ以外のときは、通常どおり保存先を確認します。

- `Claim(BrowserDownloadOffer)` は、提供されるファイルごとに UI スレッドで呼ばれます。提供の内容だけで判断してすぐに戻り、ファイルをブラウザに任せる場合は `null` を返してください。`Page` は表示中のページ、`SuggestedName` はページかサーバーが示したファイル名、`Source` はファイルのアドレスです。ページのスクリプトが生成したファイル（`IsGenerated`）には再び要求できるアドレスがないため、`Source` はそのファイルの提供元とされるサイトになります。`Claim` で例外が発生するとログに記録され、次の拡張機能に問い合わせます。
- preview.15 以降、`RequestMethod` は `Source` が応答したリクエストのメソッド（GET やフォームの POST など）で、ブラウザが知らない場合は `null` です。`CanRequestAgain` は、GET に応答したファイルでだけ `true` になり、生成されたファイル、ほかのメソッド、不明なメソッドでは `false` です。このようなアドレスを再び要求すると、失敗したり、フォームの処理を繰り返したりすることがあります。`Source` を自分で要求せず、提供を引き受けて、受け取り済みのレスポンスをブラウザに保存させてください。
- `BrowserDownloadClaim.PageScript` は、ファイルを提供したページでブラウザがすぐに評価する JavaScript の式です。このとき、ページにはまだファイルを生成した内容が表示されています。値が文字列であれば、`ImportAsync` はどのプラットフォームでも、その文字列をそのまま `PageData` として受け取ります。スクリプトが失敗した場合や文字列以外の値になった場合、ユーザーが確定してから 5 秒以内にページが応答しない場合は、`PageData` は `null` です。ページからの入力として扱ってください。`Description` は、ダウンロードのバーでファイル名の代わりに表示されます。
- ダウンロードは引き続きユーザーがバーで確定するため、ページが単独で何かを追加することはできません。確定すると、ブラウザはダウンロードのオプションを表示せずにファイルをプロジェクトの `resources/downloads` フォルダーに保存し、そのフルパスを `FileName` に入れて、UI スレッドで `ImportAsync` を呼びます。エディタのサービスは `EditorContext` から取得してください。`ImportAsync` が完了するまで、パッケージは読み込まれたままです。
- `false` を返すとファイルはブラウザに任され、画像・動画・音声のファイルは 1 つの要素としてタイムラインに追加されます。例外は、保存したファイルを追加できなかったこととしてバーに表示され、ファイルはフォルダーに残ります。ユーザーがバーでキャンセルするとトークンが取り消されます。`OperationCanceledException` はそのまま伝播させてください。バーにはキャンセルとして表示されます。

```csharp
using Beutl;
using Beutl.Editor.Services;
using Beutl.Extensibility;

[Export]
public sealed class SpeechDownloads : BrowserDownloadExtension
{
    public override BrowserDownloadClaim? Claim(BrowserDownloadOffer offer)
    {
        if (offer.Page.Host != "speech.example"
            || !string.Equals(Path.GetExtension(offer.SuggestedName), ".mp3", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return new BrowserDownloadClaim
        {
            // The line the page spoke, read while the page still shows it.
            PageScript = "document.querySelector('#text')?.value ?? ''",
            Description = "Add the speech, named after its line"
        };
    }

    public override async ValueTask<bool> ImportAsync(
        BrowserDownloadImportContext context, CancellationToken cancellationToken)
    {
        if (context.EditorContext.GetService(typeof(IElementAdder)) is not IElementAdder adder)
            return false;

        MediaTime start = context.EditorContext.GetService(typeof(IEditorClock)) is IEditorClock clock
            ? clock.CurrentTime.Value
            : MediaTime.Zero;
        ElementAddResult result = await adder.AddAsync(
            [new ElementDescription(
                Start: start,
                Length: MediaTime.FromSeconds(5),
                Layer: 0,
                Source: new ElementSource.File(context.FileName),
                Name: context.PageData ?? "")
            {
                StacksAboveScene = true
            }],
            cancellationToken);
        if (!result.IsSuccess)
            throw new InvalidOperationException(result.Failure!.Message, result.Failure.Exception);

        return true;
    }
}
```

preview.12 以降は、シーンエディタの `IEditorContext` から `IExtensionProvider` も取得できます。その `Extensions` と `GetDescriptors<T>()` は登録された拡張機能をメタデータとして列挙し、`TryAcquire` は 1 つの処理のあいだ拡張機能を確保するリースを返します。ブラウザも、各 `BrowserDownloadExtension` をこの方法で呼び出しています。処理が終わったらリースを破棄してください。

### ページのメディアをダウンロードする {/* #downloading-the-pages-media */}

preview.14 以降、`BrowserDownloadExtension` は、ブラウザタブのメニューの **「ファイルをダウンロード…」** も処理できます。視聴ページの動画を見つけるダウンローダーなどに使います。`TryDownloadPageAsync` をオーバーライドしてください。`Claim` と `ImportAsync` には、すべてのファイルをブラウザに任せる既定の実装ができたため、このコマンドだけを実装する拡張機能も作れます。

- ブラウザはコマンドの実行時に、表示中のページのアドレスを読み取ります。そのため、`pushState` で動画を切り替えたプレーヤーでは、切り替え後のアドレスになります。ブラウザはそのアドレスを、ページのタイトルが分かればタイトルとともに、各 `BrowserDownloadExtension` に順に渡し、いずれかが `true` を返すまで続けます。どれも処理しなかった場合は、そのページのダウンロードのオプションを開きます。PDF などのファイルを表示しているページは、拡張機能に問い合わせずにダウンロードのオプションを開きます。
- 呼び出しは UI スレッドで行われ、完了するまでパッケージは読み込まれたままです。処理しないページでは、すぐに `false` を返してください。処理するページでは、独自の進捗表示と保存先でメディアをダウンロードし、エディタに追加して、完了してから `true` を返します。ファイルの提供とは異なり、このコマンドはプロジェクトが保存されているかどうかにかかわらず拡張機能に届きます。
- ユーザーがバーでダウンロードをキャンセルするか、ブラウザタブを閉じると、トークンが取り消されます。例外が発生するとコマンドは終了してバーに失敗が表示され、ほかの拡張機能には問い合わせません。

```csharp
using Beutl.Extensibility;

[Export]
public sealed class VideoPageDownloads : BrowserDownloadExtension
{
    public override async ValueTask<bool> TryDownloadPageAsync(
        IEditorContext editorContext, Uri page, string? pageTitle, CancellationToken cancellationToken)
    {
        if (page.Host != "video.example")
            return false;

        // Your own downloader: it resolves the page's streams, saves the video
        // and adds it to the editor, observing the token.
        await VideoDownloader.DownloadAsync(editorContext, page, pageTitle, cancellationToken);
        return true;
    }
}
```

## 復旧した要素の修復 {/* #element-recovery */}

独自のエディタも、通常の編集前に `Scene.IsElementLocked(element)` を確認してください。ユーザーによるロックだけでなく、復旧のために保存が保護されている要素も対象です。保護の原因となる値やオブジェクトを除去・置換する修復では、通常の公開プロパティ・キーフレーム・コレクション API で変更した後、同じシーンを監視する `HistoryManager` を渡して `ElementRecoveryService.TryCompleteRepair(element, history)`（`Beutl.Editor.Services`）を呼びます。その後、同じ履歴トランザクションを確定してください。

このメソッドは、残る障害がなく保存を再開できた場合に `true` を返します。保護されていない場合や別の障害が残る場合は `false` です。メソッド自身は履歴を確定しません。元に戻す操作では、保護と保持されていた元データも復元されます。

読み取られなかった保存データのメンバーは保持され、次回の保存でも書き戻されます。廃止したキーを意図的に捨てる場合は `Beutl.Serialization.DroppedMembersAttribute` を使い、同じ名前を別の意味で再利用しないでください。

## ソース

- [`ContextCommands.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/ContextCommands.cs) and [`ToolWindowExtension.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/ToolWindowExtension.cs)
- [`IContextCommandInteraction.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/IContextCommandInteraction.cs)
- [`PropertyEditorExtension.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/PropertyEditorExtension.cs)
- [`PropertyEditorRegistry.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/PropertyEditorRegistry.cs)
- [`PropertyEditorOptions.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/PropertyEditorOptions.cs)
- [`IPropertyAdapter.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Extensibility/IPropertyAdapter.cs)
- [`McpToolExtension.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/McpToolExtension.cs)
- [`McpToolDefinition.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/McpToolDefinition.cs)
- [`McpToolCall.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/McpToolCall.cs)
- [`McpToolResult.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/McpToolResult.cs)
- [`ElementDescription.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/ElementDescription.cs)
- [`ElementSourceHandlerExtension.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/ElementSourceHandlerExtension.cs)
- [`IElementAdder.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor/Services/IElementAdder.cs) and [`IElementObjectService.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor/Services/IElementObjectService.cs)
- [`CanonicalTransformLayout.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor/Services/CanonicalTransformLayout.cs)
- [`BrowserDownloadExtension.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/BrowserDownloadExtension.cs) and [`browser-downloads.md`](https://github.com/b-editor/beutl/blob/main/docs/extension-authoring/browser-downloads.md)
- [`WebBrowserTabViewModel.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor.Components/WebBrowserTab/ViewModels/WebBrowserTabViewModel.cs) and [`WebBrowserTabView.Downloads.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor.Components/WebBrowserTab/Views/WebBrowserTabView.Downloads.cs)
- [`IExtensionProvider.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/IExtensionProvider.cs)
- [`ElementRecoveryService.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor/Services/ElementRecoveryService.cs)
- [`Scene.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.ProjectSystem/ProjectSystem/Scene.cs)
- [`DroppedMembersAttribute.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Core/Serialization/DroppedMembersAttribute.cs)
- [`PropertyEditorViewModel.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel.cs) and [`PropertyEditorViewModel{TValue}.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel%7BTValue%7D.cs)
- [`PropertyEditorViewModel{TValue,TEdit}.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor/PropertyEditors/PropertyEditorViewModel%7BTValue,TEdit%7D.cs), [`IValueEditorContext.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Extensibility/IValueEditorContext.cs) and [`NumberEditor.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Controls/PropertyEditors/NumberEditor.cs)
- [`ComponentAnimations.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Animation/ComponentAnimations.cs) and [`NumericOffset.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Animation/NumericOffset.cs)
