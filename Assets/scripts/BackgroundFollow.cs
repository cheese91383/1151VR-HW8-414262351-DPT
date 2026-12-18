using UnityEngine;

// 跟著相機的漸層背景：掛在 sky（漸層天空圖）上。
//  - 每一幀移到相機正後方，並自動縮放到剛好蓋滿整個畫面 → 同一個畫面裡就看得到上深下淺的漸層
//  - 依玩家爬的高度改變顏色：起點是原色，越接近終點旗越偏深藍
// 遠方的雲（clouds_far）是另一張圖，放在世界座標不動，往上爬時會往下捲，有移動的感覺。
[DefaultExecutionOrder(100)]   // 在 CameraController 之後才跟上，畫面不會抖
[RequireComponent(typeof(SpriteRenderer))]
public class BackgroundFollow : MonoBehaviour
{
    public Camera cam;                  // 沒拖就用 Main Camera
    public Transform player;            // 沒拖就自動找 PlayerController
    public Transform goal;              // 沒拖就自動找名字叫 flag 的物件

    [Header("高度變色")]
    public Color bottomTint = Color.white;                       // 起點的顏色（白色 = 原圖顏色）
    public Color topTint = new Color(0.62f, 0.68f, 1f, 1f);      // 終點的顏色（偏深藍）
    public float bottomY = -4f;                                  // 從這個高度開始變色
    public float topY = 18f;                                     // 有 goal 時會改用旗子的高度

    SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        if (cam == null) cam = Camera.main;
        if (player == null)
        {
            var p = FindAnyObjectByType<PlayerController>();
            if (p != null) player = p.transform;
        }
        if (goal == null)
        {
            var g = GameObject.Find("flag");
            if (g != null) goal = g.transform;
        }
        if (goal != null) topY = goal.position.y;   // CloudGenerator 在 Awake 已經把旗子放好了
    }

    void LateUpdate()
    {
        if (cam == null || sr.sprite == null) return;

        // 1. 跟著相機（z 保持在相機前方，背景在最後面）
        Vector3 c = cam.transform.position;
        transform.position = new Vector3(c.x, c.y, 0f);

        // 2. 縮放到蓋滿畫面（多 2% 避免邊緣露出）
        float h = cam.orthographicSize * 2f;
        float w = h * cam.aspect;
        Vector3 size = sr.sprite.bounds.size;
        transform.localScale = new Vector3(w / size.x * 1.02f, h / size.y * 1.02f, 1f);

        // 3. 依高度變色
        float y = player != null ? player.position.y : c.y;
        float t = Mathf.InverseLerp(bottomY, topY, y);
        sr.color = Color.Lerp(bottomTint, topTint, t);
    }
}
