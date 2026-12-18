using UnityEngine;
#if !ENABLE_LEGACY_INPUT_MANAGER && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// 統一讀取鍵盤 / 滑鼠輸入（不用掛在物件上，其他腳本直接呼叫）。
// Project Settings > Player > Active Input Handling 設成
// 「Input Manager (Old)」、「Input System Package (New)」或「Both」都能用，不用改程式。
public static class GameInput
{
    // ← / →（也可以用 A / D），回傳 -1（左）、0、1（右）
    public static int MoveX()
    {
        int x = 0;
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKey(KeyCode.LeftArrow)  || Input.GetKey(KeyCode.A)) x -= 1;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) x += 1;
#elif ENABLE_INPUT_SYSTEM
        var k = Keyboard.current;
        if (k != null)
        {
            if (k.leftArrowKey.isPressed  || k.aKey.isPressed) x -= 1;
            if (k.rightArrowKey.isPressed || k.dKey.isPressed) x += 1;
        }
#endif
        return x;
    }

    // Space 鍵按下的那一幀回傳 true（跳躍）
    public static bool JumpPressed()
    {
#if ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKeyDown(KeyCode.Space);
#elif ENABLE_INPUT_SYSTEM
        var k = Keyboard.current;
        return k != null && k.spaceKey.wasPressedThisFrame;
#else
        return false;
#endif
    }

    // 滑鼠左鍵 / 手指點一下（也接受 Space、Enter），用在過關畫面
    public static bool ClickPressed()
    {
#if ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetMouseButtonDown(0)
            || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
            || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return);
#elif ENABLE_INPUT_SYSTEM
        var mouse = Mouse.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame) return true;
        var touch = Touchscreen.current;
        if (touch != null && touch.primaryTouch.press.wasPressedThisFrame) return true;
        var k = Keyboard.current;
        return k != null && (k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame);
#else
        return false;
#endif
    }
}
