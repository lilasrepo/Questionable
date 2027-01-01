# Questionable（繁中服移植版）

盡可能自動完成任務：自動走到任務地點，並完成過程中的步驟。並不是每個任務都支援。

這是 [PunishXIV/Questionable](https://github.com/PunishXIV/Questionable) 的非官方移植版，供繁體中文版 FFXIV 使用。所有插件的安裝方式和說明請看[插件總覽](https://github.com/lilasrepo/DalamudPlugins#readme)。

## 功能

- 自動接任務、移動、交任務
- 可設定優先任務清單
- 自動完成狙擊任務
- 搭配其他插件時，可處理戰鬥、製作、採集、老主顧交易和副本

## 搭配的插件

| 插件 | 用途 | 必要 |
|---|---|---|
| [MappingTheRealm](https://github.com/lilasrepo/MappingTheRealm) | 自動移動，取代以前的 vnavmesh | 是 |
| [TextAdvance](https://github.com/lilasrepo/TextAdvance) | 自動推進對話與接交任務 | 是 |
| [Boss Mod](https://github.com/lilasrepo/ffxiv_bossmod) | 戰鬥與首領機制 | 是 |
| [Wrath Combo](https://github.com/lilasrepo/WrathCombo) | 戰鬥時改用它的技能循環 | 否 |
| [AutoDuty](https://github.com/lilasrepo/AutoDuty) | 任務需要的副本 | 否 |
| [Artisan](https://github.com/lilasrepo/Artisan) | 需要製作的任務 | 否 |
| [Gather & Chill](https://github.com/lilasrepo/Gather-Chill) | 需要採集的任務 | 否 |
| [Satisfier](https://github.com/lilasrepo/ffxiv_satisfy) | 老主顧交易 | 否 |
| [Lifestream](https://github.com/lilasrepo/Lifestream) | 完成後回家、切換角色 | 否 |
| [AutoRetainer](https://github.com/lilasrepo/AutoRetainer) | 多個角色輪流解任務 | 否 |
| [Stylist](https://github.com/lilasrepo/Stylist) | 自動換上更好的裝備 | 否 |
| [NotificationMaster](https://github.com/lilasrepo/NotificationMaster) | 在遊戲外顯示通知 | 否 |

## 安裝

1. 在遊戲內輸入 `/xlsettings`，切到「實驗性功能」分頁。
2. 在「自訂插件存放庫」貼上下面的網址，按 **+**，再儲存。

   ```
   https://raw.githubusercontent.com/lilasrepo/DalamudPlugins/main/pluginmaster.json
   ```

3. 輸入 `/xlplugins`，搜尋 **Questionable** 並安裝。

## 使用方式

先裝好需要搭配的插件，再輸入 `/qst` 開啟視窗並按下開始。

| 指令 | 說明 |
|---|---|
| `/qst` | 開啟任務視窗 |
| `/qst config` | 開啟設定 |
| `/qst start` | 開始 |
| `/qst stop` | 停止 |
| `/qst which` | 列出目前選取的 NPC 可接的任務 |
| `/qst zone` | 列出目前區域可接的任務 |
| `/qst dailies` | 完成日誌中勾選的友好部族每日任務 |
| `/qst deliveries` | 用 Satisfier 完成本週的老主顧交易 |
| `/qst help` | 顯示指令說明 |

## 繁中版差異

- 釣魚任務和自動購買任務物品需要的插件沒有繁中版，這些步驟要自己完成。

## 問題回報

請到 [DalamudPlugins 的 Issues](https://github.com/lilasrepo/DalamudPlugins/issues) 回報，**不要回報給原作者**。

## 原作者與授權

- 原作者：liza、qstxiv 與眾多貢獻者
- 原始 repo：[PunishXIV/Questionable](https://github.com/PunishXIV/Questionable)
- 授權依原始 repo 為準，著作權屬於原作者。
- 使用第三方插件可能違反遊戲規範，請自行評估並承擔風險。

---

**English**: Unofficial port of [PunishXIV/Questionable](https://github.com/PunishXIV/Questionable) for the Traditional Chinese FFXIV client. All original work belongs to its authors. Please report problems with this port [here](https://github.com/lilasrepo/DalamudPlugins/issues), not to the original authors.
