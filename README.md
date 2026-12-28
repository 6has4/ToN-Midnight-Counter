# ToN Midnight Counter

VRChat の Terrors of Nowhere（ToN）で、Midnight までのインスタンス勝利数を「7/15」のように表示する非公式のデスクトップ用カウンターです。15勝で READY と表示します。

## HTML版の使い方

1. GitHub で [Midnight.html](Midnight.html) を開き、右上の「Download raw file」で保存します。
2. 保存したファイルを Windows の Google Chrome で開きます。
3. 「ログフォルダを選択」を押し、選択画面のアドレス欄に次のパスを貼り付けて Enter を押します。

       %USERPROFILE%\AppData\LocalLow\VRChat\VRChat

4. フォルダの読み取りを許可し、「監視中」と表示されたら「最前面に表示」を押します。元のタブは開いたままにしてください。

フォルダを選べない場合は「ログファイルを選択」から最新の output_log_*.txt を指定します。この場合は VRChat の再起動後に新しいログを選び直してください。HTMLを開き直した場合も再選択が必要です。

## カウントの仕組み

- 最新のログを読み直してカウントを復元し、約1秒ごとに追記を確認します。ログを外部に送信しません。
- 本人が勝利した場合は1勝です。本人が死亡した場合や観戦中でも、最後の死亡記録から RoundOver までが1秒を超えるか、死亡記録がない有効ラウンドは生存者ありと推定します。1ラウンドにつき最大1勝です。
- Midnight 開始時（ランダム出現を含む）、マスター交代、部屋への参加、新しいログへの切り替えでリセットします。Midnight 自体の勝利はリセット後の1勝に含めます。

「~」は推定値を表します。終了直前に死亡者が出た場合やログが欠けた場合は誤差が生じます。途中参加前の勝利は復元できません。ブラウザの省電力機能で更新が遅れる場合があります。VRヘッドセット内への直接表示には対応していません。

## Windows版のビルド

.NET Framework 4.x の C# コンパイラがある64ビット Windows で、[Midnight.cs](Midnight.cs) を保存したフォルダから PowerShell で実行します。既存の Midnight.exe がある場合は別のフォルダでビルドしてください。

~~~powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:winexe Midnight.cs
.\Midnight.exe --test | Out-String
.\Midnight.exe
~~~

Windows版はログを自動検出します。左ドラッグで移動し、右クリックメニューから終了します。
