# PROGRESS.md Version
2027.01.01

# 変更履歴

- 2027.01.01: 3.2.21.0をGitHub Releaseとして公開（ユーザーご本人の承認）。PR #27で`develop`を`main`へ反映（CI合格後にMoyai経由でmerge、merge commit `1b129d1`）、タグ`v3.2.21.0`を`1b129d1`へ作成し、Release `505835617`に導入・確認済みと同じMSI（SHA-256 `65f7d83b…f394`、未署名）を添付。`releases/latest`が`v3.2.21.0`を返し（公開直後は反映待ちで`v3.2.20.0`）、MSIのURLが`/download/v3.2.21.0/`、APIのダイジェストが一致することを確認。残作業は0件。
- 2027.01.01: 06:00に残作業を再確認し、3.2.21.0の自動起動を実際の再起動で確認。03:12の終了時はMonitorがServerを72ミリ秒で停止し（`[Session]`記録あり）、03:13:28のWindows起動、03:13:48のサインイン後、ログオンタスクがMonitorを03:13:52に起動、Serverは03:15:05に起動して03:15:37に待ち受けを開始した。`R:\Temp`の作成は03:14:35でMonitorのプロセス開始より43秒遅いが、異常終了はない。Monitorログに一時フォルダーを待った記録はなく、起動直後の負荷でMonitorの処理開始が遅れ、確認した時にはフォルダーができていたと推定（待機の動作は00:37の再現試験で確認済み）。起動直後にMonitorのタイムアウト2回（回復済み、エラー0件）。その後のServerの警告・エラーは、未対応機能への問い合わせ12件、遅い要求2件（最大3.1秒）、`Pipe is broken`1件、存在しないTaskの`task_get`1件（呼び出し側の誤り）。`doctor`は8項目すべて正常。`develop`は`origin/develop`と一致（`b8f0a20`）、`releases/latest`は`v3.2.20.0`。残作業は3.2.21.0のGitHub Release公開1件（ユーザーご本人の承認待ち）。進捗率は全体100%、Phase 1 100%で据え置き。
- 2027.01.01: 3.2.21.0で、サインイン時に一時フォルダーがまだないとMonitorが異常終了する問題を修正（ユーザーご本人の報告「Hataoriが起動してない？」と、実装・導入の指示）。事実: 00:14の再起動後、ログオンタスクがMonitorを00:14:56に起動し、00:15:42に`ApplicationConfiguration.Initialize()`内の`EnableVisualStyles`が`R:\Temp`へ書けず`DirectoryNotFoundException`で終了（.NET Runtime 1026）。`TEMP`・`TMP`はRAMディスクの`R:\Temp`で、フォルダーの作成は00:15:53。Serverも起動しなかった。修正: 画面の初期化より前に一時フォルダーへの書き込みを確認し、`--startup`では最大60秒待ち、使えなければ`%LOCALAPPDATA%\Temp`へこのプロセスだけ切り替える。例外ハンドラーの登録も初期化より前へ移した。Releaseビルド警告0・エラー0、テスト345件合格（スキップ1件、追加5件）。MSI `Hataori-3.2.21.0-user-x64.msi`を`E:\Hataori`へ導入し、`/health` ok・3.2.21.0、MCP 28 tools。`doctor`はItogurumaだけが未接続（Itogurumaのプロセスが動いていない）で、ほかの7項目は正常。詳細は`docs/validation/2027-01-01-installer-3.2.21.0.md`。実際のサインインでの確認は未実施。GitHub Releaseは未公開。
- 2026.12.24: 07:10に残作業を再確認。`develop`は`origin/develop`より1件先行（`f32b8ac`、2026.12.23 23:25の確認記録が未push）、`releases/latest`は`v3.2.20.0`。Monitor・Serverは01:16のログオンタスクによる起動から3.2.20.0・優先度「通常以上」で稼働し`/health` ok・`doctor` healthy。00:36～01:16にWindowsのユーザープロファイルが読み込めず、一時プロファイル（`TEMP.MOOMOO.002`・`.003`）でのサインインと再起動（00:40、`ProfileRepair`アカウントから）があった。原因はレジストリのアンロード失敗（User Profiles Service 1512・1552）でHataoriの記録ではない。この間のServerの停止2回（00:36:04、01:11:23）はどちらも`Application is shutting down...`を記録した正常停止。Monitorの`[Session]`記録は2回とも通常のログフォルダーにない（01:11は一時プロファイルで動いていたためとみられる。00:36の理由は未確認）。00:45～01:11のItoguruma接続失敗（接続拒否）によりServerのエラー・警告が大半を占めるが、01:16の起動後は失敗0件。01:16以降はServerの遅い要求2件（最大10.7秒、01:18）と、その際のMonitorのタイムアウト1回（回復済み）のみ。残作業は0件。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.23: 23:25に残作業を再確認。`develop`は`origin/develop`と一致（`4f52a39`）、`releases/latest`は`v3.2.20.0`、Monitor・Serverは22:33の起動から3.2.20.0で稼働し`doctor` healthy。22:45以降のServerの記録は遅い要求3件（23:11～23:16、1.0～1.3秒）のみで、エラー0件、Monitorの警告・エラー0件。ログオフ・シャットダウン時のServerの正常停止は、2026.12.14以降の6回すべてでMonitorログに記録あり（0.2～1.5秒）。残作業は0件。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.23: 3.2.20.0をGitHub Releaseとして公開（ユーザーご本人の承認）。PR #26で`develop`を`main`へ反映（Githubie経由でmerge、merge commit `429cfbd`）、タグ`v3.2.20.0`を`429cfbd`へ作成し、Release `494687207`に導入・確認済みと同じMSI（SHA-256 `3af3d4e4…9ad9`、未署名）を添付。`releases/latest`が`v3.2.20.0`を返し、MSIのURLが`/download/v3.2.20.0/`、APIのダイジェストが一致することを確認。残作業は0件。
- 2026.12.23: 22:45に残作業を再確認。22:33:03のサインインで、ログオンタスクがMonitorを自動起動したことを確認し（起動22:33:05）、残作業は0件。`doctor` healthy。サインイン直後に、Monitor向け処理が19.2秒・20.7秒止まり、Monitorのエラー2件（いずれも回復）。22:36:47にEverything.exeの読み取りが30秒以上かかった記録（NTFSイベント147）と時刻が一致し、2026.12.17と同じ型のディスク待ちと推定。別件として、14:57～15:06に、Hataoriを含む複数の常駐アプリが止まった（Hataoriは終了コード1、終了ログなし。原因は未特定）。15:29にタスクから再起動した。
- 2026.12.23: Monitorのツールチップ例外の経過確認を完了とした（ユーザーご本人の判断。3.2.19.0の導入後6日間、再発0件）。残作業はログオンタスクによる自動起動の確認1件。
- 2026.12.23: 14:39に残作業を再確認。3.2.20.0の変更は`9e97c16`としてcommit・push済みで`origin/develop`と一致。Monitor・Serverは13:17にタスクから起動した3.2.20.0で稼働し、`doctor` healthy。導入後のサインインはまだなく、自動起動は未確認。ツールチップの`KeyNotFoundException`は3.2.19.0の導入（2026.12.17 17:06）後、発生0件。Monitorのエラーは導入後2件（12.17 17:10、12.19 13:20）で、いずれもServer応答のタイムアウト。
- 2026.12.23: 3.2.20.0でサインイン時の自動起動をRunキーからタスクスケジューラのログオンタスクへ変更（ユーザーご本人の依頼。サインイン時のエクスプローラー異常終了でMonitorが起動しなかったため）。全340件合格・スキップ1件。13:17に`E:\Hataori`へ導入し、タスクからの起動と`doctor`正常を確認。検証記録は`docs/validation/2026-12-23-installer-3.2.20.0.md`。
- 2026.12.17: 3.2.19.0をGitHub Releaseとして公開（ユーザーご本人の承認）。PR #25で`develop`を`main`へ反映（ユーザーご本人がmerge、merge commit `6599d49`）、タグ`v3.2.19.0`を`6599d49`へ作成し、Release `486040996`に導入・確認済みと同じMSI（SHA-256 `0a84319b…00bf`、未署名）を添付。`releases/latest`が`v3.2.19.0`を返し、MSIのURLが`/download/v3.2.19.0/`、APIのダイジェストが一致することを確認。残作業は実機での経過確認1件。
- 2026.12.17: 17:11に残作業を再確認。`develop`は`origin/develop`と一致（`ed8ba97`）、3.2.19.0で稼働し`/health` ok。17:10:52にServerのMonitor向け処理が28.4秒止まり、Monitorは3回連続のタイムアウトでエラー1件を記録し回復。同時刻にNTFSが`E:`で、Everything.exeがボリューム全体の排他資源を30秒以上保持し、Everything.exe（32.5秒）とclaude.exe（31.1秒）のファイルを開く処理が待ったことを記録（イベント147・157）。2026.12.11 03:36と同じ型の`E:`全体の停止で、Hataoriの不具合ではないと判断。17:09の`task_complete`例外は呼び出し側の引数誤り。
- 2026.12.17: 17:06に3.2.19.0を`E:\Hataori`へ導入（ユーザーご本人の承認）。`--stop`で停止後、MSIは終了コード0、設定ファイルのハッシュは変わらず、`Hataori.Monitor.exe`は3.2.19.0。WMIで起動し、Monitor・Serverは優先度「通常以上」、`/health` ok 3.2.19.0。
- 2026.12.17: 3.2.19.0でMonitorの一覧4つとトレイメニュー（サブメニューを含む）の自動ツールチップを無効化（ユーザーご本人の承認）。追加テストは修正前に失敗し、修正後は全337件合格・スキップ1件。例外そのものは再現していない。MSI（SHA-256 `0A84319B…00BF`、未署名）を作成したが、`E:\Hataori`への導入は別のWindows Installer処理の実行中（終了コード1618）で行われず、3.2.18.0で再起動し`/health` ok。
- 2026.12.17: 11:08に残作業を再確認。`develop`は`origin/develop`と一致（`777f1ee`）、Monitor・Serverは2026.12.14 01:27の起動から3.2.18.0で稼働し`/health` ok。2026.12.16～17のServerの遅い要求6件（最大13.7秒）、Monitorの連続失敗は最大2回。Monitorで`System.Windows.Forms.KeyboardToolTipStateMachine`の`KeyNotFoundException`が2026.12.16 23:07に再発（2026.12.13 16:43に続き2回目）。スタックトレースはWindows Formsのツールチップ処理だけでHataoriのコードを含まない。未処理のUI例外のため、Monitorはエラー画面を表示する作り。残作業に、この例外でエラー画面を出さないようにする修正1件を追加（未着手、ユーザーの判断待ち）。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.15: 20:04に残作業を再確認。`develop`は`origin/develop`と一致（`4b41a83`）、`releases/latest`は`v3.2.18.0`。Monitor・Serverは2026.12.14 01:27の起動から3.2.18.0で稼働し`/health` ok。15:12以降、Serverの遅い要求5件（最大6.5秒、17:39:39）、その際Monitorはタイムアウト1回を警告として記録して回復し（エラー0件）、Serverの`Pipe is broken`はMonitorがタイムアウトで接続を切った後の記録。MCPクライアントの`resources/list`等の問い合わせ警告4件は未対応機能への問い合わせ。残作業は0件。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.15: 15:10に残作業を再確認。`develop`は`origin/develop`と一致（`087890e`）、`releases/latest`は`v3.2.18.0`。Monitor・Serverは2026.12.14 01:27の起動から3.2.18.0・優先度「通常以上」で稼働し`/health` ok・`doctor` healthy（Itoguruma ok）。2026.12.14 12:00以降、23:06～23:09にItogurumaへの接続失敗が続き（再接続上限到達6回、MCPクライアント初期化エラー29件）、Hataoriは縮退運転で継続し、現在は`doctor`でItoguruma ok。22:23の`task_get`例外は存在しないTaskの指定による呼び出し側の誤り。Serverの遅い要求は6件（最大3.5秒）、Monitorの警告・エラーは0件。残作業は0件。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.15: 15:03に残作業を再確認。`develop`は`origin/develop`と一致（`087890e`）、Monitor・Serverは2026.12.14 01:27の起動から3.2.18.0で稼働し、`doctor`の8項目すべて合格。2026.12.14 12:00以降、Serverの遅い要求7件（最大3.5秒）、Monitorの警告・エラー0件。Serverのエラー36件のうち35件は、2026.12.14 23:08～23:09にItoguruma Serverが再起動した間の接続拒否（再接続上限到達で縮退運転に入り、23:09:29に再接続）で、Itoguruma 0.3.59へ接続済み。残り1件は存在しないTaskの`task_get`（呼び出し側の誤り）。残作業は0件。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.14: 12:00に残作業を再確認。`develop`は`origin/develop`と一致（`9c4c7d1`、作業ツリーに2026.12.12 17:50の確認記録が未commitで残っていたため同時にcommit）。01:16のWindows終了時、MonitorがServerを455ミリ秒で停止し（3.2.18.0の終了時停止の3回目の実機確認）、01:27の起動後はMonitor・Serverとも3.2.18.0で稼働。2026.12.12 17:50以降、Serverの遅い要求11件（最大30.4秒、01:49:45、Windows起動から約22分後のMonitor向け処理）、Monitorはその時に3回連続のタイムアウトでエラー1件を記録し回復。2026.12.13 16:43にMonitorが`KeyNotFoundException`を1件記録したが、発生箇所はWindows Formsのツールチップ処理（`KeyboardToolTipStateMachine.Transition`）でHataoriのコードを含まず、Monitorは停止せず稼働を続けた。MCPツールのエラー8件（`list_projects`・`task_list_by_workspace`の必須引数の欠落等）とServerの`Pipe is broken`は呼び出し側の誤り・タイムアウト後の切断の記録。Serverのログは1日0.2～0.4MB。残作業は0件。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.12: 17:50に残作業を再確認。14:43にKugutsuのMSIがWindowsを再起動し（MsiInstallerイベント1005）、Monitorログに`[Session] Windows session is ending; Server stopped in 2081 ms`が残った。3.2.18.0のWindows終了時の停止は2回目の実機確認。14:44の起動後、14:50にMonitorがログオン起動（`--startup`）し、Serverも14:51に起動して`/health` ok。12:12以降、Serverの遅い要求11件（最大7.9秒）、Monitorの警告3件（連続失敗は最大2回、エラー0件）。Serverの`Pipe is broken`はMonitorがタイムアウトで接続を切った後の記録で、起動直後にも出る。MCPツールのエラー（存在しないTaskの取得、終了済みTaskの更新、必須引数の欠落）は呼び出し側の誤り。14:46～14:48にWindowsのBlueScreen・LiveKernelEventの報告がありHataori以外の事象。`develop`は`origin/develop`と一致（`9c4c7d1`）。残作業は0件。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.12: 12:12に残作業を再確認。`develop`は`origin/develop`と一致（`9c4c7d1`）、Monitor・Serverは2026.12.11 16:35の起動から3.2.18.0で稼働し`/health` ok。2026.12.11 22:58以降、Serverの遅い要求13件（最大10.9秒、08:02:55）、Monitorは08:02:49にタイムアウト1回を警告として記録し6秒後に回復（エラー0件）。08:02の遅延と同じ時間帯（07:30～08:30）に、`E:`でファイルを開く処理が10秒以上待った記録が28件あり、ディスクの停止によるとみられる。MCPツールのエラー5件（存在しないTaskの取得、終了済みTaskの更新）は呼び出し側の誤りで、Hataoriの不具合ではない。残作業は0件。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.11: 04:42に残作業を再確認。`develop`は`origin/develop`と一致（`cd1bd85`）、Monitor・Serverは2026.12.10 23:30の起動から3.2.18.0で稼働し`/health` ok。03:35～03:36にServerのMonitor向け処理が101秒止まり（`handle 101032 ms`）、Monitorは3回連続のタイムアウトでエラー1件を記録し、03:36:57に回復した。同時刻にNTFSが`E:`で、Everything.exeがボリューム全体の排他資源を30秒以上保持し、Everything.exeとfind.exeのファイルを開く処理がそれぞれ約103秒・102秒待ったことを記録（イベント147・157）。DBのある`E:`全体が止まったためで、Hataoriの不具合ではないと判断（Everythingがボリュームを専有した理由は未確認）。残作業は0件。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.11: 3.2.18.0をGitHub Releaseとして公開（ユーザーご本人の承認）。検証記録`docs/validation/2026-12-11-installer-3.2.18.0.md`を追加（`a63e024`）し、PR #24で`develop`を`main`へ反映（ユーザーご本人がmerge、merge commit `94e9253`）、タグ`v3.2.18.0`を`94e9253`へ作成し、Release `476926590`に導入・確認済みと同じMSI（SHA-256 `721428bb…8c06`、未署名）を添付。`releases/latest`が`v3.2.18.0`を返し、MSIのURLが`/download/v3.2.18.0/`、APIのダイジェストが一致することを確認。残作業は0件。
- 2026.12.10: 23:45に残作業を再確認。23:20のWindows再起動（スタートメニューからのユーザー操作、イベントID 1074・6006の正常終了）で、3.2.18.0の修正の効果を確認。Monitorログに`[Session] Windows session is ending; Server stopped in 202 ms`（23:20:13.420）、Serverログに`Application is shutting down...`（23:20:13.216）と`[停止][ControlPipe] Hataori Serverを停止しました`が残った。23:30にMonitor・Serverが3.2.18.0で起動し`/health` ok。起動直後（23:30:24）にControl Pipeの遅い要求1件（1.0秒）と`Pipe is broken`のエラー1件があり、原因は未確認。`develop`は`origin/develop`と一致（`bef1099`）。残作業は3.2.18.0のGitHub Release公開1件（ユーザーご本人の承認待ち）。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.10: 03:50に残作業を再確認。`develop`は`origin/develop`より1件先行（`01b79e3`、03:07の確認記録が未push）、`releases/latest`は`v3.2.17.0`。Monitor・Serverは2026.12.09 23:04の起動から3.2.18.0・優先度「通常以上」で稼働し`/health` ok・`doctor` healthy、03:07以降の警告・エラーは0件。PCの最終起動は2026.12.09 16:35のままで、ログオフ・再起動での確認はまだできない。残作業は、実際のログオフ・再起動での効果確認と、3.2.18.0のGitHub Release公開の2件で変更なし。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.10: 03:07に残作業を再確認。`develop`は`origin/develop`と一致（`9a994fb`）、Monitor・Serverは2026.12.09 23:04の起動から3.2.18.0で稼働し`doctor` healthy、2026.12.10のServerログの警告・エラーは0件。PCの最終起動は2026.12.09 16:35のままで、3.2.18.0導入後のログオフ・再起動はまだない。このセッションではGithubieのMCP接続が時間切れで使えない（Release公開時に再確認が必要）。残作業は、実際のログオフ・再起動での効果確認と、3.2.18.0のGitHub Release公開の2件で変更なし。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.09: 23:09に残作業を再確認。`develop`は`origin/develop`と一致（`5e56d3d`）、`releases/latest`は`v3.2.17.0`（3.2.18.0は未公開）。Monitor・Serverは23:04の起動から3.2.18.0・優先度「通常以上」で稼働し`/health` ok・`doctor` healthy、起動後の警告・エラーは0件。PCの最終起動は16:35で、3.2.18.0導入後のログオフ・再起動はまだない。残作業は、実際のログオフ・再起動での効果確認と、3.2.18.0のGitHub Release公開の2件。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.09: 3.2.18.0で、Windowsのログオフ・再起動時にServerが正常停止の手順を通らずに終了する問題を修正（ユーザーご本人の指示で、22:27以降止まっていた担当未登録の未commit変更を引き継ぎ）。Monitorは起動時に自分の終了順位を既定（0x280）より高い0x300へ上げてServerより先に通知を受け、終了が確定した`WM_ENDSESSION`（wParamがTRUE）で、起動したServerの標準入力を閉じて最大4秒（Windowsの既定の待ち時間5秒より短い）終了を待ち、結果をMonitorログへ記録する。`WM_QUERYENDSESSION`やログオフの取り消しでは止めない。Releaseビルド警告0・エラー0、テスト336件合格（スキップ1件、追加は停止待ち・時間切れ・二重呼び出し・所有Serverなし・終了順位の6件）。ユーザー単位MSI `Hataori-3.2.18.0-user-x64.msi`（SHA-256 `721428bb9003d6de7d54fe4e6d14f5e1c857a7733b2ec2249c932ba1b7538c06`、未署名）を`E:\Hataori`へ導入（終了コード0、設定ファイル不変、登録は3.2.18.0の1件）し、WMIで起動。`/health` ok・3.2.18.0、MCP 28 tools、`doctor` healthy、終了順位の変更失敗の警告なし。実際のログオフ・再起動での効果は未確認。GitHub Releaseは未公開。
- 2026.12.09: Windows Update再起動時に停止記録がない件を調査。事実: 16:29:18にWindows Update（MoUsoCoreWorker）が再起動を開始し、Serverログは16:29:23で途切れ、通常の停止で記録される`Application is shutting down...`がない。Monitorは通常の終了でも記録を残さない（2026.12.08 13:30の導入時の停止も記録なし）ため、Monitorログに記録がないことは手がかりにならない。16:45の起動時の復旧処理は失敗run・失敗message・無効sessionがすべて0件で、データの破損や取り残しは見つからなかった。コード: MonitorはWindowsの終了による`FormClosing`（`CloseReason.WindowsShutDown`）ではServerを停止せず（`UserClosing`の場合だけ停止を待つ）、終了時の破棄でServerの標準入力を閉じるだけで終了を待たない。Serverは標準入力が閉じると停止を始める。WindowsのHandlerRoutineの説明では、対話型のコンソールアプリケーションはログオフ時に終了させられ、`CTRL_LOGOFF_EVENT`・`CTRL_SHUTDOWN_EVENT`はサービスだけが受け取る。推定: ログオフ時にWindowsがServerを終了させ、Monitorからの停止要求が届く前か停止処理の途中で終わった（再現による確認はしていない）。ファイルログはチャネル経由で即時に書き出すため、ログの書き残しが原因の可能性は低い。修正案は、Monitorがログオフ・シャットダウンの通知を受けた時点でServerを停止させ、Windowsの待ち時間（既定5秒）内に終了を待つこと。残作業は1件。
- 2026.12.09: 22:04に残作業を再確認。`develop`は`origin/develop`と一致（`8e33fcb`）、`releases/latest`は`v3.2.17.0`。16:29:18にWindows Update（MoUsoCoreWorker）がPCの再起動を開始し、16:35に再起動。Monitor・Serverはログオン後の16:45に自動で起動し、3.2.17.0・優先度「通常以上」で稼働、`doctor` healthy。一方、再起動前のServerログは16:29:23のItoguruma接続失敗（Itogurumaの停止によるもの）が最後で、通常の停止で記録される`Application is shutting down...`がなく、Monitorログにも停止の記録がない。Windowsの再起動時にServerが正常停止の手順を通らずに終了した可能性があり、原因は未確認のため残作業へ追加。01:31以降のその他の記録は、Control Pipeの遅い要求4件（最大2.1秒）、Monitorの警告1件（09:47、1回で回復）、`task_get`に存在しないTask IDが渡されたエラー1件（外部の呼び出し元）、MCPクライアントの`resources/list`等の要求に対する未対応の警告（Hataoriはresourcesを提供していない）。残作業は1件。進捗率は、不具合かどうかが未確定のため全体100%、Phase 1 100%で据え置き。
- 2026.12.09: 01:31に残作業を再確認。記録commitをpushし、`develop`は`origin/develop`と一致（`79b6766`）。`releases/latest`は`v3.2.17.0`、Monitor・Serverは2026.12.08 13:30の起動から稼働し`/health` ok・`doctor` healthy。01:24以降はServerの遅い要求1件（01:30、2.2秒）のみで、エラー0件、Monitorの警告・エラー0件。残作業は0件。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.09: 01:24に残作業を再確認。`develop`は`origin/develop`より2件先行（`4dfd47d`・`0dd957f`、19:07と00:17の確認記録が未push）、`releases/latest`は`v3.2.17.0`、Monitor・Serverは2026.12.08 13:30の起動から3.2.17.0・優先度「通常以上」で稼働し`/health` ok・`doctor` healthy。00:17以降、Serverの遅い要求8件（00:41に5.7秒・6.2秒、他は1.3～2.6秒）、00:41:48にMonitorの待ち時間切れによる`Pipe is broken`エラー1件。Monitorは00:41に警告2件（いずれも1回で回復）、エラー0件。Control Pipeの遅延は2026.12.08にユーザーご本人の判断で完了としており、Monitorのエラーは出ていないため残作業には戻さない。残作業は未pushの記録commitのpush 1件。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.09: 00:17に残作業を再確認。`develop`は`origin/develop`より1件先行（`4dfd47d`、19:07の確認記録が未push）、`releases/latest`は`v3.2.17.0`、Monitor・Serverは2026.12.08 13:30の起動から3.2.17.0・優先度「通常以上」で稼働し`doctor` healthy。19:07以降のServerの警告・エラー29件はすべて2026.12.08 20:53～20:54のItoguruma接続失敗（接続拒否、再接続上限到達後は縮退運転で再試行）で、20:54:43にItoguruma 0.3.58へ再接続した。Itoguruma側の停止・更新によるもので、Hataoriの不具合ではない。Control Pipeの遅い要求0件、Monitorの警告・エラー0件。残作業は0件。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.08: 19:07に残作業を再確認。`develop`は`origin/develop`と一致（`22afdd2`）、`releases/latest`は`v3.2.17.0`、Monitor・Serverは13:30の起動から3.2.17.0・優先度「通常以上」で稼働し`doctor` healthy。14:23以降のServerの警告はControl Pipeの遅い要求1件（15:30、1.5秒）、エラー0件、Monitorの警告・エラー0件。同期間のServerログの増加は約100KB（約4.7時間、3.2.16.0以前は1日約30MB）。残作業は0件。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.08: 15:17に残作業を再確認。記録commitをpushし、`develop`は`origin/develop`と一致（`86944f1`）。`releases/latest`は`v3.2.17.0`、Monitor・Serverは13:30の起動から稼働し`/health` ok・`doctor` healthy、15:13以降の警告・エラーは0件。残作業は0件。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.08: 15:13に残作業を再確認。`develop`は`origin/develop`より1件先行（`6c7563c`、14:23の確認記録が未push）、`releases/latest`は`v3.2.17.0`、インストール済みアプリの登録は3.2.17.0の1件、Monitor・Serverは13:30の起動から優先度「通常以上」で稼働し`/health` ok・`doctor` healthy。14:23以降のServer・Monitorの警告・エラーは0件。トレイランプの描き方をYosuga・Moyai・Kugutsu・Kotodamaと同じ単色にする依頼は3.2.16.0（`4638d70`）で取り込み済みで、検証用に作った一時作業フォルダーは削除した。残作業は未pushの記録commitのpush 1件。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.08: 14:23に残作業を再確認。`develop`は`origin/develop`と一致（`5017960`）、`releases/latest`は`v3.2.17.0`、Monitor・Serverは13:30の起動から3.2.17.0・優先度「通常以上」で稼働し`doctor` healthy。14:00以降のServerの警告・エラーは0件、13:30以降のMonitorの警告・エラーも0件。残作業は0件。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.08: 3.2.17.0をGitHub Releaseとして公開（ユーザーご本人の承認）。検証記録`docs/validation/2026-12-08-installer-3.2.17.0.md`を追加し、PR #23で`develop`を`main`へ反映（1回目は必須チェック`validate`の実行中で拒否、成功後に再実行してmerge、merge commit `4dc30bb`）、タグ`v3.2.17.0`を作成し、Release `473264156`に導入・確認済みと同じMSI（SHA-256 `ca545fd7…99aa`、未署名）を添付。`releases/latest`が`v3.2.17.0`を返し、MSIのURLが`/download/v3.2.17.0/`、APIのダイジェストが一致することを確認。残作業は0件。
- 2026.12.08: 14:00に残作業を再確認。`develop`は`origin/develop`と一致（`661e1e5`）、Monitor・Serverは13:30の起動から3.2.17.0で稼働。13:30以降のServerログは113行（以前は3秒ごとに5行）、警告2件はControl Pipeの遅い要求（13:31の起動直後の`status`、13:39の`monitor`、いずれも約1.8秒）、エラー1件は外部の呼び出し元が存在しないTask IDで`task_get`を呼んだもの。Monitorの警告・エラーは0件。3.2.16.0・3.2.17.0のGitHub Release公開を残作業1件とした。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.08: Control Pipeの応答が数秒遅れる不具合を、ユーザーご本人の判断で完了とした（3.2.15.0の優先度引き上げ後は起動直後の1件のみ）。残作業は0件。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.08: 3.2.17.0を導入し、Serverのログが1日約30MBに増えていた問題を解消。原因は3.2.13.0のトレイランプのためにMonitorが3秒ごとに呼ぶ`/health`で、ASP.NET Coreが1回につき情報ログを5行書いていたこと。分類`Microsoft.AspNetCore`を警告以上だけ記録するようにした（`ServerLogFilters`、`fileLogging.minimumLevel`の例外として`CONFIG.md`・`CONFIG.ja.md`に記載）。MCP要求の処理はMCPサーバー側のログに、要求の失敗は警告・エラーとして残る。Releaseビルド警告0・エラー0、テスト330件合格（スキップ1件、追加1件）。ユーザー単位MSI `Hataori-3.2.17.0-user-x64.msi`（SHA-256 `ca545fd736e296cb45838d012e375729a6f3a9b519f44db0fd98f8298b6f99aa`、未署名）を`--stop`で停止後に`E:\Hataori`へ導入（終了コード0）、WMIで起動、`doctor` healthy。導入後の1分間のログの増加は0バイト（以前は約21KB/分）で、起動時の記録やMCP要求の記録は残ることを確認。GitHub Releaseは未公開。残作業は1件。
- 2026.12.08: 3.2.16.0を導入。担当不明で未commitだった2件の変更をユーザーご本人の指示で採用。①Serverのファイルログは、書き込みに失敗しても行をメモリに保持して250ミリ秒ごとに再試行し、書けるようになった時点で失敗期間を警告1行で記録して再開する（保持の上限は1万行、超えた分は古い行から捨てて件数を記録）。作業ツリーの修正には改行を置き換える文字リテラルに実際の改行文字が入っておりコンパイルできない誤りがあったため直し、再開時の警告行を数えていなかったテストも直した。②トレイランプの描き方をYosuga・Moyai・Kugutsu・Kotodamaと同じ（白い縁の内側を状態色の単色で塗る）にした。Releaseビルド警告0・エラー0、テストはCore 17・CLI 54・Infrastructure 53（スキップ1）・Monitor 100・Server 105件合格。ユーザー単位MSI `Hataori-3.2.16.0-user-x64.msi`（SHA-256 `faec8ea80c3c3b4637deee74c43afeaa31af99eb0168b2ec78e45081b8de58dc`、未署名）を`--stop`で停止後に`E:\Hataori`へ導入（終了コード0）、WMIでMonitorを起動しServerも起動、`doctor` healthy。実機で当日のログを書き込み禁止で約10秒開いた結果、13:14:29～13:14:38に36回失敗した後に再開し、警告1行（DroppedLines=0）を記録して以後も記録が続くことを確認。GitHub Releaseは未公開。残作業は2件。
- 2026.12.08: 残作業を再確認。`develop`は`origin/develop`と一致（`871a1db`）、作業ツリーにファイルログの修正とトレイランプの描き方の変更が未commitで残る（担当のActiveタスクなし）。Monitor・Serverは2026.12.05 19:58の起動から3.2.15.0で稼働し、Serverのログは再開済み。Serverのログが3.2.13.0以降1日約30MBに増えた原因が、トレイランプのための3秒ごとの`/health`呼び出しの情報ログ（1回5行）と分かり、残作業に追加して3件。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.05: Serverのファイルログが08:33:43で停止（Serverは稼働中で`/health` ok）。`FileLoggerProvider.WriteLoopAsync`に例外処理がなく、書き込みに一度失敗すると再起動まで記録が止まる不具合。同時刻に調査用スクリプトが当日のログを書き込み禁止の共有モードで開いており、これがきっかけとみられる。以後のログは`E:\Hataori\logs`に残らず、未書き込みの行はメモリに溜まる。修正とServerの再起動が必要（ユーザーの判断待ち）。
- 2026.12.05: Control Pipeの数秒の遅れの原因を調査（コード変更なし）。`E:`はHDD（ST3000DM001）で、NTFSの記録（イベント170）から1時間ごとのE:の待ち時間と遅い要求の件数を比較した。3.2.14.0以前は1秒超の待ちと相関0.53。一方、3.2.15.0の導入後も12.05 00:16～02:16に1秒超の待ちが2,322件あったが、遅い要求は0件で、ディスクの混雑だけでは説明できない。Serverを1コアに限定した約40秒の試験（試験後に元へ戻した）では、優先度「通常」のServerは「通常以上」の負荷で応答の中央値436ミリ秒・最大922ミリ秒、「通常以上」のServerは同じ負荷で9ミリ秒・46ミリ秒。優先度の低いServerのCPU待ちが有力な原因で、3.2.15.0の優先度引き上げが効いたと考えられる。ただし数秒の遅れそのものは再現しておらず、過去の発生時刻のCPU負荷も記録がないため、断定はできない。
- 2026.12.05: 01:12に残作業を再確認。`develop`は`origin/develop`と一致（`01dce06`）、`releases/latest`は`v3.2.15.0`、Monitor・Serverは2026.12.04 11:56の起動から3.2.15.0で稼働し`doctor` healthy。2026.12.04 21:57以降もServerの遅い要求0件、Monitorの警告・エラー0件（起動から約13時間、起動直後の1件のみ）。Serverのエラー1件（01:11、`task_list_by_workspace`の`workspaceId`欠落）は確認作業での呼び出し誤りで、製品の不具合ではない。この間に高負荷の時間帯があったかは計測していない。残作業はControl Pipeの遅延原因の特定1件で変更なし。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.04: 21:57に残作業を再確認。`develop`は`origin/develop`と一致（`01dce06`）、`/health` ok 3.2.15.0。起動直後の1件を除き、11:56から約10時間、Serverの遅い要求・Control Pipeのエラー、Monitorの警告・エラーはいずれも0件（3.2.14.0では2026.12.03 19:56～2026.12.04 11:25に遅い要求598件）。この間のPC全体の負荷は計測していない。残作業はControl Pipeの遅延原因の特定1件で変更なし。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.04: 15:39に残作業を再確認。`develop`は`origin/develop`と一致（`f895a02`）、`releases/latest`は`v3.2.15.0`、Monitor・Serverは11:56の起動から優先度「通常以上」で稼働し`/health` ok 3.2.15.0、`doctor` healthy。15:21以降の遅い要求・エラーは0件、Monitorの警告・エラーも0件。残作業はControl Pipeの遅延原因の特定1件（高負荷時の観察を継続）。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.04: 3.2.15.0をGitHub Releaseとして公開（ユーザーご本人の承認）。検証記録`docs/validation/2026-12-04-installer-3.2.15.0.md`を追加し、PR #22で`develop`を`main`へ反映（Moyai経由でmerge、merge commit `dd1f1c8`）、タグ`v3.2.15.0`を`dd1f1c8`へ作成し、Release `468779118`に導入・確認済みと同じMSI（SHA-256 `b2418703…b72c`、未署名）を添付。`releases/latest`が`v3.2.15.0`を返し、MSIのURLが`/download/v3.2.15.0/`、APIのダイジェストが一致することを確認。残作業はControl Pipeの遅延原因の特定1件。
- 2026.12.04: 15:21に残作業を再確認。`develop`は`origin/develop`と一致（`b3260bd`）、`releases/latest`は`v3.2.14.0`（3.2.15.0は未公開）。Monitor・Serverは11:56の起動から優先度「通常以上」で稼働し`/health` ok 3.2.15.0、`doctor` healthy。起動後のServerの遅い要求は1件（11時台、1.4秒）、エラー0件、Monitorの警告・エラー0件。15:00～15:05のSolutionビルド・全テスト実行中も遅い要求0件（3.2.14.0では同種の作業中に161件、最大34.3秒）。観察は約3.5時間・高負荷1回分のため、原因の特定は未了で継続。Githubieの完了連絡（Itoguruma `752cff76c0de4425ae13239db406781f`）は、スレッド`hataori-githubie-release-retag-20261129`を`hataori`と送信元エージェントの受信箱でリースしても未処理0件で、処理済みと判断し残作業から外した。残作業は2件。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.04: 担当未登録で未commitだった3.2.15.0の変更（プロセス優先度の引き上げ）を、ユーザーご本人の指示で再検証してcommit。Releaseビルド警告0・エラー0、テスト327件合格（スキップ1件）。ソースの最終更新（11:45）がMSI作成（11:54）より前で、`E:\Hataori`の3.2.15.0（Monitor・Serverとも優先度「通常以上」で稼働）と内容が一致することを確認。GitHub Releaseは未公開。
- 2026.12.04: 3.2.15.0でServerとMonitorの優先度を起動時に「通常以上」へ上げた（ユーザーご本人の指示。子プロセスのAgentは「通常」のまま）。Releaseビルド警告0・エラー0、テスト327件合格（スキップ1件）。ユーザー単位MSI `Hataori-3.2.15.0-user-x64.msi`（SHA-256 `b2418703eb5e38e5e6da10c8070174cc8a8cbea9ba5b7356384d329ccc14b72c`、未署名）を`E:\Hataori`へ導入（終了コード0、設定ファイル不変、登録は3.2.15.0の1件、`/health` ok、`doctor` healthy）。16プロセスのCPU負荷をかけた比較では、Monitor向け応答の中央値が「通常」40ミリ秒、「通常以上」5ミリ秒。ただし1秒を超える遅れはどちらも0件で、実際に起きた数秒の遅れは再現しなかった。このため、同日の「CPU待ちが主因」との判断は取り下げ、原因は未確定とする。DBを読む処理は遅く、ディスクを使わない`/health`は速いことから、ディスクの待ちが次の候補（未検証）。
- 2026.12.04: Control Pipeの遅い要求の原因を調査（コード変更なし）。PC全体のCPU待ちが主因と判断（同日の負荷試験で再現せず、この判断は取り下げ）。確認時は4コアのCPU使用率99.6%、実行待ち17件で、上位はVBCSCompiler 17.6%、MsMpEng 11.4%、dotnet 10.6%、claude 9.6%（Hataoriは上位14件に含まれない）。7分間の同時計測では、Hataoriと無関係な計測プロセスでも1ミリ秒の待機が最大1,038ミリ秒、スナップショットのTask読み取り（通常10ミリ秒）が最大1,725ミリ秒へ延びた。遅い要求がある分のMCPツール呼び出しも中央値309ミリ秒（他の分は4.7ミリ秒）。計測中の遅い要求は3件で標本は少なく、過去の発生時刻の負荷は未計測。改善案はServerとMonitorのプロセス優先度を「通常以上」へ上げること（未実施、ユーザーの判断待ち）。
- 2026.12.04: 11:25頃に残作業を再確認。`develop`は`origin/develop`と一致（`82c7745`）、Monitor・Serverは2026.12.03 19:25の起動から停止なく稼働し`/health` ok 3.2.14.0。前回確認後の12.03 19:56以降、Serverの遅い要求598件（平均2.8秒、最大10.9秒。12.03 20時台138件、12.04 02時台101件、10時台146件など）、Monitorの警告123件・エラー8件（連続失敗は最大5回、いずれも回復）、Server側の`Pipe communication failed`104件を記録。確認時のCPU使用率は100%で、上位10プロセスにHataoriは含まれない。発生時刻の負荷は未計測のため、原因は未確定。残作業は、この遅延の原因調査と、Githubieからの完了連絡（Itoguruma `752cff76c0de4425ae13239db406781f`）のACK状況の確認の2件。進捗率は全体100%、Phase 1 100%で据え置き（調査結果により見直す）。
- 2026.12.03: 19:55に残作業を再確認。`develop`は`origin/develop`と一致（`2dc08d2`）、`releases/latest`は`v3.2.14.0`、インストール済みアプリの登録は3.2.14.0の1件、Monitor・Serverは19:25の起動から停止なく稼働し`/health` ok・`doctor` healthy。3.2.14.0起動後は遅い要求・エラー・警告とも0件。3.2.13.1稼働中の18:06～18:31（3.2.14.0のSolutionビルド・全テスト・MSI作成と同時間帯）にServerの遅い要求161件（最大34.3秒）、Monitorは最大5回連続のタイムアウトでエラー3件を記録し、いずれも回復（連続失敗時だけエラーにする設計どおり）。残作業は0件。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.03: 3.2.14.0のGitHub Release公開を完了。PR #21で`develop`を`main`へ反映（ユーザーご本人がmerge、merge commit `ab6adfa`。Moyai経由のmergeはGithubieの`pull_request_blocked`で実行前に拒否）、タグ`v3.2.14.0`を`ab6adfa`へ作成し、Release `467578935`に導入・確認済みと同じMSI（SHA-256 `bc879386…24b7`、未署名）を添付。`releases/latest`が`v3.2.14.0`を返し、MSIのURLが`/download/v3.2.14.0/`、APIのダイジェストが一致することを確認。残作業は0件。
- 2026.12.03: 3.2.14.0をGitHub Releaseとして公開（ユーザーご本人の承認）。3.2.13.1は4番目の版の要素だけを上げたため、`E:\Hataori`で3.2.13.0と別製品として並んで登録された（Windows InstallerのMajor Upgradeは4番目を比較しない）。公開を止め、3番目を上げた3.2.14.0（`5596b18`）でビルド警告0・エラー0、テスト326件合格（スキップ1件）、MSI（SHA-256 `bc879386…24b7`、未署名）を導入して登録が3.2.14.0の1件に戻ったこと、`/health` ok、MCP 28 tools、`doctor` healthyを確認。検証記録`docs/validation/2026-12-03-installer-3.2.14.0.md`。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.03: 3.2.13.1（後に3.2.14.0へ版上げ）でトレイアイコン右下の状態ランプを見やすくした（ユーザーご本人の依頼）。Itogurumaのトレイランプと同様に、白い縁を含む直径をアイコン幅の7/16（16pxで7px）から半分（8px）へ広げ、色の部分を上が明るいグラデーションで塗り、状態色を45%暗くした縁線で囲む。`McpTrayIconsTests`に直径・中央のグラデーション色・暗い縁線・白い縁の検証を追加。Releaseビルド警告0・エラー0、テスト326件合格（スキップ1件）、8倍拡大画像で4色を目視確認。ユーザー単位MSI `Hataori-3.2.13.1-user-x64.msi`（SHA-256 `b8bf4513f64dee5a7b64123c1d406026fdfea876e4bb95e88daa1ee9d14132c8`、未署名）を`E:\Hataori`へ導入（終了コード0、設定ファイルのハッシュ不変）し、WMIで起動。`/health` ok・3.2.13.1、`doctor` healthy。GitHub Releaseは未公開。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.03: 残作業を再確認。`develop`は`origin/develop`より1件先行（`a46a295`、2026.12.01の記録commitが未push）、`releases/latest`は`v3.2.13.0`、`E:\Hataori`は3.2.13.0で`doctor` healthy。前回確認（12.01 23:09）以降、12.02 05:11～05:21にServerの遅い要求27件（最大8.1秒、原因の負荷は未確認）があり、Monitorは3回・4回連続のタイムアウトでエラー2件を記録し、いずれも数秒で回復（連続失敗時だけエラーにする3.2.12.0の設計どおり）。同時間帯にServer側はControl Pipeの`Pipe is broken`をエラーとして10件記録。05:29にItogurumaへの接続拒否（Itoguruma側の停止）。12.03 07:51と08:13のWindows再起動（イベントID 1074）でServer・Monitorは終了ログなしで停止し、08:20に起動して稼働中。残作業は未pushの記録commitのpush 1件。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.01: 23:09に残作業を再確認。`develop`は`origin/develop`と一致（`9d7529e`）、`releases/latest`は`v3.2.13.0`、Monitor・Serverは04:58の起動から停止なく稼働し`doctor` healthy。12:05以降のServerの遅い要求は12時台12件（最大1.8秒）、17時台61件（平均2.5秒、最大7.2秒）。Monitorは17:34～17:38に警告4件（連続失敗は最大2回）で、エラーは0件。残作業は0件。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.01: 残作業を再確認。`develop`は`origin/develop`と一致（`8720370`）、`releases/latest`は`v3.2.13.0`、`E:\Hataori`は3.2.13.0で`doctor` healthy。Release前のSolutionビルド・全テスト実行中（11:55～12:05）に、Serverの遅い要求が32件（最大5.8秒）、Monitorは12:03に3回連続のタイムアウトでエラー1件を記録し、4秒後に回復を記録した（連続失敗時だけエラーにする3.2.12.0の設計どおり）。残作業は0件。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.01: 3.2.13.0をGitHub Releaseとして公開（ユーザーご本人の承認）。Release前にビルド警告0・エラー0、テスト326件合格（スキップ1件）を確認し、検証記録`docs/validation/2026-12-01-installer-3.2.13.0.md`を追加。PR #20で`develop`を`main`へ反映（merge commit `ea066b8`）、タグ`v3.2.13.0`を作成し、Release `464216446`に導入・確認済みと同じMSI（SHA-256 `e5ee9743…13a1`、未署名）を添付。`releases/latest`が`v3.2.13.0`を返し、MSIのURLが`/download/v3.2.13.0/`、APIのダイジェストが一致することを確認。残作業は0件。
- 2026.12.01: 残作業を再確認。GitHubの最新正式Releaseは引き続き`v3.2.11.0`（Release ID `461702878`）で、3.2.13.0は未公開。`E:\Hataori`は3.2.13.0で`doctor` healthy。本日（～11:00）のServerの遅い要求は4件（1.0～1.6秒、Monitorの待ち時間5秒未満）、Monitorの警告・エラーは0件。残作業は3.2.13.0のGitHub Release公開の1件で変更なし。進捗率は全体100%、Phase 1 100%で据え置き。
- 2026.12.01: 残作業の訂正。MonitorからのAgent Runのキャンセルは2026.11.28に3.2.9.0で合格済み（`docs/validation/2026-11-03-monitor-live-acceptance.md`）であり、残作業へ加えたのは誤り。Monitorの受入確認の未確認項目はすべて確認済みのため、受入確認軸を50→100とし、Monitor 88%→100%、Phase 1 98%→100%、全体99%→100%。履歴表へ2026.12.01列を追加し、進捗グラフを同期。残作業は3.2.13.0のGitHub Release公開の1件。
- 2026.12.01: Control Pipeタイムアウト対策の高負荷時ログ確認を、2回の観察（Monitorのエラー0件が2回、2回目はServerの遅い要求も0件）に基づきユーザーご本人の判断で完了とした。続けてMonitorの受入確認の未確認項目を再点検し、Agent Runのキャンセルの実機確認と、3.2.13.0のGitHub Release公開を残作業2件とした。進捗率は全体99%、Phase 1 98%で据え置き（Monitorの受入確認の証跡粒度が未達のため）。
- 2026.12.01: 高負荷時のログ確認の2回目。3.2.13.0で06:26～06:28（CPU使用率 平均82%、瞬間最大100%）に、Serverの遅い要求0件、Monitorのエラー0件。04:58の起動以降、遅い要求とMonitorの警告は起動直後の各1件のみ。
- 2026.12.01: 残作業を再確認。3.2.12.0導入後の高負荷時（11.30 23:30～23:31）のログで、Monitorはエラー0件・警告のみ（連続失敗は最大2回で回復）、Serverの遅い要求は19件（平均1.9秒、最大5.6秒）。エラー記録の抑止は確認できたが観察は1回分のため、高負荷時のログ確認を残作業1件として継続。進捗率は全体99%、Phase 1 98%で据え置き。
- 2026.12.01: トレイアイコンにMCPサーバー状態ランプ（右下の色付きの丸。色は状態ランプと同じ。ツールチップに状態も表示）を追加し、3.2.13.0として導入。Releaseビルド警告0・エラー0、Monitorテスト100件合格。ユーザー単位MSI `Hataori-3.2.13.0-user-x64.msi`（SHA-256 `e5ee9743f8e5a52f3fb62df4de9b0e4c42537d0c66893581259790188c5b13a1`）を、`--stop`で停止後に`E:\Hataori`へ導入（1回目は同時刻のShiori MSI導入と重なり終了コード1618、終了を待って再実行し終了コード0）。WMIでMonitorを起動し、Serverも起動、`doctor` healthy。通知領域のアイコン右下に緑の丸が出ることをユーザーご本人が目視で確認。
- 2026.11.30: 3.2.12.0（Control Pipeタイムアウト対策のみ。トレイランプは含まない）をユーザーご本人の判断で作成。HEAD（`70e325c`）から作った検証用作業フォルダで版上げし、Releaseビルド警告0・エラー0、テスト321件合格（1件スキップ）。ユーザー単位MSI `Hataori-3.2.12.0-user-x64.msi`（115,159,040バイト、SHA-256 `9c5db5fe9b091984508a24afadfeef22516a3c3eff77b05e09cc6944ea4d18ea`）を、`--stop`で停止後に`E:\Hataori`へ導入（終了コード0、設定不変）。WMIでMonitorを起動し、Serverを子プロセスとして起動（どちらもジョブ外）、`/health` ok 3.2.12.0、`doctor` healthy。トレイランプは3.2.13.0へ繰り下げ。
- 2026.11.30: Control Pipeタイムアウト対策を実装（commit `ecb8873`、版は未更新）。①Serverは、Monitorのスナップショット用にTaskを全件読まず、SQLで実行中のTaskと終了済みの新しい200件だけを読む（`ListActiveAndRecentAsync`）。②Monitorは、接続の一時的な失敗を1～2回目は警告、3回続いた時点でエラー1件として記録し、回復するまで記録せず、回復時に情報として記録する（接続欄の表示は毎回更新）。Releaseビルド警告0・エラー0。担当不明のトレイランプ変更を除いたHEADからの検証用作業フォルダでテスト321件合格（1件スキップ）、トレイランプ変更を含む作業ツリーでは327件合格（1件スキップ）。実機への導入は、同じ3.2.12.0を予定しているトレイランプ作業と版をそろえて行う。
- 2026.11.30: Control Pipeタイムアウト再発を調査。遅い要求はすべてMonitorのスナップショット取得（`monitor`）で、11.29 09時台298件・10時台209件、処理時間は平均3.5秒・最大13秒。同じ要求の読み込み（約10ms、Task 812件・約60万文字）を直接計測すると速く、同時刻にMonitor側の受け取り（write）も1～2.5秒遅れていたため、PC全体の負荷によると判断。同時間帯に他製品のMSI導入・削除（Kotodama、Shiori、Kugutsu等）、カーネルのLiveKernelEvent（1cc・1a8・1b8）とBlueScreen 9fの報告、KelpieMCPServerの異常終了が記録されている。HataoriのServerへのMCP要求は09時台126件と少なく、Hataori自身の負荷ではない。一方、Hataori側にも、3秒ごとに全Task（要約・結果の長文を含む）を読み込んでからメモリ上で絞り込む処理と、一時的な遅延を毎回エラーとしてMonitorログとWindowsイベントログ（11.29 09～11時に714件）へ記録する処理があり、負荷時の影響と記録量を大きくしている。修正案は、①SQLで実行中と新しい項目だけを読む、②連続して失敗した場合だけエラーにし、単発の遅延は警告にする。
- 2026.11.30: 更新MSIによるMonitorの自動更新を実機で確認。Githubie 2.2.5.0の`tag_name`指定で、Release `461702878`のタグが`v3.2.11.0`へ付け直された（Githubieの監査記録 07:47、Claude Codeの本セッション以外の接続から実行）。`releases/latest`は`v3.2.11.0`、MSIのURLは`/download/v3.2.11.0/`。その後のMonitor（3.2.10.0）起動で、07:50にMSIを取得（SHA-256 `d96d5394…42e1`がAPIのダイジェストと一致）、07:50:25にServerを停止、07:51:56にWindows Installerが3.2.11.0のインストール成功（状態0。`E:\Config.Msi`のロールバックフォルダ削除でエラー2911の警告のみ）、07:52:10に更新用プロセスがMonitorをトレイ格納で再起動し、07:52:26にServerが起動。Monitor・Server・CLIは3.2.11.0、`/health` ok。Monitorの受入確認軸は50→100。一方、3.2.10.0稼働中の2026.11.29～30にMonitorのControl Pipe応答タイムアウトが計296件（11.29 09時台184件、10時台76件など）、Serverの遅い要求が11.29に707件記録されており、2026.11.28に完了扱いとした再発観察の結論が崩れた。未解決の主要な不具合として実装・範囲軸を100→50とし、Monitorは88%で据え置き（3.2.11.0起動後の07:52～12:43はタイムアウト0件）。全体99%、Phase 1 98%で据え置き。
- 2026.11.29: 残作業を再確認。`releases/latest`（Release ID `461702878`）のタグは引き続き `untagged-6295c7f12d279da9cc06` で、Githubie（2.2.4.1）へのタグ付け直しCRは未着手、MoyaiへのCRは保留のまま。残作業は自動更新の実機確認1件（タグ付け直し待ち）で変更なし。進捗率は全体99%、Phase 1 98%で据え置き。
- 2026.11.29: Monitorの更新先 `releases/latest` がHataori 3.2.11.0を返すことを確認。タグが `untagged-6295c7f12d279da9cc06` のため、実機の3.2.10.0は版番号として解釈できず、自動更新の実機確認は保留。公開MSIのSHA-256はGitHub APIのダイジェストと一致し、Authenticodeは未署名。Hataoriは署名せずに配布することをユーザーご本人が判断。タグ付け直し機能をGithubie・MoyaiへCRで依頼済み（Moyaiは前提CR対応待ちで保留）。

