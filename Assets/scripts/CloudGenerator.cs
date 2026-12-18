using UnityEngine;

// 雲朵產生器：掛在空物件 CloudGenerator 上。
// 遊戲開始時用 cloud Prefab 隨機產生一層一層的雲（每次玩都不一樣），
// 最上面那朵雲會自動插上終點旗。
//  - 第一朵雲固定在玩家腳下，一開始一定站得住
//  - 每朵雲往上 minStepY ~ maxStepY，左右最多偏移 maxShiftX，保證跳得上去
//  - 雲不會超出畫面左右邊緣
public class CloudGenerator : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject cloudPrefab;      // Assets/Prefabs 裡的 cloud
    public Transform flag;              // 場景裡的終點旗（會被移到最上面的雲上）

    [Header("數量與位置")]
    public int cloudCount = 10;         // 雲的數量（含第一朵）
    public Vector2 firstCloudPos = new Vector2(0f, -4f);
    public float minStepY = 1.6f;       // 每朵雲往上的高度差（最小）
    public float maxStepY = 2.3f;       // 每朵雲往上的高度差（最大，跳躍約 3，不要超過 2.6）
    public float maxShiftX = 2.0f;      // 和上一朵雲左右最多差多少
    public float minShiftX = 0.4f;      // 和上一朵雲左右至少差多少（不會疊在正上方）

    [Header("旗子")]
    public float flagOffsetY = 1.25f;   // 旗子中心在雲朵中心上方多少（備用素材 1.3、Kenney 素材 1.25）
    public float flagOffsetX = -0.4f;

    [Header("隨機")]
    [Tooltip("0 = 每次玩都不一樣；填其他數字 = 每次都產生同一個關卡（方便截圖）")]
    public int seed = 0;

    void Awake()
    {
        if (cloudPrefab == null)
        {
            Debug.LogWarning("CloudGenerator：請把 cloud Prefab 拖到 Cloud Prefab 欄位");
            return;
        }
        if (seed != 0) Random.InitState(seed);

        // 雲朵中心可以放的左右範圍：畫面寬度的一半 - 雲的一半寬
        float halfCloud = CloudHalfWidth();
        float halfScreen = HalfScreenWidth();
        float limitX = Mathf.Max(0f, halfScreen - halfCloud);

        Vector2 pos = firstCloudPos;
        Transform last = null;
        for (int i = 0; i < cloudCount; i++)
        {
            if (i > 0)
            {
                pos.y += Random.Range(minStepY, maxStepY);
                pos.x = NextX(pos.x, limitX);
            }
            GameObject c = Instantiate(cloudPrefab, new Vector3(pos.x, pos.y, 0f), Quaternion.identity, transform);
            c.name = "cloud" + (i + 1);
            last = c.transform;
        }

        // 終點旗插在最上面那朵雲上
        if (flag != null && last != null)
        {
            float fx = Mathf.Clamp(last.position.x + flagOffsetX, -halfScreen + 0.5f, halfScreen - 0.5f);
            flag.position = new Vector3(fx, last.position.y + flagOffsetY, flag.position.z);
        }
    }

    // 下一朵雲的 x：往左或往右偏移 minShiftX ~ maxShiftX，超出畫面就換另一邊
    float NextX(float prevX, float limitX)
    {
        float shift = Random.Range(minShiftX, maxShiftX);
        float dir = Random.value < 0.5f ? -1f : 1f;
        float x = prevX + dir * shift;
        if (x > limitX || x < -limitX) x = prevX - dir * shift;   // 換方向
        return Mathf.Clamp(x, -limitX, limitX);
    }

    float CloudHalfWidth()
    {
        var sr = cloudPrefab.GetComponentInChildren<SpriteRenderer>();
        if (sr == null || sr.sprite == null) return 1.2f;
        return sr.sprite.bounds.extents.x * Mathf.Abs(cloudPrefab.transform.localScale.x);
    }

    float HalfScreenWidth()
    {
        Camera cam = Camera.main;
        if (cam == null || !cam.orthographic) return 2.8f;
        return cam.orthographicSize * cam.aspect;
    }
}
