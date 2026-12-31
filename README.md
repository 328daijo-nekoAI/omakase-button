# おまかせボタン

Windowsの画面に浮かぶボタンから、声かチャットでClaudeに作業を頼むアプリです。

- `version.json` … 最新のVersionの番号、確認用の値、変更点
- `versions/` … 一番新しいVersionと、1つ前だけ（アプリの「アップデートする」はここから受け取ります）
- `src/` … もとのプログラム
- `build.py` … `src/` から新しいVersionを作る

動かすには、Claudeデスクトップアプリで「おまかせボタン」のページを開いてインストールします。
設定・会話・お気に入り・パスワードは、ここには置きません。

## 新しいVersionの出し方

1. `src/src.html` の `const APP=` の番号を1つ増やす
2. `python build.py "変更点"` を実行する
3. 変わったファイルをGitHubに入れる
