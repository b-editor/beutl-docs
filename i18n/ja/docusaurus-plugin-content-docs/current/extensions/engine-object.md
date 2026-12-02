---
title: EngineObject リファレンス
description: Beutl 2.x におけるプロパティオブジェクト、式、自動生成される Resource クラスの仕組み。
sidebar_position: 4
---

`EngineObject` は Beutl 2.x で描画やコンポジションに使うオブジェクトの基底クラスです。`Drawable`・`Shape`・`FilterEffect`・`Brush`・`Geometry` など、タイムラインに配置できる型の大半はこのクラスを継承しています。先にこのページに目を通しておくと、他の拡張機能ガイドを大幅に短く読めるはずです。

## `EngineObject` が提供するもの

- 値のプロパティ（`IProperty<T>`）、式を持つプロパティ（`IExpressionProperty<T>`）、リストのプロパティ（`IListProperty<T>`）。
- 派生クラスに必要なボイラープレート（入れ子の `Resource` クラス、`ToResource(...)` メソッド、`ScanPropertiesCore<T>()`）を自動生成するソースジェネレータ `Beutl.Engine.SourceGenerators`。
- 時間範囲・Z インデックス・有効/無効といった共通機能の組み込み実装。

## `EngineObject` の宣言

要点は 2 つだけです。クラスを `partial` にすること、コンストラクタで `ScanProperties<T>()` を呼ぶこと。

```cs
using Beutl.Engine;

namespace MyExtension;

public sealed partial class MySampleObject : EngineObject
{
    public MySampleObject()
    {
        ScanProperties<MySampleObject>();
    }
}
```

`partial` 修飾子があるおかげで、ソースジェネレータが `Resource` クラスや `ToResource` メソッドを追加できます。`ScanProperties<T>()` は宣言された `IProperty<T>` メンバを走査し、エディタが表示・アニメーション化・シリアライズできる形で登録します。

