# AWS Summit Japan 2026 - MAM343 再演デモ用メモ

このフォルダは **Microsoft/Azure 公式サンプル [Azure-Samples/dotnet-migration-copilot-samples](https://github.com/Azure-Samples/dotnet-migration-copilot-samples) の ContosoUniversity プロジェクトをそのまま取り込んだもの**です。

re:Invent 2025 **MAM343 "Vibe modernize your .NET applications using AWS Transform and Kiro"**（Alex Dragunov / Prasad Rao 両氏登壇）で題材として使われた Contoso University と、ライブラリ・エンティティ構成・MSMQ 通知まで完全一致する構成です。

## なぜこのリポジトリが MAM343 と一致するのか

MAM343 のスライドおよび登壇内容から、使われているアプリには以下の特徴がありました：

- .NET Framework 4.8 の ASP.NET MVC 5 アプリ
- Razor Views + MVC Controllers
- Entity Framework を使った SQL Server アクセス
- MSMQ ベースの Notification Service
- Student / Course / Department / Instructor / User を扱う大学管理アプリ
- 約 3,000 行、55 ファイル

本リポジトリ `Azure-Samples/dotnet-migration-copilot-samples/ContosoUniversity` は、上記すべてに加えて：

- `System.Messaging` + `Newtonsoft.Json` による MSMQ 通知
- `ContosoUniversityNoAuthEFCore` という DB 名
- `Uploads/TeachingMaterials/` のファイルアップロード機能
- `NotificationsController` の独立
- `BaseController`、`PaginatedList`、`ViewModels`

まで備えており、MAM343 の登壇内容と一致しています。Microsoft の GitHub Copilot modernization for .NET と AWS の AWS Transform for .NET が、**同じ「モダナイゼーション題材としての Contoso University」** を利用している形です。

## MAM343 の 7 ステップとの対応

| ステップ | このアプリで該当する箇所 | 担当ツール |
|---|---|---|
| 1. Port .NET Framework → .NET 8 | `ContosoUniversity.csproj` (旧形式), `System.Web.Mvc` 参照, Global.asax | AWS Transform for .NET |
| 2. Fix compile errors and build locally | NuGet のバージョン不整合, `System.Web.Mvc`, `System.Messaging`, `HttpContext.Current` | Kiro (Vibe coding) |
| 3. SQL Server → PostgreSQL | `Data/SchoolContext.cs`, `Web.config` の `DefaultConnection` | Kiro (Spec-driven) |
| 4. MSMQ → Amazon SQS | `Services/NotificationService.cs` (System.Messaging 直接利用) | Kiro (Spec-driven) |
| 5. Monolith から microservice 分離 | `Controllers/NotificationsController.cs` を別プロジェクト化 | Kiro (Spec-driven) |
| 6. Razor → React | `Views/Students/*.cshtml` 等 → API + React | Kiro (Spec-driven) |
| 7. CDK で AWS デプロイ | (After 段階で新規作成) | Kiro (Spec-driven) |

## Transform 変換でエラー源になる部分（意図的に残っている「レガシー」）

このリポジトリは **意図的に .NET 8 に持ち上げにくい部分を含んでいます**。AWS Transform が 85% を自動変換した後、Kiro が直す題材になる箇所：

- `System.Messaging` (MSMQ) → .NET 8 には存在しない
- `System.Web.Mvc` / `System.Web` / `System.Web.Routing` → ASP.NET Core に置き換え
- `HttpContext.Current` 経由のアクセス → ASP.NET Core の IHttpContextAccessor に
- `Microsoft.Data.SqlClient` v2.1.4 (古め) → 新しい SqlClient or Npgsql
- EF Core 3.1.32 (古め・LTS 外) → EF Core 8/9 + PostgreSQL プロバイダ
- `packages.config` / HintPath 形式の参照 → SDK スタイル csproj + PackageReference
- `Global.asax` + `HttpApplication` → `Program.cs` / `Startup.cs`
- ASP.NET Web Optimization (Bundle/Minify) → ASP.NET Core の代替
- `Web.config` の bindingRedirect → 不要になる

## §1 スクリーンショット撮影手順

1. Visual Studio 2019/2022 で `ContosoUniversity.sln` を開く
2. NuGet パッケージを Restore
3. F5 で IIS Express 起動（HTTPS `https://localhost:44300/`）
4. 初回アクセスで `DbInitializer` が `(LocalDB)\MSSQLLocalDB` に `ContosoUniversityNoAuthEFCore` を作成しシードデータを投入
5. `/Students` ページを開く（8 名の学生 + ページング + 検索ボックス）
6. **Edge または Chrome で 1920x1080 以上** で撮影 → **§1 Before スクリーンショット**

Windows タスクバー / Edge のタイトルバーが画面に写るようにしておくと、§1 スライドで「**Windows Server 上で動いている**」感が伝わりやすいです。

## ビルドが通らない場合のトラブルシュート

### MSMQ が無効で起動しない
Windows の機能の有効化または無効化 → `Microsoft Message Queue (MSMQ) サーバー` を有効化。再起動不要の場合もあるが、念のためログインし直す。

### LocalDB が見つからない
Visual Studio Installer → 個別のコンポーネント → `SQL Server Express 2019 LocalDB` を追加。

### NuGet restore で古いパッケージが取れない
Tools → Options → NuGet Package Manager → Package Sources に `https://api.nuget.org/v3/index.json` が有効であることを確認。

## ライセンス / 出典

- 本プロジェクトの原典: [Azure-Samples/dotnet-migration-copilot-samples](https://github.com/Azure-Samples/dotnet-migration-copilot-samples) (Microsoft 公式 Azure-Samples 組織)
- Contoso University の元ネタ: Microsoft ASP.NET documentation "Getting Started with Entity Framework 6 Code First using MVC 5" by Tom Dykstra
- 取り込み日: 2026-05-06 (main ブランチ HEAD)
- 取り込み目的: AWS Summit Japan 2026 セッション ".NET モダナイゼーションの最新方程式" のデモ題材（MAM343 の日本再演）
- 再配布: Azure-Samples の慣例 (MIT) に準拠する形で社内利用

本リポジトリのコードには手を入れていません。AWS Transform 用のブランチ操作や Kiro 用の .kiro/specs を追加するのは、Summit 当日のデモ収録時に別ブランチで行います。
