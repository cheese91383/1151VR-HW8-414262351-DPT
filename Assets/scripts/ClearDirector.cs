using UnityEngine;
using UnityEngine.SceneManagement;

// 過關畫面的導演：掛在 ClearScene 的空物件 ClearDirector 上。
// 按一下滑鼠左鍵（或觸控、Space、Enter）→ 回到遊戲場景 GameScene。
public class ClearDirector : MonoBehaviour
{
    public string gameSceneName = "GameScene";
    public float ignoreInputSeconds = 0.3f;   // 剛切進來的一瞬間不接受點擊，避免誤觸

    float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer < ignoreInputSeconds) return;

        if (GameInput.ClickPressed())
        {
            // 找不到叫 GameScene 的場景（例如場景還叫 SampleScene）就載入 Build 清單第 0 個場景
            if (Application.CanStreamedLevelBeLoaded(gameSceneName))
                SceneManager.LoadScene(gameSceneName);
            else
                SceneManager.LoadScene(0);
        }
    }
}