実際の拡張機能では `EngineObject` を直接継承するよりも、`Drawable` / `Shape` / `FilterEffect` などのサブクラスを継承するのが普通です。代表的な継承先は[共通の派生クラス](#共通の派生クラス)を参照してください。

## プロパティの宣言 {/* #declaring-properties */}

`Property`、`IProperty<T>`、`IExpressionProperty<T>`、`IListProperty<T>` は **Beutl.Core** の `Beutl` 名前空間にあります。`Property.CreateAnimatable` 拡張メンバを使うには `Beutl.Engine` もインポートします。

```cs
using System.ComponentModel.DataAnnotations;
using Beutl;
using Beutl.Engine;

namespace MyExtension;

public sealed partial class MyProperties : EngineObject
{
    public MyProperties()
    {
        ScanProperties<MyProperties>();
    }

    [Display(Name = "Size")]
    [Range(0, float.MaxValue)]
    public IExpressionProperty<float> Size { get; } = Property.CreateAnimatable<float>(100);

    [Display(Name = "Caption")]
    public IExpressionProperty<string?> Caption { get; } = Property.CreateExpression<string?>();

    public IProperty<bool> ShowLabel { get; } = Property.CreateValue(true);

    public IListProperty<MyProperties> Children { get; } = Property.CreateList<MyProperties>();
}
```

<div style={{ overflowX: 'auto' }}>

| ファクトリ | 戻り値 | 用途 |
| --- | --- | --- |
| `Property.CreateAnimatable<T>(defaultValue, validator)` | `IExpressionProperty<T>` | キーフレームと式を使える値。引数はいずれも省略できます。 |
| `Property.CreateExpression<T>(defaultValue, validator)` | `IExpressionProperty<T>` | 式を使えて、キーフレームは使えない値。引数はいずれも省略できます。 |
| `Property.CreateValue<T>(defaultValue, validator)` | `IProperty<T>` | 式もキーフレームも使わない値。引数はいずれも省略できます。 |
| `Property.CreateReference<T>()` | `IExpressionProperty<T>` | 所有権を持たないオブジェクトへの参照。参照先を子として接続しません。 |
| `Property.CreateList<T>()` | `IListProperty<T>` | 所有する順序付きコレクション。プロパティ自体の `Add`、`Remove`、`Clear` を呼びます。 |

</div>

`IProperty<T>` は保存された `Value`、`DefaultValue`、`ValueChanged`、`IsValueSet` を公開します。`Expression`、`HasExpression`、`IsAnimatable`、`Evaluate(EvaluationContext)` など、式に関するメンバは `IExpressionProperty<T>` にあります。式を使えるかどうかは `property is IExpressionProperty` で調べます。`SupportsExpression` は削除されました。実装型の `SimpleProperty<T>`、`ValueOnlyProperty<T>`、`ListProperty<T>` も Beutl.Core にあります。

`System.ComponentModel.DataAnnotations` の検証属性（例: `[Range]`）は自動で適用されます。`[Display(Name = ..., ResourceType = ...)]` はプロパティパネルに表示されるラベルを制御し、リソース型を介したローカライズにも対応します。

単位のメタデータには `[Unit(PropertyUnit.Percent)]`、`[Unit(PropertyUnit.Degrees)]`、`[Unit(PropertyUnit.Ratio)]` を使います。これらは `Beutl` 名前空間にあり、エディターの単位表示と Agent Toolkit のスキーマに使われます。

`string` のプロパティは、既定では 1 行で編集します。`[DataType(DataType.MultilineText)]` を付けると文章向けの複数行の欄になり、preview.13 以降は長い行を折り返します。シェーダーやスクリプトなどのソースコードには、preview.13 で追加された `[DataType(CustomDataTypes.Code)]` を使います。この欄も複数行ですが、等幅フォントで表示され、行を折り返さずに横にスクロールし、Tab キーはフォーカスを移動せずにインデントを入力します。Shift+Tab キーでは、これまでどおり前の欄に移動します。`CustomDataTypes` は `Beutl` 名前空間（Beutl.Core）にあり、`IsCode()` で `DataTypeAttribute` がコードを表すかどうかを判定できます。ノードでは、`GraphNode` の protected メソッド `UseCodeEditor(NodeMember<string>)` と `UseMultilineEditor(InputPort<string>)` がメンバーに対して同じことをします。

```cs
[Display(Name = "Script")]
[DataType(CustomDataTypes.Code)]
public IExpressionProperty<string> Script { get; } = Property.CreateExpression("");
```

### 値の読み書き

プロパティオブジェクトの `Value` を読み書きします。継承した `Name`、`Id`、`IsEnabled`、`ZIndex`、`TimeRange` も同様です。これらのメンバには、別の静的な `XxxProperty` フィールドや値だけのアクセサーはありません。

```cs
using System;
using MyExtension;

var obj = new MyProperties
{
    Name = { Value = "Example" },
    Size = { Value = 120 },
    IsEnabled = { Value = true }
};
obj.Children.Add(new MyProperties());
obj.Size.ValueChanged += (_, change) => Console.WriteLine(change.NewValue);
```

`property.GetObservable()` はスカラーのプロパティについて、購読時の値と、その後の値の変更を通知します。リストは `CollectionChanged` を監視します。リストの `Value` への代入は、所有者が保持するリストに内容をコピーします。プロパティ自体を監視してください。値が変わっても、一般に所有者から `PropertyChanged("Size")` は通知されません。ID の値を比較するときは `a.Id.Value == b.Id.Value` と書きます。プロパティオブジェクト同士の比較は参照の比較になり、診断 `BESG007` が出ます。同じプロパティオブジェクトか調べたい場合だけ `ReferenceEquals` を使います。

以前のコードを移行するときは、`CurrentValue` を `Value`、`GetValue(context)` を `Evaluate(context)`、`ReplaceCurrentValue(value)` を `SetValueEvenIfEqual(value)`、`HasLocalValue` を `IsValueSet` に変更します。`CoreProperty`、`ConfigureProperty`、`CoreObject.GetValue` / `SetValue` は削除されました。エンジン以外の `CoreObject` 派生クラスも、同じプロパティ宣言と `ScanProperties<T>()` のパターンを使います。

### キーフレームと式 {/* #keyframes-and-expressions */}

キーフレームは、プロパティの式の連鎖の最下層に置かれます。削除された `IProperty.Animation` と `AnimationChanged` の代わりに `Beutl.Animation` の拡張メソッドを使います。

```cs
using Beutl;
using Beutl.Animation;
using MyExtension;

var obj = new MyProperties();
var animation = new KeyFrameAnimation<float>();
animation.KeyFrames.Add(new KeyFrame<float>
{
    KeyTime = { Value = MediaTime.Zero },
    Value = { Value = 100 }
});
animation.KeyFrames.Add(new KeyFrame<float>
{
    KeyTime = { Value = MediaTime.FromSeconds(1) },
    Value = { Value = 200 }
});
obj.Size.SetKeyFrameAnimation(animation);
KeyFrameAnimation<float>? current = obj.Size.GetKeyFrameAnimation();
```

上位の式がない場合、`Expression` はキーフレームを返しますが、`HasExpression` はキーフレームを数えません。`IAnimation`、`IAnimation<T>`、非ジェネリックの `KeyFrameAnimation` は削除されました。`IKeyFrameAnimation` または `KeyFrameAnimation<T>` を使います。`UseGlobalClock` と、各キーフレームの `KeyTime`、`Value`、`Easing` もプロパティオブジェクトです。

preview.15 以降、式はその下のキーフレームを基にできます。スクリプトでは、`Value` は現在時刻でのプロパティのキーフレームの値（キーフレームがない場合は設定値）で、`ValueAtTime(seconds)` は別の時刻での同じ値です。秒数は `Time` と同じく要素の開始から数えます。`Value + 10` はアニメーションをずらします。そのため、エディタは、ユーザーがキーフレームを追加しても式を残し、式を設定してもキーフレームを残します。`GetKeyFrameAnimation()` を読むコードは、`HasExpression` も確認してください。`true` の間は、値は式で決まります。

プロパティのメニューの **成分を分離** を使うと、ベクトルや色などのプロパティは成分ごとに独立したトラックを持ちます。このときアニメーションは `IComponentAnimation` になり、`GetKeyFrameAnimation` は `null` を返します。両方の種類を扱うコードでは `GetPropertyAnimation` と `SetPropertyAnimation` を使ってください。`KeyFrameAnimation<T>` と成分のアニメーションはどちらも `IPropertyAnimation` を実装し、`IPropertyAnimation<T>.EvaluateAt(time)` でどちらの値も読み取れます。`IComponentAnimation.Components` は成分のプロパティの一覧です。`ComponentAnimations.IsSupported(type)`、`Separate(property)`、`Unseparate(property, time)` はメニューと同じ操作を行います。分離を解除すると、`time` で評価した値が保持されます。

`IExpression`、`IExpression<T>`、`ExpressionContext`、`PropertyLookup`、`ExpressionException` も Beutl.Core の `Beutl` 名前空間にあります。`IExpressionProperty<T>.Evaluate` は `EvaluationContext`、式の実装の `IExpression<T>.Evaluate` は `ExpressionContext` を受け取ります。式とコンポジションのコンテキストはともに `EvaluationContext` を継承します。`ExpressionContext` は `CompositionContext` を継承しません。

タイムラインとキーフレームの時刻には `TimeSpan` ではなく `MediaTime` を使います。フレームの時刻は `MediaTime.FromFrames(frame, rationalRate)` で作り、時間として表示するときは `ToTimeSpan()` で変換します。`MediaTime.ToString()` は flick 数を表示します。

### 2 つか 3 つのプロパティを 1 行で編集する {/* #combined-editor */}

アニメーション可能な 2 つの `float` または `int` プロパティのうち、1 つ目に `[CombinedEditor(nameof(Second))]` を付けると、両方がプロパティパネルではベクトルエディタの 1 行に、インライン表示では 1 つのレイヤーに、グラフエディタでは 1 行にまとまります。`[CombinedEditor(nameof(Second), nameof(Third))]` は、3 つの `float` プロパティを同じようにまとめます。各プロパティは、モデルでもファイルでも、それぞれの値、範囲、キーフレーム、式を保ちます。行の名前は `[Display]` と同じく `Name` と `ResourceType` で指定し、指定しない場合は 1 つ目のプロパティの名前になります。

```cs
using System.ComponentModel.DataAnnotations;
using Beutl;
using Beutl.Engine;

namespace MyExtension;

public sealed partial class MyPanel : EngineObject
{
    public MyPanel()
    {
        ScanProperties<MyPanel>();
    }

    [Display(Name = "Width")]
    [Range(0, float.MaxValue)]
    [CombinedEditor(nameof(Height), Name = "Size")]
    public IExpressionProperty<float> Width { get; } = Property.CreateAnimatable<float>(100);

    [Display(Name = "Height")]
    [Range(0, float.MaxValue)]
    public IExpressionProperty<float> Height { get; } = Property.CreateAnimatable<float>(100);
}
```

1 つ目のプロパティの名前が `Width` で終わる場合、行は 2 つのプロパティを `Size` として編集し、それ以外の場合は `Point` として編集します（`int` では `PixelSize` と `PixelPoint`）。3 つの場合は `Vector3` になります。プロパティは同じ `EngineObject` に `Property.CreateAnimatable` で宣言し、名前を一致させる必要があります。そうでない場合、各プロパティは別々の行のままです。ノードでは、各プロパティがそれぞれの行とポートを持ちます。

キーフレームの時刻、イージング、クロックが異なる間や、1 つの式を共有していない間は、行がプロパティごとに分かれ、一致すると再び 1 行にまとまります。メニューの **成分を分離** を使うと手動で分けられます。まとめた行では、これは表示だけを変え、パネルの表示状態として保存されます。まとめた行には、`new Size(Sin(Time) * 100, 100)` のように値全体を返す 1 つの式を設定できます。このような式のために、`Size` と `Point` に `double, double` のコンストラクターが追加されました。各プロパティは、この式を `ComponentExpression<TValue, TComponent>`（名前空間 `Beutl.Engine.Expressions`）として保存します。これは共有された式を評価してプロパティの成分を取り出し、プロパティのキーフレームをその下に保ちます。1 つのプロパティの `Expression` を読むコードは、これを受け取ることがあります。`IComponentExpression` からは `Source`、`Component`、`ComponentIndex` を取得できます。古いバージョンはこの新しい種類の式を失うため、preview.11 で[ファイル形式の下限](version-mapping.md)を引き上げました。

## 自動生成される `Resource` クラス

具象 `partial class : EngineObject` ごとに、ソースジェネレータが入れ子の `Resource` クラスを出力します。レンダリングパイプラインはこれを「ある時点でのオブジェクトのスナップショット」として扱うため、アニメーション・式・コンポジションシステムは編集中のインスタンスに触らずに値をサンプリングできます。

ジェネレータは `ToResource(CompositionContext)`、スナップショットのプロパティ、`Reconcile(EngineObject, CompositionContext, ref bool versionBumped)` を生成します。`Reconcile` はコンテキストの時刻で式を評価して子リソースを更新し、値が変わると `Version` を進めます。以前の `Update`、`PreUpdate`、`PostUpdate` は `Reconcile`、`PreReconcile`、`PostReconcile` に変わりました。

生成されたリソースは partial メソッドのフックで拡張できます。上の `MyProperties` に、次の partial 宣言を追加します。

```cs
using Beutl.Composition;

namespace MyExtension;

public sealed partial class MyProperties
{
    public new partial class Resource
    {
        partial void PreReconcile(MyProperties obj, CompositionContext context)
        {
        }

        partial void PostReconcile(MyProperties obj, CompositionContext context)
        {
        }

        partial void PreDispose(bool disposing)
        {
        }

        partial void PostDispose(bool disposing)
        {
        }
    }
}
```

`PostReconcile` ではスナップショット値から派生データを作り、自分で所有するリソースは破棄時のフックで解放します。生成された実装は `disposing` が `true` のときに自身の子リソースを解放します。[`RectShape`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Graphics/Shapes/RectShape.cs) もこのパターンを使います。[描画オブジェクトのガイド](implement-drawing-object.md) には、公開 API を使った拡張機能の完全な実装例があります。

別の `EngineObject` から派生したクラスでは、生成された `Reconcile` は、そのクラスの `PreReconcile`、基底クラスの `Reconcile`（基底クラスのフックを含みます）の順に実行し、そのあとでそのクラス自身のプロパティを評価して `PostReconcile` を実行します。そのため、`AudioVisualizerDrawable.Resource` が `PostReconcile` から `ComputeSampleWindow` を呼ぶように、基底クラスのフックからオーバーライドが呼ばれると、派生クラスのプロパティは前回の値のままで、新しいリソースでは既定値です。このようなオーバーライドが読む値は `PreReconcile` で評価し、`_windowFftSize = context.Get(obj.FftSize)` のように専用のフィールドに保持してください。`_fftSize` のように、ジェネレータがプロパティのために持つフィールドには書き込まないでください。生成された `Reconcile` は、新しい値をこのフィールドと比べて、リソースが変わったかどうかを判断します。

## 編集時 vs 描画時

この 2 つのレイヤーを意識してください。

<div style={{ overflowX: 'auto' }}>

| レイヤー | 型 | ライフタイム | 書き換える主体 |
| --- | --- | --- | --- |
| 編集時 | `EngineObject` | プロジェクト内に存続 | UI、スクリプト、デシリアライズ |
| 描画時 | `EngineObject.Resource` | コンポジション用に生成・更新し、再利用する場合がある | 自動生成された `Reconcile()` とリソースのフック |

</div>

レンダリング処理（`Drawable.Resource.OnDraw`、`FilterEffect.Resource.ApplyTo` など）は `Resource` の中に書くので、値はそのプロパティから読み取ります。`Resource` の中で `Size` のような名前が指すのは評価済みの値で、オブジェクトの `IExpressionProperty<T>` ではありません。`IProperty<T>.Value` を直接参照しないでください。`Resource` はアニメーションや式を考慮した「ある時点での値のスナップショット」なので、これを使うことで効率的に描画できます。`EngineObject` はあくまで編集用のオブジェクトです。プロパティ以外の状態が必要なメソッドでは、`RequireOriginal()` で取得できます。

## フォールバック処理

`Drawable`、`Sound`、`EngineObject` などの基底クラスには `[FallbackType]` が宣言されています。保存されたプロジェクトが利用できない拡張機能の型を参照している場合、対応するフォールバックがシリアライズされたデータを保持し、再保存できるようにします。フォールバックの描画オブジェクトは何も描画せず、失われた拡張機能の動作を代わりに実装するものではありません。

preview.16 以降、**「表示できないデータ」** ツールタブは、各フォールバックを保存された型とともに一覧にします。型が読み込まれていなければ **「欠落した型」**、読み込みで例外が発生していれば **「読み込み失敗」** として表示し、タイムラインはフォールバックを含むクリップに印を付けます。拡張機能を入れずにプロジェクトを開いたユーザーは、そこで拡張機能が使われていた場所を見つけられます。

## 共通の派生クラス

<div style={{ overflowX: 'auto' }}>

| 基底クラス | 名前空間 | 役割 | 実装ガイド |
| --- | --- | --- | --- |
| `Drawable` | `Beutl.Graphics` | キャンバスに描画される任意のオブジェクト。`Transform` / `Opacity` / `BlendMode` / `FilterEffect` / アライメントを提供。 | [描画オブジェクトを実装](implement-drawing-object.md) |
| `Shape` | `Beutl.Graphics.Shapes` | 見た目が `Geometry` で決まる `Drawable`。`Fill` と `Pen` を追加で持ちます。 | [描画オブジェクトを実装](implement-drawing-object.md) |
| `FilterEffect` | `Beutl.Graphics.Effects` | レンダーターゲットへ適用するポストエフェクト。 | [エフェクトを実装する](implement-effect.md) |
| `Sound` | `Beutl.Audio` | タイムラインに配置される任意の音源。`Gain` / `Pan` / `SurroundPan` / `CenterLevel` / `LfeLevel` / `Speed` / `OffsetPosition` / `Effect` を提供。 |  |
| `AudioEffect` | `Beutl.Audio.Effects` | `Sound` の出力に適用されるオーディオエフェクト。 | [音声エフェクトの実装](audio-effects.md) |
| `Geometry` / `Brush` / `Pen` | `Beutl.Media` | 再利用可能な描画ビルディングブロック。 | （上記の `EngineObject` パターンを使用） |

</div>

## ライブラリへの登録 {/* #registering-with-the-library */}

`Extension.Load(IExtensionContext)` をオーバーライドし、`context.Services` から取得した `LibraryService` に型を登録します。preview.14 以降、`LibraryService.Current` はありません。[ホストのサービス](pitfalls.md#services-from-the-host)を参照してください。

```cs
using Beutl.Extensibility;
using Beutl.Graphics.Shapes;
using Beutl.Media;
using Beutl.Services;
using Microsoft.Extensions.DependencyInjection;

namespace MyExtension;

[Export]
public sealed class MyExtension : Extension
{
    public override string Name => "My Extension";
    public override string DisplayName => "My Extension";

    public override void Load(IExtensionContext context)
    {
        var library = context.Services.GetRequiredService<LibraryService>();

        library.Register<MySampleObject>(
            KnownLibraryItemFormats.EngineObject,
            "My Sample Object");

        library.AddMultiple("My Object", item => item
            .BindGeometry<RectGeometry>()
            .BindDrawable<RectShape>());

        library.RegisterGroup("My Extension", group => group
            .AddEngineObject<MySampleObject>("My Sample Object")
            .AddMultiple("My Shape", item => item.BindDrawable<RectShape>()));
    }
}
```

`KnownLibraryItemFormats` にはエディタが認識するフォーマット（`EngineObject`、`Drawable`、`FilterEffect`、`Brush`、`Geometry`、`Pen`、`Sound`、`Transform` など）の定数が並んでいます。`AddMultiple` の `BindDrawable<T>()` ショートカットを使うと、フォーマット文字列を書かずに `Drawable` を図形ピッカーへ登録できます。

`AddDrawable<T>()` と `AddSound<T>()` は `EngineObject` の形式も登録するようになったため、項目をタイムラインに追加できます。1 つの項目に複数の表現をまとめる場合は、引き続き `AddMultiple` が使えます。

項目に名前を付けるメソッドは、いずれも省略可能な `description` も受け取ります。ライブラリはこれを項目のツールチップと検索結果に表示し、検索では名前の次にこれを照合します。preview.16 以降、Beutl 自身の項目は、「下にあるすべてのレイヤーにエフェクトを適用します（調整レイヤー / adjustment layer）。」のように、1 文の説明のあとにほかの編集ソフトでの呼び名を添えているため、ユーザーはその呼び名でも項目を見つけられます。拡張機能の項目にも同じように説明を付けてください。

### Beutl のグループに加える {/* #library-group-ids */}

preview.17 以降、グループは言語に依存しない ID を持てます。ID は、`string? id` を受け取る `RegisterGroup` と `AddGroup` のオーバーロードで設定します。Beutl は自身のグループを `KnownLibraryGroupIds`（名前空間 `Beutl.Services`）の ID で登録しています。`ThreeD`、`FilterEffect` と `FilterEffectColorCorrection` などのそのカテゴリー、`ClipTransition` とそのカテゴリー、`AudioEffect` とそのカテゴリーなどです。ID を持つグループは同じ ID のグループにまとめられ、そのグループの名前が使われます。ID を持たないグループはこれまでどおり同じ表示名のグループにまとめられますが、Beutl のグループ名は翻訳されるうえ preview.17 で変わったため、Beutl のグループに加えるときは ID を使ってください。ID が異なる 2 つのグループは、名前が同じでもまとめられません。

```cs
using Beutl.Graphics.Effects;
using Beutl.Language;
using Beutl.Services;

namespace MyExtension;

public static class ColorEffectLibrary
{
    // Adds an effect to the color correction effects of Beutl's library.
    public static void Register<TEffect>(LibraryService library, string displayName)
        where TEffect : FilterEffect
        => library.RegisterGroup(GraphicsStrings.FilterEffect, null, KnownLibraryGroupIds.FilterEffect, effects => effects
            .AddGroup(GraphicsStrings.FilterEffectCategory_ColorCorrection, null,
                KnownLibraryGroupIds.FilterEffectColorCorrection, group => group
                    .AddFilterEffect<TEffect>(displayName)));
}
```

preview.17 以降、`AddEasing` や `BindEasing` で登録したイージングは、**「ライブラリ」** タブの **「イージング」** ページにも、Beutl 自身のイージングの後に表示されます。

## ソース

- [`IProperty.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Core/PropertySystem/IProperty.cs), [`Property.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Core/PropertySystem/Property.cs), and [`EnginePropertyExtensions.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Engine/EnginePropertyExtensions.cs)
- [`EngineObject.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Engine/EngineObject.cs) and [`ResourceClassEmitter.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine.SourceGenerators/Emit/ResourceClassEmitter.cs)
- [`AudioVisualizerDrawable.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Graphics/AudioVisualizers/AudioVisualizerDrawable.cs)
- [`IPropertyAnimation.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Animation/IPropertyAnimation.cs) and [`ComponentAnimations.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Animation/ComponentAnimations.cs)
- [`KeyFrameAnimationExtensions.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Animation/KeyFrameAnimationExtensions.cs), [`ExpressionContext.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Core/Expressions/ExpressionContext.cs), and [`MediaTime.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Core/MediaTime.cs)
- [`LibraryService.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Core/Services/LibraryService.cs), [`LibraryServiceExtensions.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.ProjectSystem/Services/LibraryServiceExtensions.cs) and [`LibraryRegistrar.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor/Services/LibraryRegistrar.cs)
- [`FallbackTypeAttribute.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Core/Serialization/FallbackTypeAttribute.cs) and [`UndisplayableDataScanner.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Editor/Services/UndisplayableDataScanner.cs)
- [`UnitAttribute.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Core/UnitAttribute.cs)
- [`CombinedEditorAttribute.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Core/CombinedEditorAttribute.cs) and [`ComponentExpression.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Engine/Engine/Expressions/ComponentExpression.cs)
- [`CustomDataTypes.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.Core/CustomDataTypes.cs) and [`GraphNode.cs`](https://github.com/b-editor/beutl/blob/main/src/Beutl.NodeGraph/GraphNode.cs)
