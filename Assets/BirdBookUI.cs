using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class BirdBookUI : MonoBehaviour
{
    [Header("Book UI")]
    [SerializeField] private Button bookButton;
    [SerializeField] private Image buttonIcon;
    [SerializeField] private GameObject bookPages;

    [Header("Button Sprites")]
    [SerializeField] private Sprite closedBookSprite;
    [SerializeField] private Sprite openBookSprite;

    [Header("Audio")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip openClip;
    [SerializeField] private AudioClip closeClip;

    [Header("Gameplay Controls")]
    [Tooltip("Assign gameplay input scripts that must stop while the book is open.")]
    [SerializeField] private MonoBehaviour[] gameplayControls;

    [Header("Events")]
    public UnityEvent onBookOpened;
    public UnityEvent onBookClosed;

    private bool isOpen;
    private bool initialized;
    private bool[] previousControlStates;
    private CursorLockMode previousCursorLockState;
    private bool previousCursorVisibility;

    public bool IsOpen => isOpen;

    private void Awake()
    {
        if (bookButton == null || bookPages == null)
        {
            Debug.LogError("Assign the book button and book pages.", this);
            enabled = false;
            return;
        }

        previousControlStates = new bool[gameplayControls != null ? gameplayControls.Length : 0];

        bookPages.SetActive(false);
        UpdateButtonIcon();

        bookButton.onClick.AddListener(ToggleBook);
        initialized = true;
    }

    private void Update()
    {
        if (initialized && WasBookKeyPressed())
        {
            ToggleBook();
        }
    }

    public void ToggleBook()
    {
        if (!initialized || !isActiveAndEnabled)
        {
            return;
        }

        if (isOpen)
        {
            CloseBook();
            PlaySfx(closeClip);
            onBookClosed?.Invoke();
        }
        else
        {
            OpenBook();
            PlaySfx(openClip);
            onBookOpened?.Invoke();
        }
    }

    private void OpenBook()
    {
        // Save the cursor state before the gameplay scripts are disabled.
        previousCursorLockState = Cursor.lockState;
        previousCursorVisibility = Cursor.visible;

        isOpen = true;

        for (int i = 0; i < previousControlStates.Length; i++)
        {
            MonoBehaviour control = gameplayControls[i];

            if (control == null || control == this)
            {
                continue;
            }

            previousControlStates[i] = control.enabled;
            control.enabled = false;
        }

        bookPages.SetActive(true);
        UpdateButtonIcon();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void CloseBook()
    {
        isOpen = false;

        if (bookPages != null)
        {
            bookPages.SetActive(false);
        }

        for (int i = 0; i < previousControlStates.Length; i++)
        {
            MonoBehaviour control = gameplayControls[i];

            if (control == null || control == this)
            {
                continue;
            }

            control.enabled = previousControlStates[i];
        }

        UpdateButtonIcon();

        Cursor.lockState = previousCursorLockState;
        Cursor.visible = previousCursorVisibility;
    }

    private void UpdateButtonIcon()
    {
        if (buttonIcon == null)
        {
            return;
        }

        Sprite currentSprite = isOpen ? openBookSprite : closedBookSprite;
        buttonIcon.sprite = currentSprite;
        buttonIcon.enabled = currentSprite != null;
    }

    private void PlaySfx(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    private bool WasBookKeyPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.bKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.B);
#endif
    }

    private void OnDisable()
    {
        // Restores the controls and the cursor if this script is switched off while open.
        if (initialized && isOpen)
        {
            CloseBook();
        }
    }

    private void OnDestroy()
    {
        if (initialized && bookButton != null)
        {
            bookButton.onClick.RemoveListener(ToggleBook);
        }
    }
}