- 2026.11.28: 最新列に常駐ホスト100%・全体99%を反映し、進捗グラフを同期。GitHubの最新正式Releaseは `v3.1.22.0` と再確認し、実機の自動更新確認を残作業1件とした。

- 2026.11.28: 残作業を再確認。更新MSIによる自動更新は、Monitorの更新先がGitHubの最新正式Release（`releases/latest`、現在`v3.1.22.0`）であり、導入済みの3.2.10.0より新しい正式Releaseがないため、現状では実機確認できないことを確認。確認には3.2.x以降の正式Releaseの公開（ユーザーご本人の承認が必要）が前提。グラフ（`progress/progress-chart.svg`）が2026.11.27列以降未更新であることを残作業へ追加し2件。進捗率は全体99%（表は次の列で反映）、Phase 1 98%で据え置き。
- 2026.11.28: Windows再起動（19:31）後のログオンで、Monitorが`HKCU\…\Run`の`--startup`によりexplorer.exeから19:34に自動起動し、Serverを子プロセスとして起動したことを確認（どちらもジョブ外、`/health` ok、`doctor` healthy）。トレイ格納状態からの画面復帰は、2回目の起動による復帰処理（同一プロセスのウィンドウ再表示）で確認済みで、トレイアイコンのダブルクリック自体はComputerUseの左クリック制限のため未操作。なお実機は3.2.10.0（アイコン変更）で稼働しており、作業ツリーに担当不明の未コミット変更（`Directory.Build.props`、`assets/icon/*`、`MonitorIconTests.cs`）がある。
- 2026.11.28: 3.2.10.0で、トレイアイコンのダブルクリックによりMonitor画面が開くことをユーザーご本人の操作で確認。同日確認済みの実際のログオンからの自動起動と合わせ、常駐ホストの受入確認軸を50→100とし88%→100%。Monitorは更新MSIによる自動更新が未確認のため88%で据え置き。全体は10カテゴリ合計988%で98.8%→99%（次の列で反映）、Phase 1は98%で据え置き。残作業は1件。
- 2026.11.28: 担当不明だった3.2.10.0のアイコン変更（機織り機の線画から、16×16の格子上に枠と3×3の点を置いた織物のドット絵へ変更。正本はSVG、`build_icon.py`がSVGからPNGと9サイズのICOを最近傍拡大で生成）をユーザーご本人の判断で採用。`build_icon.py`で再生成し、ICOの全フレームがPNGと画素一致することを確認（再生成でファイルの大きさは変わったが、正本SVGからの出力）。Releaseビルド警告0・エラー0、テスト317件合格（1件スキップ、Monitor 93件にトレイ用16×16の点9個を数えるテストを含む）。実機は導入済みの3.2.10.0のため再導入なし。残作業を2件へ更新。進捗率は据え置き。
- 2026.11.28: 残作業を再確認。ログオン時の自動起動確認を完了扱いとし、担当不明の3.2.10.0アイコン変更の採否判断を追加して3件。HataoriのActiveタスクに当該変更の担当はない。進捗率は全体98%、Phase 1 98%で据え置き。
- 2026.11.28: Control Pipeタイムアウトと無言停止の再発観察を完了。3.2.7.0導入（2026.11.26 23:58）から2026.11.28 08:00までの約32時間で、Monitorの応答タイムアウトは意図した停止中の2件（3.2.8.0で抑止済み）のみ、遅い要求（1～2秒、Monitorの待ち時間5秒未満）は11件。ServerとMonitorの停止・起動は、導入作業とトレイからの停止→起動確認による7回すべてが開始・停止ログ付きで、ログなしの停止は0件。残作業1を完了。残作業2件、進捗率は全体98%、Phase 1 98%で据え置き。
- 2026.11.28: MonitorからのAgent Runキャンセルを実機確認（ユーザー承認のもと）。DBをSQLiteの`.backup`で`data\hataori.db.bak-agentrun-test-20261128030200`へ退避（整合性ok）後、待機中の使い捨てRun `monitor-acceptance-run-20261128` を`agent_runs`へ1件直接追加。自動実行は無効のため起動せず。Monitorで確認画面のRun ID一致を確認してキャンセルし、一覧とDBで`cancelled`（開始時刻・プロセスIDなし）、`quick_check` okを確認。Monitor受入手順（表示・更新・Task／Agent Runキャンセル）がすべて合格し、TODO.mdの項目を完了。Monitorの受入軸はトレイからの画面復帰と更新MSIの自動更新が未確認のため据え置き。残作業3を完了。
- 2026.11.27: 3.2.9.0でMonitorの自動更新後に一覧の選択が先頭へ戻り、キャンセルボタンが無効のままになる問題を修正。原因は、更新中（`_refreshing`）にボタンの可否を判定し、更新後に判定し直していなかったことと、一覧の差し替えで選択を引き継いでいなかったこと。Task ID・Run IDで選択行を、スクロール位置も保持し、選択行が消えた場合は先頭行を選ぶ。Monitorテスト92件（追加2件）を含む315件合格（1件スキップ）。ユーザー単位MSI `Hataori-3.2.9.0-user-x64.msi`（SHA-256 `e9bbcce27b7637246006dd4d5b477f45839d8eddc6ef2910f90a78b7bc0a2b83`）を`E:\Hataori`へ導入（終了コード0、設定不変、`/health` ok）し、WMIで起動。実機で、4行目の実行中Taskが自動更新後も選択されたまま「Taskをキャンセル」が有効なことを確認（キャンセルはしていない）。残作業3を完了。
- 2026.11.27: Monitorの実機受入確認を実施（ユーザーご本人のComputerUse許可のもと、Monitorウィンドウのみ操作）。表示（Server running、Itoguruma connected、MCP running、SQLite connected）、手動・自動更新、使い捨てTask `monitor-acceptance-disposable-20261127` のMonitorからのキャンセル（確認画面のTask ID一致、`Cancelled from Monitor.`）は合格。Agent Runのキャンセルは`activation.enabled`がfalseで使い捨てRunを作れないため未実施。自動更新のたびに一覧の選択が先頭へ戻り「Taskをキャンセル」が無効表示になる操作性の問題を確認し、残作業へ追加。記録は`docs/validation/2026-11-03-monitor-live-acceptance.md`。受入軸は一部合格のため据え置き。
- 2026.11.27: 実プロセスを使う`UserServerProcess`・`McpServerController`の自動テスト7件を追加（起動・標準入力を閉じた正常停止・再起動での別プロセス化・Healthが正常になるまでの起動と停止・プロセスのみで応答なし・HTTPエラー・停止要求を無視した場合の10秒後の強制終了・同名の別インストールを数えないこと）。テスト専用の代用Server `tests/Hataori.Monitor.TestServerStub` を一時インストール先へ`Hataori.Server.exe`として配置し、実機のServerに影響しないことを確認。Monitorテスト90件を含む313件合格（1件スキップ）。常駐ホストの自動テスト軸を50→100とし75%→88%、全体は96%→98%（10カテゴリ合計976%、平均97.6%）、Phase 1は98%で据え置き。2026.11.27列を追加（グラフ`progress/progress-chart.svg`は未更新）。残作業3を完了。
- 2026.11.27: Monitorのテストが実際のMonitorログ（`%LOCALAPPDATA%\Hataori\Monitor\logs`）へ書き込む問題を修正。`MonitorFileLogger`に出力先ディレクトリを指定するコンストラクターを追加し、テストは一時フォルダ（`%TEMP%\hataori-monitor-tests\logs`）へ出力。テスト実行の前後で実際のMonitorログの大きさ・更新日時が変わらないことを確認。Monitorテスト83件（追加1件）を含むテスト合格。製品の動作は変わらないため版更新・実機導入なし。残作業2を完了。
- 2026.11.27: 残作業を再確認。3.2.8.0（`2ee39ab`）を`develop`へpush済み（Moyai停止中のためGithubie経由、その後Moyai 2.1.0.2で同期を確認）。残作業6件、進捗率は全体96%、Phase 1 98%で据え置き。
- 2026.11.27: 3.2.8.0で、トレイの「MCPサーバー」メニューからServerを停止している間と、起動・停止・再起動の実行中は、Monitorがスナップショットを取得せずタイムアウトをエラー記録しないよう変更（接続欄には停止中と起動方法を表示）。メニューから起動するか、別の手段で起動されて状態確認で稼働中になると取得を再開。Monitorテスト82件（追加2件）を含む303件合格（1件スキップ）。ユーザー単位MSI `Hataori-3.2.8.0-user-x64.msi`（SHA-256 `dd598210964bcbd9c54a2c604b5a6207d3de4b3b79d1fdb033862b1ffe0d2e2a`）を`E:\Hataori`へ導入（終了コード0、設定不変、`/health` ok）し、WMIで起動。残作業2を完了。
- 2026.11.27: 残作業を再確認。トレイからの停止→起動確認を完了し、停止中のMonitorのタイムアウト記録の抑止を追加して7件。進捗率は全体96%、Phase 1 98%で据え置き（Monitorの受入確認は一部のみのため88%のまま）。
- 2026.11.27: トレイの「MCPサーバー」メニューで停止→起動を実機確認（操作はユーザーご本人、確認はClaude Code）。00:21:07にServerが正常停止のログを記録して終了し、00:21:22に再起動、00:21:23に`127.0.0.1:45440`で待受開始、`/health` ok 3.2.7.0。再起動後のServerもジョブ外で稼働。停止中の約15秒にMonitorがスナップショット取得のタイムアウトを2件エラー記録（意図した停止中の記録で、抑止は改善候補）。ComputerUseではタスクバーが左クリックのみのためトレイの右クリックは不可だった。残作業2を完了。
- 2026.11.27: 残作業を再確認。3.2.7.0は2026.11.26 23:58の起動から停止なく稼働し、00:11時点でControl Pipeの遅い要求・Monitorのタイムアウトは0件。00:11にItogurumaへの接続拒否（再接続上限到達、縮退運転で再試行）を記録したが、Itoguruma側の停止によるもので、Hataoriの不具合ではない。残作業7件、進捗率は全体96%、Phase 1 98%で据え置き。
- 2026.11.27: 3.2.7.0でControl Pipeの書き込み遅延を修正。3.2.6.0導入後も1秒超の要求が4分半で19件あり、内訳の大半が書き込み（1～2秒）だったため、約12万文字の応答を約1KB単位で往復していたことが原因と判断。パイプのカーネルバッファとServer・Monitor・CLIのストリームバッファを64KBへ拡大。ユーザー単位MSI `Hataori-3.2.7.0-user-x64.msi`（SHA-256 `49e273e12c8bdff32b004a5a3df6b8f55b5ddbb2fb754973eab613f07c47967c`）を`E:\Hataori`へ導入（終了コード0、設定不変、`/health` ok）し、WMIで起動。起動後4分間で遅い要求0件、Monitorのタイムアウト0件。テスト304件合格（1件スキップ）。進捗率は据え置き。
- 2026.11.26: 3.2.6.0でMonitorのControl Pipeタイムアウトを修正。原因はMonitorが3秒ごとに全Task 823件（約46万文字）を取得し、応答に0.6～3.9秒かかっていたこと（Monitorの待ち時間5秒）。担当者不明だった未コミット修正（実行中は全件、終了済みは新しい200件に制限、1秒超の要求を内訳付きで警告記録）をユーザー承認のうえレビューして採用し、実機で応答0.09～0.38秒・約12万文字（207件）を確認。無ログ停止の原因は、AIエージェントのツールから`Start-Process`で起動したMonitor・Serverが呼び出し元のWindowsジョブオブジェクトに属し、ジョブ終了時にまとめて強制終了されていたこと（実機で`IsProcessInJob`により確認）。WMI（`Win32_Process.Create`）で起動すればジョブ外で動くことを確認し、手順を`docs/installation*.md`へ記載。ユーザー単位MSI `Hataori-3.2.6.0-user-x64.msi`（SHA-256 `397a4aa944a47beeabef14500b7839c837142ffda54301b2b2706a4a7d693c63`）を`E:\Hataori`へ導入（終了コード0、設定不変、`/health` ok、`doctor` healthy）。Releaseビルド警告0・エラー0、テスト304件合格（1件スキップ）。進捗率は据え置き。
- 2026.11.26: 残作業を再整理。3.2.4.0・3.2.5.0のトレイメニュー追加と導入を完了扱いとし、19:55の無ログ停止の再発、別作業の未コミット変更の確認、テストのログ出力先を追加して7件へ更新。進捗率は全体96%、Phase 1 98%で据え置き。
- 2026.11.26: 3.2.5.0（トレイに全製品共通仕様の「MCPサーバー」サブメニューと4状態ランプ、状態確認・起動・停止を追加。Serverに`GET /health`を追加）。Releaseビルド警告0・エラー0、Solution Releaseテスト303件合格（1件スキップ）、ランプ4色とメニュー描画を画像で確認。ユーザー単位MSI `Hataori-3.2.5.0-user-x64.msi`（SHA-256 `6c51c512e588a5cefa9f8fa3ac642c849509ffc395de46d828cb8b69f7651e29`）を`E:\Hataori`へ上書きインストール（終了コード0、`config\hataori.json`のハッシュ不変）。Monitor起動でServerが起動し、`/health`が`ok`・3.2.5.0、`doctor` healthyを確認。トレイからの停止→起動の実機操作は未確認。Serverが19:55に終了ログなしで停止した事象を再観測（原因未調査）。進捗率は据え置き。
- 2026.11.26: 3.2.4.0（Monitorトレイメニューに「Serverを再起動」を追加、commit `045040e`）。Releaseビルド警告0・エラー0、Solution Releaseテスト266件合格（1件スキップ）。ユーザー単位MSI `Hataori-3.2.4.0-user-x64.msi`（SHA-256 `5a465bfb1f9062dd543085f9109f753d5b4087b61f49219d8f081bdb10cf4ed3`）を`E:\Hataori`へ上書きインストール（終了コード0、`config\hataori.json`のハッシュ不変）。Monitor起動でServerが起動し、`doctor` healthy、MCP `get_version`で3.2.4.0を確認。トレイからの再起動操作は未確認。進捗率は据え置き。
- 2026.11.25: 残作業を再確認。3.2.3.0は2026.11.24 22:23の起動から約13時間停止なく稼働しているが、MonitorのControl Pipe応答タイムアウトが05時台5件・11時台12件再発（Server側は応答遅延後の`Pipe is broken`）。残作業1をタイムアウト原因の調査・修正として更新。Moyai経由のGit操作が再び利用可能。進捗率は全体96%、Phase 1 98%で据え置き。
- 2026.11.25: Itoguruma 0.3.45で受信・ACKを実機確認。専用検証Project `hataori_lease_test` を`McpItogurumaClient`で登録し、送信→`get_messages`でリース（`lease_id`取得）→`ack_message`でACK成功→再取得で0件を確認（`ItogurumaLiveLeaseTests`、`HATAORI_ITOGURUMA_LIVE_TEST=1`のときだけ実行）。実機の`activation.enabled=false`は変更せず、他Projectの受信箱には触れていない。検証後に履歴・エージェント登録・Projectを削除。Itoguruma連携88%→100%、全体95%→96%、Phase 1 95%→98%。
- 2026.11.25: 3.2.3.0のMonitor・Serverが2026.11.24 22:23の起動から約6.5時間停止せず稼働し、その間MonitorのControl Pipe応答タイムアウト0件、Serverログの書き込みは22:26以降なし（警告によるログ増加の停止を確認）。残作業を6件で据え置き。進捗率は全体95%、Phase 1 95%で据え置き（更新周期内のため列は追加しない）。
- 2026.11.24: 3.2.3.0のユーザー単位MSIを`E:\Hataori`へ上書きインストール（終了コード0、設定ファイルのハッシュ不変）。起動後1分間のServerログで「not found in cache」警告0件、エラー・警告0件、Itoguruma 0.3.45への接続成功、`doctor` healthyを確認し、ログ警告の残作業を完了。なお22:03ごろMonitor・Serverが終了ログなしで停止しており（Server log 22:03:30で途絶）、17:46以降はMonitorにControl Pipe応答タイムアウトが散発。原因は未調査で残作業へ追加。進捗率は据え置き。
- 2026.11.24: Itoguruma接続時にMCPのツール一覧を一度取得し、`tools/call`のたびに出ていた「Tool '...' not found in cache」警告を止める修正を実装。Release build警告0・エラー0、Solution Releaseテスト263件合格。実機ログでの停止確認は次のMSI更新時に行う。進捗率は据え置き。
- 2026.11.24: 残作業を再整理。3.2.1.0・3.2.2.0の変更と記録を`develop`へpush済み（HEAD `9afa532`）のため完了扱いとし、残りを6件へ更新。進捗率は全体95%、Phase 1 95%で据え置き。
- 2026.11.24: 3.2.2.0のユーザー単位MSIを`E:\Hataori`へ上書きインストール（終了コード0、設定ファイルのハッシュ不変）。ログオン時と同じ`--startup`でMonitorを起動し、ServerがMonitorから起動、`doctor` healthy、Itoguruma 0.3.44への接続成功を確認。3.2.1.0では当日`register_agent`の失敗が15,819回記録されていたが、3.2.2.0では接続エラーなし。実機設定は`activation.enabled=false`のため、メッセージの受信・ACKは実行されず未確認。通知領域に新しい機織り機アイコンが表示されることを利用者が目視で確認。
- 2026.11.24: Itoguruma 0.3.44の登録・リースAPIへ対応（3.2.2.0）。Project Inboxは未登録時だけ`register_project_inbox`で登録し、既存の表示名を保持。無効化ProjectとProject ID規則外のディレクトリは受信対象外。`get_messages`へ受信者IDを渡し、返された`lease_id`で`ack_message`。Hataori自身は`itoguruma.projectId`（既定`hataori`）のInboxを送信元・受信者として使う。Release build警告0・エラー0、Solution Releaseテスト263件合格。Itogurumaは88%（実機受信・ACKは未確認）、全体95%、Phase 1 95%。
- 2026.11.24: 機織り機（正面図）のアプリアイコンをMonitorのexe・ウィンドウ・トレイとMSIの`ARPPRODUCTICON`へ組み込み、commit `b1f220c`として`develop`へ選択commit（未push）。Monitorテスト41件合格、Debugビルド警告0・エラー0、MSIのIcon表登録を確認。HataoriをMoyai／Githubieへ登録。2026.11.24列を追加し、ユーザー単位版3.2.1.0とItoguruma 0.3.44のAPI変更を反映して再採点。同日、Release build警告0・エラー0、Solution Releaseテスト253件（Core 17、Infrastructure 49、CLI 54、Server 92、Monitor 41）全件合格を確認し、テストを100%へ戻した（全体99%→90%、Phase 1 98%→85%）。
- 2026.11.23: Hataori 3.2.1.0をユーザー単位MSIで `E:\Hataori` に導入。旧Windowsサービスを削除し、設定・SQLiteの検証済みバックアップを保持。ログオン起動コマンドの登録と実行、Monitor／Serverの同一ユーザー・同一セッションでの起動、同ユーザーからの制御パイプ、MCP 28ツール、SQLite整合性を確認。Releaseテスト245件、WiXビルド警告0・エラー0。実ログオンと通知領域のアイコン表示・復帰は未確認。Itoguruma 0.3.44への認証は成功するが、メッセージ連携は新しい登録・リースAPIへの対応が必要。

