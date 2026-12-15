using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ResetLevel : MonoBehaviour
{
    [Tooltip("Assign a Button action from your XR Input Action Asset to reload the current scene.")]
    [SerializeField] private InputActionProperty resetButtonAction;

    [Tooltip("Assign a separate Button action from your XR Input Action Asset to close the game.")]
    [SerializeField] private InputActionProperty quitButtonAction;

    [Tooltip("Assign a Button action from your XR Input Action Asset to play a sound effect.")]
    [SerializeField] private InputActionProperty soundButtonAction;

    [Tooltip("Sound clip played when the sound button is pressed.")]
    [SerializeField] private AudioClip buttonSoundClip;

    [Tooltip("Optional AudioSource used to play the sound clip. If left empty, one will be found or added.")]
    [SerializeField] private AudioSource audioSource;

    [Tooltip("Optional delay in seconds before reloading the scene.")]
    [SerializeField] private float resetDelay = 0f;

    private bool isExitingOrResetting;

    private void Awake()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }
    }

    private void OnEnable()
    {
        if (resetButtonAction.action != null)
        {
            resetButtonAction.action.Enable();
            resetButtonAction.action.performed += HandleResetPressed;
        }

        if (quitButtonAction.action != null)
        {
            quitButtonAction.action.Enable();
            quitButtonAction.action.performed += HandleQuitPressed;
        }

        if (soundButtonAction.action != null)
        {
            soundButtonAction.action.Enable();
            soundButtonAction.action.performed += HandleSoundPressed;
        }
    }

    private void OnDisable()
    {
        if (resetButtonAction.action != null)
        {
            resetButtonAction.action.performed -= HandleResetPressed;
        }

        if (quitButtonAction.action != null)
        {
            quitButtonAction.action.performed -= HandleQuitPressed;
        }

        if (soundButtonAction.action != null)
        {
            soundButtonAction.action.performed -= HandleSoundPressed;
        }
    }

    private void HandleSoundPressed(InputAction.CallbackContext context)
    {
        if (buttonSoundClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(buttonSoundClip);
        }
    }

    private void HandleResetPressed(InputAction.CallbackContext context)
    {
        if (isExitingOrResetting)
            return;

        isExitingOrResetting = true;
        Time.timeScale = 1f;

        if (resetDelay > 0f)
        {
            Invoke(nameof(ReloadCurrentScene), resetDelay);
        }
        else
        {
            ReloadCurrentScene();
        }
    }

    private void HandleQuitPressed(InputAction.CallbackContext context)
    {
        if (isExitingOrResetting)
            return;

        isExitingOrResetting = true;
        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void ReloadCurrentScene()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }
}