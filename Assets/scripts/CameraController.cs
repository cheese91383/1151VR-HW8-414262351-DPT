using UnityEngine;

// 相機跟隨：掛在 Main Camera 上，把 cat 拖到 Player 欄位。
// 只讓相機的 y 座標跟著玩家（不做平滑，直接同步位置），x、z 保持不變。
public class CameraController : MonoBehaviour
{
    public Transform player;

    void Start()
    {
        if (player == null)
        {
            var p = FindAnyObjectByType<PlayerController>();
            if (p != null) player = p.transform;
        }
    }

    void LateUpdate()
    {
        if (player == null) return;
        Vector3 playerPos = player.position;
        transform.position = new Vector3(transform.position.x, playerPos.y, transform.position.z);
    }
}