- 2026.11.22: GithubieがHataoriの登録パスをE:\Workspace\Projects\Hataoriへ変更（CR完了）。3.1.23.0の変更をcommit `1308baf`としてGithubie経由で`develop`へpush（`a85af49`を含む）。`**/TestResults/`を.gitignoreへ追加。E:\Hataoriへの移行と実機更新はCodexタスクが進行中。進捗率は据え置き。
- 2026.11.22: Githubie登録パス修正のCR `CR-2026-11-22-hataori-local-root-reparse-point.md`を起票しItogurumaで送信（message ID `3cabdb84ce9843ec88c84a374010203e`）。C:\Hataoriでの実機更新タスクは取消され、E:\Hataoriへの移行と3.1.23.0実機更新はCodexタスク`hataori-live-migration-e-31230-20261122`が担当。進捗率は据え置き。
- 2026.11.22: 3.1.23.0（Monitorトレイ常駐・起動時自動MSI更新・設定画面）をClaude Codeが引き継ぎ検証。Release build警告0・エラー0、Solution Releaseテスト245件（Core 17、Infrastructure 49、CLI 54、Server 92、Monitor 33）合格、WiX MSI `Hataori-3.1.23.0-x64.msi`（SHA-256 `8e6b3123a88e9853ea8854f62a4be2c95abad7df36efafaff0b59f8e871bffde`）生成。更新先設定は実行ファイルへ埋め込み済み。実機Major Upgrade・UAC取消・サービス復帰・更新後再起動は未確認。Githubieが旧登録パスの再解析ポイントを拒否するためcommit・pushは未実施。進捗率は据え置き。
- 2026.11.03: Monitor実機確認の事前読取でHataori ServiceがRunning／Automatic、標準配置のMonitor実行ファイルが存在することを確認。GUI表示・更新・キャンセル操作は未実施で、AGENTS.mdのComputerUse規則に基づく明示許可待ち。実行手順とテスト専用データの条件を`docs/validation/2026-11-03-monitor-live-acceptance.md`に記録。進捗率は据え置き。
- 2026.11.03: Monitor回帰テスト追加後のSolution Releaseテストを完了。Core 17、Infrastructure 49、CLI 54、Server 92、Monitor 5件の計217件が合格。テストカテゴリを88%から100%へ再評価し、全体は98.8%→99%、Phase 1は97.6%→98%。検証記録は`docs/validation/2026-11-03-release-test-attempt.md`。
- 2026.11.03: Monitor回帰テスト追加後のReleaseテストをプロジェクト別に実行。Core 17、Infrastructure 49、Server 92、Monitor 5、CLI 52が合格。CLIの名前付きパイプを使う2件はsandbox内でハングし未確認。全Solution外部実行はworkspace credits不足で自動承認審査が開始できず、集計完了には至らない。記録は`docs/validation/2026-11-03-release-test-attempt.md`。受入軸は据え置き、全体98%・Phase 1 98%。
- 2026.11.01: 実装・自動テスト・受入確認・文書の4軸（各25点）の算定基準を定義し、現行証跡で10カテゴリを再評価。Monitorとテストは受入確認が部分証拠のため各88%、他8カテゴリは100%。全体97.6%→98%、Phase 1 97.6%→98%。P2の算定基準・再計算を完了。
- 2026.11.01: Monitor専用のWindows STA WinFormsテスト5件を追加。Snapshot表示・データ更新、Task／Agent Run状態によるキャンセル可否、確認・拒否・失敗応答の操作を自動検証し、Windows環境で5/5件合格。検証記録は`docs/validation/2026-11-01-monitor-regression.md`。この時点では進捗率算定基準の整理を次作業として残した。
- 2026.11.01: 進捗率の根拠を仕様・テスト・受入記録と照合。Itogurumaは実機でBearer接続、受信後永続化・ACK、Replyと同一idempotency key再送を検証し、Worker／structured-contentの自動テストもある。CLIは各コマンド群の自動テストと実機検証がある。これらに具体的な未完了機能は見つからない一方、MonitorはADR 0010がWinForms表示を含む自動テストを検証対象としているが、専用test projectがなく、後続の実機記録もInstall／Version確認中心。Monitor回帰テストと機能別進捗の算定基準定義をTODOのP2に登録。既存率の元の配点根拠は残っていないため数値を推測で変えず、全体99%・Phase 1 99%およびグラフは据え置き。
- 2026.10.01: Claude Code 2.1.233で`KotodamaSpecGuard`をセッション限定で読み込み、仕様書MarkdownへのWrite後のPostToolUse hook発火、`layer-reviewer`起動、実装混入0件・要確認0件を実機確認。検証用ファイルは削除し、永続設定・既存プロジェクトファイルは変更なし。
- 2026.10.01: `KotodamaSpecGuard`の公開・Hataori側診断実装が完了済みで、残作業はClaude Code実行時のhook発火から`layer-reviewer`起動までの実機確認1件であることを再確認。機能進捗率に変更はなく、更新周期内のため進捗表・グラフは据え置き。
- 2026.09.30: `KotodamaSpecGuard` 0.1.0のprivate GitHub Repositoryへのcommit・push完了を反映。残作業をClaude Code実機hook検証の1件へ整理。
- 2026.09.27: 3.1.22.0をGitHub Releaseとして公開。`develop`から`main`へのPR #18をマージし、`v3.1.22.0`とx64 MSIを公開。残作業を外部プラグインのGitHub公開・Claude Code実機hook検証の2件へ整理。
- 2026.09.26: 3.1.22.0をRelease対象として検証。`doctor`のClaude Codeプラグイン有効化診断、Release build、212テスト、WiX MSI、`C:\Hataori`実機Major Upgrade、Service・CLI・MCP・DB整合性を確認。
- 2026.09.25: `doctor`へ読み取り専用の`claude_plugins`診断を追加。対象プラグインIDとClaude Code設定pathを構成可能にし、Releaseテスト212件と文書リンク65件を検証。
- 2026.09.24: `kotodama-spec-guard` 0.1.0の本体を別リポジトリへ実装した状況を残作業へ反映。
- 2026.09.04: 3.1.21.0の完了範囲と、契約／実装レイヤー混同防止プラグインの将来対応を区別し、TODO.mdと残作業の記載を整合。
- 2026.09.02: VirtualBox Windows 11隔離環境で3.1.21.0の新規Install／Uninstallを検証。製品登録・Service・`bin`・System `Path`削除と`config`・`data`・`logs`保持を確認。
- 2026.09.02: 3.1.21.0をRelease。文書リンク自動検証、64文書、207テスト、MSI、実機`C:\Hataori`稼働を検証。
- 2026.09.02: 3.1.21.0へVersion更新。文書リンク自動検証をMSI化し、64文書、207テスト、`C:\Hataori`実機Major Upgrade、CLI・Service・MCP・DB整合性を検証。
- 2026.09.02: Git管理中Markdownの相対リンク切れとRepository外参照を検出するPowerShell検証とGitHub Actionsを追加。
- 2026.09.02: 3.1.20.0をRelease。`doctor`のService Account差異テスト、207テスト、MSI、実機`C:\Hataori`稼働を検証。
- 2026.09.02: 3.1.20.0へVersion更新。`doctor`のService Account差異テストをMSI化し、207テスト、`C:\Hataori`実機Major Upgrade、CLI・Service・MCP・DB整合性を検証。
- 2026.09.02: `doctor`のService Account差異分岐を内部Runnerへ抽出し、アクセス拒否のSkipped化、通常障害、キャンセル伝播の専用自動テストを追加。
- 2026.09.02: Claude CLIアクセス拒否はCodex sandbox SIDによる診断環境差と確定。実ユーザーではClaude Code 2.1.220起動成功、`doctor` healthyを確認し、未解決項目から除外。
- 2026.09.02: 3.1.19.0時点の実態へ進捗率、Phase 1、グラフ、完了機能、残作業を同期。全体99%、Phase 1 99%。
- 2026.09.02: 3.1.19.0へVersion更新。詳細MetricsをMSI化し、204テスト、`C:\Hataori`実機Major Upgrade、CLI・Service・MCP・DB整合性を検証。
- 2026.09.02: Workspace単位の詳細Metricsを実装。Task／Message／Agent Runの状態件数、成功率、再試行、平均時間、Agent別内訳をCLI／MCPへ追加し、204テストを検証。
- 2026.09.02: 3.1.18.0へVersion更新。203テスト、WiX MSI、`C:\Hataori`実機Major Upgrade、Service・MCP・Agent定義・DB整合性を検証。
- 2026.09.01: 3.1.17.0へVersion更新。Agent定義SQLite永続化をMSI化し、203テスト、`C:\Hataori`実機Major Upgrade、Service・MCP・DB整合性を検証。

