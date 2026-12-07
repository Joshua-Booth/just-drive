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

#if !UNITY_EDITOR && UNITY_WEBGL
        // Let Cursor.lockState follow the browser, which frees the cursor on Escape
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

        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            // A browser can't quit, so pause while the cursor is free and lock it again on a click
            bool cursorFree = Cursor.lockState != CursorLockMode.Locked;
            if (!isGameOver && cursorFree != isPaused)
            {
                SetPaused(cursorFree);
            }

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

    void SetPaused(bool paused)
    {
        isPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
        AudioListener.pause = paused;
        Cursor.visible = paused;
        pausePanel.transform.localScale = paused ? Vector3.one : new Vector3(0f, 1f, 1f);
    }
}
