# GitHub Push Commands

Once you have created the repository at
`https://github.com/kaedesgm/ContosoUniversity-Legacy` (empty, no README, no
.gitignore, no license), run the following commands from this `ContosoUniversity/`
folder:

## HTTPS で push する場合

```powershell
git remote add origin https://github.com/kaedesgm/ContosoUniversity-Legacy.git
git push -u origin main
```

## SSH で push する場合

```powershell
git remote add origin git@github.com:kaedesgm/ContosoUniversity-Legacy.git
git push -u origin main
```

## 認証が必要になったら

HTTPS の場合: GitHub からの Personal Access Token (PAT) が必要です。
PAT を持っていなければ <https://github.com/settings/tokens> で生成してください（scope: `repo`）。

push 時にユーザー名 = `kaedesgm`、パスワード = PAT、を入力。

Windows で Git Credential Manager を使っていれば、ブラウザが立ち上がって OAuth ログインで済むこともあります。

## push 後にしてほしいこと

1. リポジトリの `main` ブランチが GitHub 上に反映されていることを確認
2. GitHub の Settings で Default branch が `main` であることを確認
3. AWS Transform のコネクタから GitHub を接続する際に、このリポジトリを選択
