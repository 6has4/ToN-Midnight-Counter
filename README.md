# ToN Midnight Counter

VRChat の Terrors of Nowhere（ToN）で、Midnight までのインスタンス勝利数を「7/15」のように表示する非公式のカウンターです。15勝で READY と表示します。

**正式版 v1.0.1**　HTML版・EXE版・Unitypackage版のデスラン時の判定を調整しました。今回の修正はVRChat実機では未検証です。

【動作条件】Midnightが出現するには、インスタンス全体で15勝する必要があります。出現の目安として正常に機能するのは15勝後のみです。15勝未満の表示は途中経過で、個人の勝利数ではありません。

【注意】デスラン中にカウンターが正常に動作しない場合があります。

デスクトップで使う場合はHTML版またはEXE版、アバターの視界に表示する場合はUnitypackage版をお選びください。

## Unitypackage版（アバター用HUD）

[正式版ZIPをダウンロード](ToN-Midnight-Counter-Unity-v1.0.1.zip)して解凍し、同梱のREADMEに沿って導入してください。Windows版VRChat、PC向けアバター、VRChat SDK Avatars、Modular Avatar、ToN Save Managerが必要です。HTML版・EXE版の起動は不要です。

## HTML版の使い方

1. GitHub で [Midnight.html](Midnight.html) を開き、右上の「Download raw file」で保存します。
2. 保存したファイルを Windows の Google Chrome で開きます。
3. 「ログフォルダを選択」を押し、選択画面のアドレス欄に次のパスを貼り付けて Enter を押します。

       %USERPROFILE%\AppData\LocalLow\VRChat\VRChat

4. フォルダの読み取りを許可し、「監視中」と表示されたら「最前面に表示」を押します。元のタブは開いたままにしてください。

フォルダを選べない場合は「ログファイルを選択」から最新の output_log_*.txt を指定します。この場合は VRChat の再起動後に新しいログを選び直してください。HTMLを開き直した場合も再選択が必要です。

## カウントの仕組み

- 最新のログを読み直してカウントを復元し、約1秒ごとに追記を確認します。ログを外部に送信しません。
- 本人が勝利した場合は1勝です。本人が死亡した場合や観戦中でも、最後の死亡記録から RoundOver までが1秒（開始から60秒未満のラウンドでは5秒）を超えるか、死亡記録がない有効ラウンドは生存者ありと推定します。1ラウンドにつき最大1勝です。
- Midnight 開始時、マスター交代、部屋への参加、新しいログへの切り替えでリセットします。Midnight 自体の勝利はリセット後の1勝に含めます。

「~」は推定値を表します。終了直前に死亡者が出た場合やログが欠けた場合は誤差が生じます。途中参加前の勝利は復元できません。ブラウザの省電力機能で更新が遅れる場合があります。VRヘッドセット内への直接表示には対応していません。

## Windows版のビルド

.NET Framework 4.x の C# コンパイラがある64ビット Windows で、[Midnight.cs](Midnight.cs) を保存したフォルダから PowerShell で実行します。既存の Midnight.exe がある場合は別のフォルダでビルドしてください。

~~~powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe Midnight.cs
.\Midnight.exe --test | Out-String
.\Midnight.exe
~~~

Windows版はログを自動検出します。左ドラッグで移動し、右クリックメニューから終了します。

## Windows版の配布と自動ビルド

[GitHub Releases](https://github.com/6has4/ToN-Midnight-Counter/releases) の Assets から Midnight.exe を取得できます。v1.0.1 は未署名です。

[Windows build](https://github.com/6has4/ToN-Midnight-Counter/actions/workflows/build.yml) は main へのプッシュ、プルリクエスト、手動実行時にコンパイルと自己テストを行い、成功時に Midnight-unsigned を保存します。自動署名や自動リリースは行いません。

## 更新履歴

v1.0.1
デスラン中の誤加算を減らすため、開始から60秒未満のラウンドでは、最後の死亡通知から約5秒以内の終了を勝利と推定しないようにしました。終了間際に生存者がいても加算されない場合があります。今回の修正はVRChat実機では未検証です。

Unity版の更新時は、Prefabを重複配置せずに上書きインポートし、アバターを再アップロードしてください。任意の復元スクリプトを使っている場合は、同梱の最新版に差し替えてください。

v1.0.0
初回正式版を公開しました。

## Code signing policy

Current status: unsigned. No signing provider has been approved for this project.
Only Midnight.exe built from this repository on a reviewed main commit is eligible for future signing. External contributions must be reviewed before merging. Each signing request requires manual approval after checking the source, workflow, build result and version.

- Author, reviewer and designated signing approver: [6has4](https://github.com/6has4)
- Privacy: Both versions process VRChat logs locally. Neither sends logs, player names, statistics or telemetry over the network. No third-party analytics or update service is used.

## License

[MIT License](LICENSE) © 2026 6has4
