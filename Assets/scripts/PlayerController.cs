using UnityEngine;
using UnityEngine.SceneManagement;

// 貓咪（玩家）控制器：掛在 cat 上。
// 需要的元件：Rigidbody2D（Gravity Scale 3、Freeze Rotation Z）、Circle Collider 2D、Animator（Walk 動畫）。
//  - Space：跳躍（AddForce，只有站在雲上才能跳）
//  - ← / →：左右移動（AddForce，速度到 maxWalkSpeed 就不再加力）
//  - 依移動方向翻轉圖片（localScale.x = ±1）
//  - 走路時播放 Walk 動畫，跑越快播越快；站著不動時動畫停住
//  - 碰到終點旗（Is Trigger）→ 切換到 ClearScene
//  - 掉到畫面下方太遠 → 重新開始 GameScene
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("移動")]
    public float jumpForce = 680f;      // 跳躍的力（教材數值）
    public float walkForce = 30f;       // 左右移動的力
    public float maxWalkSpeed = 2f;     // 左右最大速度

    [Header("圖片方向")]
    [Tooltip("貓咪圖片原本是面向右邊就勾選；原圖面向左邊就取消")]
    public bool spriteFacesRight = true;

    [Header("場景")]
    public string clearSceneName = "ClearScene";
    public float fallLimitY = -10f;     // 掉到這個高度以下就重新開始

    Rigidbody2D rigid2D;
    Animator animator;

    int key;                 // -1 左、0 不動、1 右（Update 讀鍵盤，FixedUpdate 施力）
    bool jumpRequested;      // 這一幀按了 Space
    bool grounded;           // 腳下有雲（由碰撞的接觸點判斷）
    bool cleared;            // 已經碰到旗子，避免重複切換場景

    void Start()
    {
        rigid2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        rigid2D.freezeRotation = true;   // 貓咪不要被撞得翻轉
    }

    void Update()
    {
        // 1. 讀取輸入（GetKeyDown 只能在 Update 裡讀，物理施力放到 FixedUpdate）
        key = GameInput.MoveX();
        if (GameInput.JumpPressed() && grounded) jumpRequested = true;

        // 2. 依左右方向翻轉（localScale.x = ±1，保留原本的大小）
        if (key != 0)
        {
            Vector3 s = transform.localScale;
            float dir = spriteFacesRight ? key : -key;
            s.x = Mathf.Abs(s.x) * dir;
            transform.localScale = s;
        }

        // 3. 動畫：在雲上走路時依速度播放，站著不動就停住；在空中照常播放
        if (animator != null)
        {
            float speedx = Mathf.Abs(rigid2D.linearVelocity.x);
            animator.speed = grounded ? speedx / 2.0f : 1.0f;
        }

        // 4. 掉出畫面太遠就重新開始
        if (transform.position.y < fallLimitY)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    void FixedUpdate()
    {
        // 跳躍：往上 AddForce
        if (jumpRequested)
        {
            jumpRequested = false;
            Vector2 v = rigid2D.linearVelocity;
            v.y = 0f;                                  // 每次跳的高度都一樣
            rigid2D.linearVelocity = v;
            rigid2D.AddForce(transform.up * jumpForce);
            grounded = false;
        }

        // 左右移動：速度還沒到上限才加力
        float speedx = Mathf.Abs(rigid2D.linearVelocity.x);
        if (speedx < maxWalkSpeed)
        {
            rigid2D.AddForce(Vector2.right * key * walkForce);
        }

        // 每個物理步驟先當作沒踩著東西，OnCollisionStay2D 會再設回 true
        grounded = false;
    }

    // 碰撞中：接觸點的法線朝上 = 站在雲的上面
    void OnCollisionStay2D(Collision2D collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                grounded = true;
                return;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        OnCollisionStay2D(collision);
    }

    // 碰到終點旗（旗子的 Collider 勾選 Is Trigger）→ 過關畫面
    void OnTriggerEnter2D(Collider2D other)
    {
        if (cleared) return;
        if (other.CompareTag("Finish") || other.name.ToLower().Contains("flag"))
        {
            cleared = true;
            Debug.Log("碰到終點旗，過關！");
            SceneManager.LoadScene(clearSceneName);
        }
    }
}
