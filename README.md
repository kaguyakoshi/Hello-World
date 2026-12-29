# HelloGravity

ダブルクリックすると次の2つを行う Windows アプリです。

1. デスクトップに `Hello World！！` と書かれた `HelloWorld.txt` を作成します。
2. 標準ブラウザを開き、画面に `こんにちは 重力` と表示します。

## 使い方

- `HelloGravity.exe` をダブルクリックしてください（お好みでデスクトップ等にコピーしても動作します）。

## 変更・再ビルド方法

`Program.cs` のメッセージを編集した後、PowerShell で次を実行します。

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```
