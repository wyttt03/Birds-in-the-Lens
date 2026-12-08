using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Quits the game when Backspace is pressed. Quit() can also be connected to a
/// UI Button. In the editor it stops Play mode.
/// Put it in every scene, including the intro, cutscene and ending scenes.
/// </summary>
public class QuitGame : MonoBehaviour
{
    private void Update()
    {
        if (WasQuitKeyPressed())
        {
            Quit();
        }
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private bool WasQuitKeyPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.backspaceKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Backspace);
#endif
    }
}