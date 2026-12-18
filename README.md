# 1151VR-HW8-414262351-DPT

- YouTube : <請貼上YouTube連結>
- GitHub : <https://github.com/cheese91383/1151VR-HW8-414262351-DPT>

## 專案截圖

### 遊戲畫面：角色在雲上往上跳

![遊戲畫面](images/screenshot1.png)

### 角色的 Physics 設定（Rigidbody 2D、Circle Collider 2D、Animator）

![角色 Inspector](images/screenshot2.png)
![角色 Inspector 2](images/screenshot3.png)

### 走路動畫（cat_walk1 ~ cat_walk3）

![走路動畫](images/screenshot4.png)

### 過關畫面 ClearScene

![過關畫面](images/screenshot5.png)

## 成品功能

- 以 Physics 2D 製作的雲朵跳躍小遊戲：角色從最下面的雲一路往上跳，碰到終點旗就過關。
- 素材：角色、旗子、雲朵、背景使用 Kenney Pixel Platformer（CC0）像素素材，組成 `cat_walk1~3`、`flag`、`cloud`、`sky`、`clouds_far`、`clear_text`。
- 角色用 ← / → 左右移動、Space 跳躍，都是用 Rigidbody2D 的 `AddForce`；只有站在雲上才能跳，不能在空中連跳。
- 角色依左右方向翻轉（`localScale.x = ±1`）。
- 走路動畫：用 cat_walk1 ~ cat_walk3 做成 walk 動畫，Animator Controller 讓角色移動時播放，走越快播越快，站著不動時停住。
- 雲朵做成 Prefab（Box Collider 2D + Kinematic Rigidbody 2D + Platform Effector 2D），玩家可以踩住並跳起，從下面往上跳可以穿過雲。
- 雲朵由 CloudGenerator 在遊戲開始時隨機產生 10 朵，每次玩關卡都不一樣，高度差和左右距離都控制在跳得到的範圍；終點旗自動插在最上面的雲上。
- 相機的 y 座標跟著玩家上升（直接同步位置，沒有平滑）。
- 背景分兩層：漸層天空跟著相機（越往上顏色越深），遠方的雲固定在世界裡，往上爬時會往下捲。
- 終點旗設定成 Trigger，玩家碰到後自動切換到過關畫面 ClearScene；在過關畫面按一下滑鼠回到遊戲場景。
- 從雲上掉下去（y < -10）會自動重新開始。

## 操作方式

| 操作 | 功能 |
|---|---|
| ← / → | 左右移動 |
| Space | 跳躍 |
| 過關畫面點一下滑鼠 | 回到遊戲場景 |

## 製作流程

### 1. 遊戲設計

| 步驟 | 內容 |
|---|---|
| 列出物件 | 角色、雲朵（平台）、終點旗、背景、過關畫面 |
| 物理設定 | 角色 Rigidbody 2D（Gravity Scale 3）+ Circle Collider 2D；雲朵 Box Collider 2D + Rigidbody 2D（Kinematic）；旗子 Box Collider 2D（Is Trigger） |
| 控制器腳本 | PlayerController：移動、跳躍、翻轉、動畫速度、碰到旗子切換場景 |
| 相機腳本 | CameraController：相機 y 跟著玩家 |
| 產生器腳本 | CloudGenerator：用 cloud Prefab 隨機產生雲朵 |
| 過關畫面 | ClearScene + ClearDirector：點一下回到遊戲 |

### 2. 建立專案與場景

- Unity 6 建立 2D 專案（Universal 2D），遊戲場景 `Assets/Scenes/SampleScene`、過關畫面 `Assets/Scenes/ClearScene`，兩個都加進 Build Profiles 的 Scene List（SampleScene 是第 0 個）。
- Game 視窗 1080 × 1920 直式，相機 Orthographic Size 5。
- 像素圖的匯入設定：Sprite Mode = Single、Filter Mode = Point (no filter)、Pixels Per Unit 100。
- 背景：sky（漸層天空，Order in Layer -20，跟著相機）+ clouds_far（遠方的雲，Order in Layer -10）。

### 3. Physics 設定