- 2026.09.01: 3.1.16.0をRelease。Monitor管理操作、200テスト、MSI、実機`C:\Hataori`稼働を検証。
- 2026.09.01: 3.1.16.0実機環境を`C:\Hataori`へ統一し、Service・Registry・設定・DB・ログ移設を検証。
- 2026.09.01: Monitor管理操作を3.1.16.0へ反映し、200テスト、MSI build、実機Major Upgradeを検証。
- 2026.09.01: 3.1.15.0をRelease。複数Activation root対応をMSI化し、198テスト、実機Major Upgrade、2 root MCP列挙を検証。
- 2026.09.01: 3.1.14.0をRelease。Workspace管理v2をMSI化し、193テスト、実機Major Upgrade、Service・MCP・doctorを検証。
- 2026.09.01: 複数Activation root設定とWorkspace別Itoguruma取り込みを実装し、198テストを検証。
- 2026.09.01: MonitorへTask／Agent Runキャンセル操作を追加し、200テストを検証。
- 2026.09.01: Agent定義をWorkspace単位のSQLiteへ永続化。初回設定移行、CLI／MCP管理、監査履歴、DB定義に基づくActivation laneを実装し、203テストを検証。
- 2026.08.31: Workspace管理v2を実装。Session・Message・Agent RunへWorkspace IDを伝播し、既存SQLite移行、Monitor表示、CLI filter、193テストを検証。
- 2026.08.31: 3.1.13.0をRelease。Workspace単位のTask管理、`list_workspaces`、SQLite移行、Monitor・会話Hook連携を実装し、189テストと実機Major Upgradeを検証。
- 2026.08.31: 3.1.12.0をRelease。MCP `list_projects`、未登録Project候補返却、Task登録前Project選択案内を実装し、179テストと実機Major Upgradeを検証。
- 2026.08.26: 3.1.9.0をRelease。MCP Server Instructionsと`hataori_workflow` Promptを追加し、実機Major UpgradeとMCP配信を検証。
- 2026.08.25: 3.1.8.0をRelease。MCP outputSchema契約修正とActivation既定値のBind時重複修正（新規Install起動クラッシュの原因）を反映。
- 2026.08.18
- 2026.08.16

