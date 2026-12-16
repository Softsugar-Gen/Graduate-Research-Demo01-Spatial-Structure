# 『あとで、つくる』｜Unity 空間編集デモ

[中文说明](README.zh-CN.md)

『あとで、つくる』は、限られた時間の中で「制作を進める」「休む」「別の小物を作る」を選び、その選択が次の制作条件や部屋の変化にどうつながるかを体験する、シングルプレイの研究ゲームである。

**このリポジトリに含まれるのは、家具配置と空間編集の試作であり、研究ゲーム全体ではない。**

## このデモでできること

- 部屋の幅と奥行きを変更すると、床と壁が連動する。
- 家具を選んで3D空間に配置し、カメラを操作して部屋を確認できる。
- 照明を調整し、撮影した部屋を履歴から確認できる。

## 実装の見どころ

| 機能 | コード |
| --- | --- |
| 部屋の寸法変更と床・壁の連動 | [RoomSizeControl.cs](Assets/Scripte/RoomSizeControl.cs) |
| 家具選択と配置 | [FurnitureButton.cs](Assets/Scripte/FurnitureButton.cs)、[FurnitureControl.cs](Assets/Scripte/FurnitureControl.cs) |
| 撮影画像の保存と履歴表示 | [ScreenShotControl.cs](Assets/Scripte/ScreenShotControl.cs)、[HistoryControl.cs](Assets/Scripte/HistoryControl.cs) |

## 研究と開発の方向

研究では、ゲーム内の出来事とプレイヤーの考え・感情の対応に着目する。例えば、締切までに主目標の家具が作れないと感じたとき、小物づくりに切り替えるという判断を、時間の使い方や部屋に残る結果から振り返れるようにする。先延ばしを一律に良い・悪いと判定したり、点数で創造性を評価したりすることが目的ではない。

今後は、部屋での行動選択と時間・状態の変化を優先して実装し、その結果を家具配置へつなげる。すごろく探索は後から統合する。独自シェーダーは制作予定で、この公開版の実装済み機能には含めていない。

## 起動方法

1. このリポジトリをクローンするか、GitHub の **Code → Download ZIP** から取得して展開する。
2. Unity Hub からプロジェクトフォルダーを追加する。Unity のバージョンは [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt) を参照。
3. Unity Editor で `Assets/Scenes/SampleScene.unity` を開き、Play を押す。

開発環境：Unity 6.4 / URP / C# / Autodesk 3ds Max。開発：Gen Meikou（Softsugar-Gen）。

素材には自作素材、生成AIを使った素材、外部素材が含まれる。生成AIは学習時の調査・説明にも使用している。外部素材の利用条件は各提供元に従う。