| 物件 | 元件 | 設定 |
|---|---|---|
| cat_0（角色，Tag = Player） | Rigidbody 2D | Dynamic、**Gravity Scale 3**、Freeze Rotation Z |
| cat_0 | Circle Collider 2D | Radius 0.45、Offset (0, -0.02) |
| cat_0 | Animator | Controller = cat_0（預設狀態 walk） |
| cloud_0（Prefab） | Box Collider 2D | Size (2.8, 0.4)、Offset (0, 0.1)、Used By Effector |
| cloud_0 | Rigidbody 2D | **Kinematic**（不受重力，可以讓角色踩） |
| cloud_0 | Platform Effector 2D | Use One Way（從下面可以穿過去） |
| flag_0（Tag = Finish） | Box Collider 2D | **Is Trigger** |

### 4. 走路動畫

- 選角色，Window > Animation > Animation 按 Create 建立 `walk.anim`，Unity 自動加上 Animator 並建立 Animator Controller `cat_0`。
- 把 cat_walk1、cat_walk2、cat_walk3 拖進時間軸（0、0.15、0.3 秒），勾選 Loop Time，walk 是 Animator 的預設狀態。
- PlayerController 依左右速度設定 `animator.speed`：站在雲上時 speed = 速度 / 2（不動就停住），在空中 speed = 1。

### 5. 腳本

放在 `Assets/scripts`：

| 腳本 | 掛在 | 功能 |
|---|---|---|
| `PlayerController.cs` | cat_0 | Space 跳躍、← / → 移動（AddForce）、localScale.x 翻轉、動畫速度、碰到旗子切換到 ClearScene、掉下去重來 |
| `CameraController.cs` | Main Camera | 相機 y 座標同步玩家 |
| `CloudGenerator.cs` | CloudGenerator | 遊戲開始時隨機產生雲朵，把終點旗放到最上面的雲上 |
| `BackgroundFollow.cs` | sky_0 | 天空跟著相機並蓋滿畫面，依玩家高度變色 |
| `ClearDirector.cs` | ClearScene 的 Clear Director | 點一下滑鼠回到遊戲場景 |
| `GameInput.cs` | （不用掛） | 同時支援舊版 Input Manager 與新版 Input System |

| 功能 | 做法 |
|---|---|
| 跳躍 | 在 `Update` 讀取 Space（按下的那一幀），站在雲上時記下「要跳」，在 `FixedUpdate` 裡 `rigid2D.AddForce(transform.up * jumpForce)`，jumpForce = 600。 |
| 只能在雲上跳 | `OnCollisionStay2D` 檢查碰撞接觸點的法線，`normal.y > 0.5` 代表踩在東西的上面，才可以跳。 |
| 左右移動 | `key` 是 -1 / 0 / 1，速度還沒超過 maxWalkSpeed（2）才 `AddForce(Vector2.right * key * walkForce)`，walkForce = 30，所以會慢慢加速、不會無限變快。 |
| 翻轉 | `key != 0` 時把 `localScale.x` 設成 `±1`（保留原本大小），圖片就會面向移動方向。 |
| 隨機產生雲朵 | `Awake` 裡用迴圈 `Instantiate(cloudPrefab, 位置, Quaternion.identity)`：每朵往上 `Random.Range(1.6, 2.3)`、左右錯開 `Random.Range(0.4, 2.0)`（往左或往右隨機，超出畫面就換邊），角色一次跳約 3 高，保證每朵都跳得上去。左右範圍用 `orthographicSize * aspect` 算出畫面寬度，不會超出畫面。 |
| 相機跟隨 | `LateUpdate` 裡 `transform.position = new Vector3(transform.position.x, player.position.y, transform.position.z)`，只改 y。 |
| 背景跟隨 | `LateUpdate` 把 sky 移到相機位置，依 `orthographicSize` 和 `aspect` 縮放到蓋滿畫面，再用 `Color.Lerp` 依玩家高度變色。 |
| 碰到旗子 | 旗子的 Collider 勾 Is Trigger，角色碰到時 `OnTriggerEnter2D` 被呼叫，確認 Tag 是 Finish 後 `SceneManager.LoadScene("ClearScene")`。 |
| 回到遊戲 | ClearDirector 每幀檢查滑鼠左鍵，按下時 `SceneManager.LoadScene` 回到遊戲場景（找不到場景名稱時載入 Build 清單第 0 個）。 |
| 掉下去重來 | `transform.position.y < -10` 時重新載入目前的場景。 |

## 素材來源

- [Kenney Pixel Platformer](https://kenney.nl/assets/pixel-platformer)（CC0）：角色、雲朵、旗子、背景。
- [Kenney Fonts](https://kenney.nl/assets/kenney-fonts)（CC0）：過關畫面的 Kenney Pixel 字型。