# Hataori 進捗率履歴

この文書は、Hataoriの機能別進捗率、完了内容、残作業の正本です。

## グラフ

![Hataori進捗グラフ](progress/progress-chart.svg)

## 運用ルール

- 原則3日周期で日付列を追加します。
- 各機能は、実装・自動テスト・実環境確認・利用者文書の充足度から算定します。
- プロジェクト全体は、下表10機能の単純平均を整数四捨五入します。
- Phase 1は、仕様書のCore、Itoguruma、Session / Activation、Task、Monitorの単純平均です。

### 進捗率算定基準（2026.11.01）

各カテゴリを4つの証拠軸で評価し、各軸を同じ25点として扱います。対象範囲はリポジトリの仕様・TODO・機能チェックリストに記載された主要機能です。要求のない品質特性や未記録の将来構想は採点に加えません。

| 証拠軸 | 100点 | 50点 | 0点 |
| :--- | :--- | :--- | :--- |
| 実装・範囲 | 対象カテゴリの主要項目が実装済みで、未完了の主要TODOがない。 | 主要経路はあるが、主要項目が一部未実装。 | 主要機能が未実装、または実装証拠がない。 |
| 自動テスト | 主要な正常系・失敗系を含むテストがあり、対象動作を追跡できる。 | テストはあるが、主要動作または失敗系に未確認部分がある。 | テストがない、または結果を確認できない。 |
| 受入確認 | 主要な実行・運用シナリオの合格証跡がある。 | 一部シナリオのみ、またはテストダブルによる確認に限られる。 | 合格証跡がない、または失敗が未解決。 |
| 利用・運用文書 | 利用者向けまたは運用者向けの必要な手順・制約が文書化されている。 | 文書はあるが、主要手順または制約が不足している。 | 必要な文書がない、または内容を確認できない。 |

