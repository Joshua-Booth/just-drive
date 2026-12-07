using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public bool isGameOver = false;
    public bool isActive = true;
    public bool isPaused = false;
    private Animator animator;
    public CarController car;
    public GameObject pausePanel;

    void Start()
    {
        SetPaused(false);

#if UNITY_WEBGL && !UNITY_EDITOR
        // Unlock the cursor when Escape is pressed in the browser
        WebGLInput.stickyCursorLock = false;
#endif
    }

    public void GameOver()
    {
        isGameOver = true;
        car.im.DisableInput();
    }

    // Update is called once per frame
    void Update()
    {
        // Restart the game if the game is over and when 'R' is pressed
        if (isGameOver && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene("Game");
        }

        // Pause the game in the browser when the cursor is unlocked
        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            bool isCursorUnlocked = Cursor.lockState != CursorLockMode.Locked;

            if (!isGameOver && isCursorUnlocked != isPaused)
            {
                SetPaused(isCursorUnlocked);
            }

            // Lock the cursor again when the game is clicked
            if (isPaused && Input.GetMouseButtonDown(0))
            {
                Cursor.lockState = CursorLockMode.Locked;
            }
        }
        else if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    // Pause or resume the game
    void SetPaused(bool paused)
    {
        isPaused = paused;
        Time.timeScale = paused ? 0 : 1;
        AudioListener.pause = paused;
        Cursor.visible = paused;

        // Show or hide the pause panel
        if (paused)
        {
            pausePanel.transform.localScale = new Vector3(1f, 1f);
        }
        else
        {
            pausePanel.transform.localScale = new Vector3(0f, 1f);
        }
    }
}
