using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ClearDirector : MonoBehaviour
{
    [SerializeField] private string sceneName = "GameScene";

    void Update()
    {
        var mouse = Mouse.current;
        var touch = Touchscreen.current;

        bool touchPressed = touch != null && touch.primaryTouch.press.wasPressedThisFrame;
        bool mousePressed = mouse != null && mouse.leftButton.wasPressedThisFrame;

        if (touchPressed || mousePressed)
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}