カテゴリ率は4軸の平均を整数四捨五入します。総合率は10カテゴリ、Phase 1はCore／Itoguruma／Session・Activation／Task／Monitorの5カテゴリの平均を整数四捨五入します。未確認は完了扱いにせず、受入確認を部分証拠として採点します。

テストカテゴリのみ、実装・範囲軸を「各主要レイヤーのテストプロジェクトがSolutionに登録されている」、自動テスト軸を「主要経路に対応するテストがある」、受入確認軸を「最新のテスト追加後に全テストを一括実行している」、文書軸を「再実行コマンドと結果を記録している」と読み替えます。

## 履歴

### ≪Hataori≫

| 機能 | 2026.08.16 | 2026.08.18 | 2026.08.25 | 2026.08.26 | 2026.08.31 | 2026.09.02 | 2026.09.27 | 2026.09.30 | 2026.11.01 | 2026.11.03 | 2026.11.24 | 2026.11.27 | 2026.12.01 | 2026.12.23 |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| **グループ全体** | **94%** | **96%** | **96%** | **96%** | **97%** | **99%** | **99%** | **99%** | **98%** | **99%** | **96%** | **99%** | **100%** | **100%** |
| Server / Core / SQLite | 88% | 88% | 88% | 88% | 88% | 100% | 100% | 100% | 100% | 100% | 100% | 100% | 100% | 100% |
| Itoguruma連携 | 98% | 98% | 98% | 98% | 98% | 98% | 98% | 98% | 100% | 100% | 100% | 100% | 100% | 100% |
| Session / Activation | 100% | 100% | 100% | 100% | 100% | 100% | 100% | 100% | 100% | 100% | 100% | 100% | 100% | 100% |
| Task管理 | 95% | 95% | 95% | 95% | 97% | 100% | 100% | 100% | 100% | 100% | 100% | 100% | 100% | 100% |
| CLI | 97% | 98% | 98% | 98% | 98% | 99% | 99% | 99% | 100% | 100% | 100% | 100% | 100% | 100% |
| 常駐ホスト（旧Windows Service） | 100% | 100% | 100% | 100% | 100% | 100% | 100% | 100% | 100% | 100% | 75% | 100% | 100% | 100% |
| Monitor | 95% | 95% | 95% | 95% | 96% | 98% | 98% | 98% | 88% | 88% | 88% | 88% | 100% | 100% |
| 運用・復旧 | 97% | 99% | 100% | 100% | 100% | 100% | 100% | 100% | 100% | 100% | 100% | 100% | 100% | 100% |
| 文書・配布 | 75% | 90% | 90% | 90% | 95% | 100% | 100% | 100% | 100% | 100% | 100% | 100% | 100% | 100% |
| テスト | 96% | 96% | 97% | 97% | 99% | 99% | 99% | 99% | 88% | 100% | 100% | 100% | 100% | 100% |

2026.12.23列: 3.2.20.0で起動方式を変え、14:39時点では実際のサインインでの自動起動が未確認のため常駐ホストを88%、全体を99%とした。同日22:33のサインインで自動起動を確認し、常駐ホスト100%、全体100%、Phase 1 100%とした。

2026.11.01以降の列は本基準で算定した値です。それより前の列は当時の算定方法が残っていないため、記録値として維持しており、新基準の値との直接比較には使いません。「常駐ホスト」行は、2026.11.03列まではWindows Service、2026.11.24列からはADR 0024のユーザー単位常駐（Monitorがログオン時に起動し、同じユーザーでServerを起動する方式）を評価しています。

### 2026.12.01列の証拠別採点

2026.11.27列から根拠が変わったMonitorだけを再採点し、他の9カテゴリは据え置いています（いずれも100%）。

| カテゴリ | I | T | A | D | 得点 | 確認した主な証拠 |
| :--- | ---: | ---: | ---: | ---: | ---: | :--- |
| Monitor | 100 | 100 | 100 | 100 | 100% | 2026.11.24列で未確認だった受入項目をすべて実機で確認済み。トレイからの復帰（2026.11.28、ダブルクリック）、実サービス接続での更新とTaskのキャンセル（2026.11.27）、Agent Runのキャンセル（2026.11.28、使い捨てのqueued Run）、更新MSIによる自動更新と再起動（2026.11.30、3.2.10.0→3.2.11.0）。記録は`docs/validation/2026-11-03-monitor-live-acceptance.md`。トレイの状態ランプ（3.2.13.0）を含めMonitorテスト100件合格 |

### 2026.11.24列の証拠別採点

2026.11.03列から根拠が変わった4カテゴリだけを再採点し、他の6カテゴリは2026.11.03列の得点を据え置いています。

| カテゴリ | I | T | A | D | 得点 | 確認した主な証拠 |
| :--- | ---: | ---: | ---: | ---: | ---: | :--- |
| Itoguruma連携 | 100 | 100 | 100 | 100 | 100% | 3.2.2.0で登録・リースAPIへ対応（`McpItogurumaClient`、`ItogurumaConnectionWorker`）。`ItogurumaConnectionWorkerTests`でInbox登録・表示名保持・無効Project除外・lease IDでのACK・lease ID欠落時の拒否を検証。`CONFIG.md`に`projectId`と受信者IDを記載。`E:\Hataori`でItoguruma 0.3.45への接続を確認し、2026.11.25に専用検証Projectで送信・リース・ACK・ACK後0件を実機確認（`ItogurumaLiveLeaseTests`） |
| 常駐ホスト（旧Windows Service） | 100 | 100 | 50 | 100 | 88% | `UserServerProcess`とログオン起動登録を実装済み。2026.11.27に代用Serverプロセスを使う起動・正常停止・再起動・Health確認・強制終了・別インストール除外の自動テスト7件を追加。2026.11.23に`E:\Hataori`で同一ユーザー・同一セッション起動を確認。実際のログオンからの起動は未確認。手順は`docs/installation.md` |
| Monitor | 100 | 100 | 50 | 100 | 88% | トレイ常駐・自動MSI更新・設定画面・アプリアイコンを実装し、Monitorテスト41件合格。3.2.2.0で通知領域の新しいアイコン表示を目視確認済み。トレイからの復帰、実サービス接続での更新・キャンセル操作、更新MSIによる自動更新は未確認 |
| テスト | 100 | 100 | 100 | 100 | 100% | アイコンテスト8件の追加後、2026.11.24にSolution Releaseテスト253件（Core 17、Infrastructure 49、CLI 54、Server 92、Monitor 41）を一括実行し全件合格 |

### 2026.11.03列の証拠別採点

I=実装・範囲、T=自動テスト、A=受入確認、D=利用・運用文書です。各値は前掲基準の0／50／100点で、4軸の平均を四捨五入しています。

| カテゴリ | I | T | A | D | 得点 | 確認した主な証拠 |
| :--- | ---: | ---: | ---: | ---: | ---: | :--- |
| Server / Core / SQLite | 100 | 100 | 100 | 100 | 100% | `tests/Hataori.Core.Tests`、`tests/Hataori.Server.Tests`、3.1.22.0のbuild・test・SQLite integrity記録 |
| Itoguruma連携 | 100 | 100 | 100 | 100 | 100% | `ItogurumaConnectionWorkerTests`、`ItogurumaStructuredContentDeserializerTests`、`2026-08-16-real-machine.md`のBearer受信・永続化ACK・Reply冪等再送 |
| Session / Activation | 100 | 100 | 100 | 100 | 100% | `ConversationSessionTests`、`ActivationManagerTests`、`2026-08-16-real-machine.md`の同一Session resume |
| Task管理 | 100 | 100 | 100 | 100 | 100% | `HataoriTaskTests`、`TaskMcpToolsTests`、Workspace／Task関連Release検証記録 |
| CLI | 100 | 100 | 100 | 100 | 100% | `tests/Hataori.Cli.Tests`、`2026-09-26-installer-3.1.22.0.md`、`COMMANDS.md` |
| Windows Service | 100 | 100 | 100 | 100 | 100% | `WindowsServiceManagerTests`、`WindowsServiceSetupServiceTests`、3.1.21.0／3.1.22.0のService・MSI検証、Installation文書 |
| Monitor | 100 | 100 | 50 | 100 | 88% | `Hataori.Monitor.Tests` 5件合格と`DrawToBitmap`。Service Running／AutomaticとMonitor実行ファイル配置は事前確認済み。画面上の更新・キャンセル受入は未記録 |
| 運用・復旧 | 100 | 100 | 100 | 100 | 100% | `StartupRecoveryServiceTests`、Reply Retryテスト、3.0.4.0のService復旧・`2026-08-16-real-machine.md`のGraceful Shutdown |
| 文書・配布 | 100 | 100 | 100 | 100 | 100% | 利用者文書・Release手順、Documentation Links workflow、3.1.21.0隔離Install／Uninstall、3.1.22.0 MSI検証 |
| テスト | 100 | 100 | 100 | 100 | 100% | Core 17、Infrastructure 49、CLI 54、Server 92、Monitor 5件、計217件がReleaseで合格。詳細は`docs/validation/2026-11-03-release-test-attempt.md` |

受入確認50点は未完了機能の断定ではなく、指定した証跡粒度を満たしていないことを示します。Monitorは実サービス接続での操作が未確認のため88%です。全Solution Releaseテストは217件がすべて合格したため、テストカテゴリは100%です。

## 現在フェーズ

Phase 1（基盤・必須運用機能）: **100%**

算定: Core 100%、Itoguruma 100%、Session / Activation 100%、Task 100%、Monitor 100%の単純平均です。全体は100%（10カテゴリすべて100%）です。最新列（2026.12.01）で、受入確認がすべて合格したMonitorを88%→100%としました。

## 現在の完了状態と残作業

2026.11.24: 機織り機の正面図を描いたアプリアイコン（`assets/icon`）をMonitorのexe・ウィンドウ・トレイとMSIの「アプリ」一覧表示へ組み込み、通知領域での表示を目視確認しました。ユーザー単位版3.2.1.0の変更（`f780acf`）と、Itoguruma 0.3.44の登録・リースAPI対応（3.2.2.0、`5be9a29`）をcommitし、`develop`へpush済みです。2026.11.25時点で`E:\Hataori`は3.2.3.0で稼働し、`doctor` healthy、Itoguruma 0.3.45への接続と受信・ACKを確認済みです。HataoriはMoyaiとGithubieへ登録済みで、2026.11.25からMoyai経由のGit操作が再び使えています（2026.11.24はGithubie 2.2.2.0更新後の固定ハッシュ値不一致のためGithubie経由）。

2026.12.11: `E:\Hataori`は3.2.18.0（ログオフ・シャットダウン時のServerの正常停止を追加）で稼働中（2026.12.10 23:30起動）。GitHub Release `v3.2.18.0`を公開済みです。

2026.12.23: `E:\Hataori`は3.2.20.0（ログオンタスクによる自動起動）で稼働中です。GitHub Releaseの最新は`v3.2.20.0`です。

2027.01.01: `E:\Hataori`は3.2.21.0（一時フォルダーの準備待ち）で稼働中です。GitHub Releaseの最新は`v3.2.21.0`です。残作業はありません。

（2026.12.24 07:10時点の記録）残作業はありません。3.2.20.0は同日、GitHub Release `v3.2.20.0`として公開済みです。

（完了 2026.12.23）3.2.20.0のログオンタスクによる自動起動を、22:33:03の実際のサインインで確認した（22:33:05にタスクがMonitorを、22:33:06にMonitorがServerを起動）。

（完了 2026.12.23、ユーザーご本人の判断）MonitorのWindows Formsツールチップ処理の例外（`KeyNotFoundException`、2026.12.13と12.16に発生）。3.2.19.0で自動ツールチップを無効化し、導入（2026.12.17 17:06）から6日間、再発0件。例外そのものは再現していない。

（完了 2026.12.11、ユーザーご本人の承認）3.2.18.0をGitHub Release `v3.2.18.0`（Release ID `476926590`）として公開。`releases/latest`は`v3.2.18.0`を返し、他の端末のMonitorも起動時に自動更新の対象になる。
（完了 2026.12.10）3.2.18.0の修正の効果を、23:20の実際のWindows再起動で確認した（MonitorがServerを202ミリ秒で正常停止）。

（完了 2026.12.08、ユーザーご本人の承認）3.2.17.0（ファイルログの書き込み失敗後の再開、トレイランプの描き方の統一、ASP.NET Coreの情報ログ抑制を含む）をGitHub Release `v3.2.17.0`（Release ID `473264156`）として公開。`releases/latest`は`v3.2.17.0`を返し、他の端末のMonitorも起動時に自動更新の対象になる。

（完了 2026.12.08、ユーザーご本人の判断）Control Pipeの応答が数秒遅れる不具合。有力な原因は優先度の低いServerのCPU待ち（断定はできない）。3.2.15.0の導入後は起動直後の1件だけで、2026.12.08の末尾2万行（約7時間分）でも遅い要求・エラーは0件。

（完了 2026.12.04、ユーザーご本人の承認）3.2.15.0をGitHub Release `v3.2.15.0`（Release ID `468779118`）として公開。

（完了 2026.12.04）Githubieからの完了連絡（Itoguruma `752cff76c0de4425ae13239db406781f`）は未処理0件で、処理済み。

（完了 2026.12.01、ユーザーご本人の承認）3.2.13.0（トレイの状態ランプとControl Pipe対策を含む）をGitHub Release `v3.2.13.0`（Release ID `464216446`）として公開。`releases/latest`は`v3.2.13.0`を返し、他の端末のMonitorも起動時に自動更新の対象になる。

（完了 2026.12.01、ユーザーご本人の判断で2回分の観察により完了）Control Pipeタイムアウト対策の高負荷時ログ確認。2026.11.30 23:30～23:31の高負荷時（Hataori・Kotodamaの同時ビルド）は、Serverの遅い要求19件（処理時間は平均1.9秒、最大5.6秒）、Monitorは警告のみ（連続失敗は最大2回、いずれも回復）、エラー0件。導入前の22:13には約6秒ごとにエラーを記録していた。エラー記録の抑止は効いているが、遅い要求そのものはPC全体の負荷に左右されて残っている。2回目として、3.2.13.0で2026.12.01 06:26～06:28のCPU使用率が平均82%（瞬間最大100%）の時間帯を確認し、Serverの遅い要求0件、Monitorのエラー0件（04:58の起動以降、遅い要求とMonitorの警告は起動直後の各1件のみ）。
（完了 2026.12.01）トレイアイコンのMCPサーバー状態ランプは3.2.13.0で導入し、緑の丸の表示をユーザーご本人が目視で確認済み。
（完了 2026.11.30）更新MSIによるMonitorの自動更新と更新後の再起動は、Release `461702878`のタグを`v3.2.11.0`へ付け直した後、07:50～07:52に3.2.10.0→3.2.11.0で実機確認済み。
Itoguruma 0.3.45での受信・ACKは2026.11.25に専用検証Projectで実機確認済みです（`ItogurumaLiveLeaseTests`）。

2026.11.24のSolution Releaseテストは263件すべて合格しました。

2026.11.23: 現在の実機はユーザー版3.2.1.0です。Windowsサービスを削除し、`E:\Hataori` の同一ユーザーでMonitorとServerが稼働しています。通知領域のアイコンとログオン後の実画面確認が残っています。Itogurumaへの認証は成功し、メッセージの登録・受信・ACKは0.3.44のAPIへの対応が必要です。

2026.11.22: 3.1.23.0向けにMonitorのタスクトレイ常駐、起動時の自動MSI更新、設定画面を実装しました。設定はユーザー単位の別ファイルへ原子的に保存し、Server設定は変更しません。Releaseビルドは警告0・エラー0、Solution Releaseテスト245件（Monitor 33件を含む）が全件合格し、WiX MSI `Hataori-3.1.23.0-x64.msi`を生成しました。更新MSIの配布元・サイズ・SHA-256、更新用プロセスへの引き継ぎ、単一起動、既存インストール先の保持を実装しています。UAC取消、実際のMajor Upgrade、サービス復帰、更新後のMonitor再起動は未確認です。Githubieが登録パス内の再解析ポイントを拒否したため、commit・pushは未実施です。登録パスは2026.11.22にGithubieがE:\Workspace\Projects\Hataoriへ変更し、3.1.23.0の変更はcommit `1308baf`として`develop`へpush済みです。実機更新（E:\Hataoriへの移行を含む）はCodexが担当しています。以前の進捗率は過去の評価として保持し、新機能の受入完了率には使いません。

2026.11.03時点で、全体99%・Phase 1 98%です。全体はカテゴリ合計988%の平均98.8%、Phase 1は対象5カテゴリ合計488%の平均97.6%を四捨五入しています。Monitorのみ88%で、実サービス接続での画面更新・Task／Agent Runキャンセルが未確認です。他9カテゴリは100%です。Solution Releaseテスト217件（Core 17、Infrastructure 49、CLI 54、Server 92、Monitor 5）は全件合格しました。事前確認ではHataori ServiceがRunning／Automatic、Monitor実行ファイルが標準配置にあることを確認しました。実画面操作および一時テストTask／Agent Runの作成・キャンセルはAGENTS.mdのComputerUse明示許可後に行います。手順と安全条件は`docs/validation/2026-11-03-monitor-live-acceptance.md`に記録しました。旧評価列は当時の根拠がないため変更していません。

3.1.22.0で`doctor`のClaude Codeプラグイン有効化診断を追加しました。Release構成build警告0件・エラー0件、自動テスト212件合格、WiX MSI build成功、`C:\Hataori`へのMajor Upgrade成功、Windows Service Running / Automatic、MCP 28 tools、SQLite integrity `ok`を確認しました。PR #18で`develop`を`main`へ反映し、`v3.1.22.0`のGitHub Releaseとx64 MSIを公開済みです。

3.1.22.0の実機検証では、既存設定を保持したMajor Upgrade後にCLI 3.1.22.0、Service稼働、MCP接続、`doctor` healthyを確認しました。既存設定には新しい`requiredClaudePlugin`がないため、後方互換動作として`claude_plugins`診断は無効です。新規生成設定では`kotodama-spec-guard@katsushoe-private`を診断します。新規Install／Uninstallは3.1.21.0で検証済みのため今回は実施していません。

契約（What）／実装（How）の混同防止プラグイン`kotodama-spec-guard`は、2026.09.24に0.1.0を別リポジトリ`KotodamaSpecGuard`へ実装し、2026.09.28にcommit `0937896`をprivate GitHub Repositoryへpushしました（Nodeテスト6件合格、マニフェスト・hook・agent・skill定義確認済み）。2026.09.25にHataoriの`doctor`へ読み取り専用の`claude_plugins`診断を実装しました。2026.10.01、Claude Code 2.1.233のセッション限定pluginとして検証し、仕様書MarkdownへのWrite後にPostToolUse hookが発火し、`layer-reviewer`が起動して実装混入0件・要確認0件と判定することを確認しました。検証用ファイルは削除し、永続plugin設定や既存プロジェクトファイルは変更していません。プラグイン実装・配布・Hataori有効化診断・実機hook確認は完了です。Hataoriは対象プロジェクトでのプラグイン有効化確認に限定し、対象ディレクトリへの設定自動書き込みは行いません。既存機能の進捗率と過去の検証結果は変更しません。

## 時系列の進捗・検証メモ

以下は各時点の履歴です。「未導入」「未実施」等は記載時点の状態であり、現在状態は直前の「現在の完了状態と残作業」を正本とします。

2026.09.01にMonitor管理操作を実装しました。Task一覧とAgent Run一覧でキャンセル可能な状態だけ操作を有効化し、確認後にControl Pipe経由でServerの既存ユースケースを実行します。操作後はスナップショットを再取得します。Release構成buildは警告0件・エラー0件、自動テスト200件が合格しました。

2026.09.01に複数Activation root対応を3.1.15.0としてリリースしました。Release構成buildは警告0件・エラー0件、自動テスト198件合格、WiX MSI buildは警告0件・エラー0件でした。3.1.14.0から`F:\Hataori`への実機Major Upgradeは終了コード0で成功しました。一時的な`default`・`validation`の2 root設定で`list_workspaces`が両Workspaceと各Projectを返し、`list_projects`が第2 rootの`labproject`を返すことを確認後、設定とServiceを元の正常状態へ復元しました。検証記録は`docs/validation/2026-09-01-installer-3.1.15.0.md`です。

2026.09.01に`activation.workspaces`による複数Projects root構成を実装しました。従来の`workspaceId`／`workingDirectory`は単一root設定として後方互換を維持します。Workspace ID、root path、Project IDの重複を起動時に拒否し、Itoguruma受信Messageへrootに対応するWorkspace IDを保存します。Release構成buildは警告0件・エラー0件、自動テスト198件が合格しました。

2026.09.01にWorkspace管理v2を3.1.14.0としてリリースしました。Release構成buildは警告0件・エラー0件、自動テスト193件合格、WiX MSI buildは警告0件・エラー0件でした。3.1.13.0から`F:\Hataori`への実機Major Upgradeは終了コード0で成功し、CLI 3.1.14.0、Windows Service Running / Automatic、MCP接続24ツール、`doctor` healthyを確認しました。検証記録は`docs/validation/2026-09-01-installer-3.1.14.0.md`です。

2026.08.31に3.1.13.0をリリースしました。Workspace ID、Workspace単位のTask登録・一覧・競合検索、MCP `list_workspaces`、既存SQLite Taskの`default` Workspace移行、Monitor Task・会話Hook連携を追加しました。Release構成buildは警告0件・エラー0件、自動テスト189件合格、MSI buildと実機Major Upgradeは成功し、CLI 3.1.13.0、Windows Service Running / Automatic、MCP 24ツールを確認済みです。実機設定へ`activation.workspaceId=default`と`activation.workingDirectory=F:\Workspace\Projects`を反映し、`list_workspaces`で27 Project、`list_projects`で`hataori`候補を確認しました。検証記録は`docs/validation/2026-08-31-installer-3.1.13.0.md`です。3.1.13.0のRelease時点では、Session・Message・Agent RunへのWorkspace ID伝播は未実装でした。

同日、Workspace管理v2としてSession・Message・Agent RunへWorkspace IDを伝播しました。既存Session tableは複合主キーを含む新tableへtransaction内で移行し、既存Message・Agent Runは`default`へ移行します。同一Conversation IDを異なるWorkspaceで独立保持でき、ActivationのMutexもWorkspace単位で分離します。Agent Run、Conversation、QueueのCLI一覧・取得は`--workspace` filterへ対応し、自動テスト193件が合格しました。複数Activation rootを同時構成する設定モデルは未導入です。

2026.08.31に3.1.12.0をリリースしました。登録済みProject IDを検索するMCP `list_projects`、未登録Project指定時の候補返却、Server Instructions・MCP Prompt・会話HookによるTask登録前Project選択案内を追加しました。Release構成buildは警告0件・エラー0件、自動テスト179件合格、MSI buildと3.1.11.0からの実機Major Upgradeは成功し、Codex／Claude CodeのMCP互換性と20ツール配信を確認済みです。検証記録は`docs/validation/2026-08-30-installer-3.1.12.0.md`です。

当時は設定・コマンド・運用文書の拡充を主要な残量としていました。GitHubと利用者向けREADME、MSIインストールガイド、英語・日本語MCPセットアップは整備済みです。Windows Serviceは標準`bin/config/logs/data`構成、SYSTEM・Administrators限定認証設定、x64 MSIのInstall・Major Upgrade・Uninstall保持、Automatic起動、Running、Itoguruma接続を実機確認済みです。Monitorはデータ入り表示、手動更新、異常時の案内・ログ、Itoguruma MCPの実接続状態表示を確認済みです。Codex CLI 0.147.0とClaude Code 2.1.220はstart・resume・Reply・ACKを実機確認し、自動テスト125件、Server、MCP、Hook、Graceful Shutdown、起動異常時の安全停止は確認済みです。

2026.08.17に3.0.3.0（MCP読み取り専用ツール`get_version`追加、`tool_count` 11→12）をWiX MSIでMajor Upgrade実機検証済みです（`docs/validation/2026-08-17-installer-3.0.3.0.md`）。同検証でUninstall実機検証のみ本番環境保護のため未実施のまま残っています。2026.08.18に`hataori doctor`の`server`チェックがSYSTEM以外の実行では原理的に必ず失敗する誤検知を修正し（`Skipped`判定を追加、commit `044f69a`）、ビルド・自動テスト125件・実機確認で反映を確認しました。専用の自動テストは未追加のため、運用・復旧の進捗は満点にしていません。

同日、`DOCUMENTS.md`が2026.08.16のまま更新されておらず`COMMANDS.md`／`CONFIG.md`／`PACKAGES.md`／`SECURITY.md`／`README.ja.md`（いずれも2026.08.17追加）を記載していなかった不一致を修正しました。あわせて`PACKAGES.ja.md`／`SECURITY.ja.md`を新規作成し、実際には手順化されていなかったRelease公開手順を`RELEASE.md`／`RELEASE.ja.md`として文書化しました（既存のtag・`gh release create`運用を明文化）。文書・配布は75%→90%とし、残りはドキュメント間リンクの自動整合チェックが手動レビュー頼みである点とUninstall実機検証未実施を反映しています。

同日、Phase 2（全仕様書143節）から3項目を実装しました。Agent Run cancel（`agent_run_cancel` MCP tool、`hataori agent cancel` CLI、Control Pipe経由。実装時に`agent cancel`が不要な`--database`を要求していた不具合をテストのdeadlockから検出し修正）、Task conflict detection（`task_find_conflicts` MCP tool、CJK bigram＋汎用語stopwordによる簡易キーワード一致）、Dynamic Permission Approval（通知専用v1。原設計の一時停止・再開は現行アーキテクチャ上不可能と判断し、PreToolUseのdeny時にItogurumaへ事後通知するのみに縮小、`docs/adr/0014-dynamic-approval-notify-only.md`参照）。自動テストは125件→133件。CLIを97%→98%としました。実機での動作確認は未実施です。

2026.08.19に3.0.4.0をリリースしました（`docs/validation/2026-08-19-installer-3.0.4.0.md`）。実機（`F:\Hataori`→`C:\Hataori`への移設先）でMSI Install直後のService自動起動未実施を発見し、`installer/Package.wxs`へ`ServiceControl Start="install"`を追加。その過程で、Hataori ServerがItoguruma未連携（`hataori.service.json`未作成）だとWindows Serviceとして起動できない実バグを発見・修正しました（`ItogurumaConnectionWorker`のdegraded運用という設計意図と矛盾していた、`docs/adr/0015`）。あわせて`hataori doctor`の`itoguruma`チェックがCLI実行アカウントの環境変数を見てしまい、稼働中Serviceの実際の接続状態と食い違う場合がある不具合も修正（Control Pipeの`monitor`応答から実際の状態を取得するよう変更）。自動テストは133件→134件。実機でMajor Upgrade（3.0.3.0→3.0.4.0）、Service自動起動、`hataori.service.json`欠落状態からの新規起動、`service setup`による復旧まで確認済みです。運用・復旧を98%→99%としました。

# 実装機能一覧（チェックリスト）

## 完了済み

- [x] Server基盤、Control Pipe、MCP Server
- [x] SQLite Task・Session・Message Queue・Agent Run永続化
- [x] Workspace単位のAgent定義・監査履歴SQLite永続化
- [x] Workspace単位の詳細運用Metrics（CLI／MCP）
- [x] Task lifecycleとMCP Tools
- [x] Itoguruma受信、Queue、Reply、永続Reply Retry
- [x] Codex / Claude Codeのstart・resume Driver
- [x] Conversation Mutex、Activation Manager、並列lane
- [x] Server・Service・Task・Agent・Conversation・Queue・Config・DB・診断CLI
- [x] 構造化ファイルログと`logs` CLI
- [x] Monitorアプリ、Control Pipeスナップショット、Task／Agent Runキャンセル、`monitor` CLI
- [x] Monitor WinForms回帰テスト（表示・描画・更新・Task／Agent Runキャンセル、5件）
- [x] DB Maintenance、Retention purge、VACUUM、stale Task expiry
- [x] Codex／Claude Code Lifecycle Hookランナーとdoctor診断
- [x] 異常終了時のRun・Session・Message起動復旧
- [x] Itoguruma認証トークンの非表示セットアップCLI
- [x] 標準ディレクトリ構成とx64 MSIのInstall・Upgrade・Uninstall
- [x] MCP `get_version`ツール追加とMSI Major Upgrade実機検証（3.0.3.0、2026-08-17）
- [x] `hataori doctor`の`server`チェック誤検知修正（非SYSTEM実行時はSkipped扱い、2026-08-18）
- [x] Agent Run cancel（`agent_run_cancel` MCP tool、`hataori agent cancel` CLI、2026-08-18）
- [x] Task conflict detection（`task_find_conflicts` MCP tool、2026-08-18）
- [x] Dynamic Permission Approval 通知専用v1（`docs/adr/0014`、2026-08-18）
- [x] MSI Install直後のService自動起動（`ServiceControl Start="install"`、2026-08-19）
- [x] Itoguruma未連携でもHataori Serverが起動できる修正（`docs/adr/0015`、2026-08-19）
- [x] `hataori doctor`の`itoguruma`チェックがライブなServer状態を参照するよう修正（2026-08-19）
- [x] 3.0.4.0 MSI Major Upgrade実機検証（2026-08-19）
- [x] 3.1.21.0 MSI新規Install／Uninstall隔離実機検証（VirtualBox Windows 11、2026-09-02）
- [x] MCP Server Instructionsと`hataori_workflow` Prompt（3.1.9.0、2026-08-26）
- [x] MCP `list_projects`、未登録Project候補返却、Task登録前Project選択案内（3.1.12.0、2026-08-31）
- [x] Workspace単位のTask管理、MCP `list_workspaces`、SQLite移行、Monitor・会話Hook連携（3.1.13.0、2026-08-31）
- [x] Workspace管理v2（Session・Message・Agent Run、SQLite移行、Monitor、CLI filter、2026-08-31）
- [x] 自動テスト212件（2026-09-26 Release検証時点）
- [x] Monitor WinForms回帰テスト5件（2026-11-01）
- [x] アプリアイコン（機織り機）のMonitor exe・ウィンドウ・トレイ・MSI表示への組み込み（2026-11-24、commit `b1f220c`）

## 部分実装

- [x] Windows Service実機検証
- [x] Monitor実機表示検証
- [x] GitHub・利用者向けREADME
- [x] Codex／Claude Code向けMCPセットアップ（英語・日本語）
- [x] 設定、コマンド、パッケージ、セキュリティ文書（英語・日本語）
- [x] Release作成・公開手順の文書化（`RELEASE.md`／`RELEASE.ja.md`）
