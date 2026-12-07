using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public GameManager Game;
    public TextMeshProUGUI speedText;
    public RectTransform speedometer;
    public Texture2D speedometerNeedleTexture;
    private Rect speedometerNeedleRect;
    private Vector2 needlePivot;

    public GameObject GameOverPanel;
    public GameObject outOfBoundsText;

    private float needleAngle = 0; // Should always be 0
    public float zeroAngle = -130; // zeroAngle is the angle of the needle, when the vehicle is not moving
    public float speedAddValue = 1.44f; // This is how much the needle will move in degrees for each kilometer.

    private float _speed;

    private void Start()
    {
        Game = GetComponent<GameManager>();
    }

    void OnGUI()
    {
        if (Game.isPaused)
        {
            return;
        }

        // Size the needle from the dial's rect on screen, which the canvas scales with the window
        var dialCorners = new Vector3[4];
        speedometer.GetWorldCorners(dialCorners);
        float dialSize = dialCorners[2].x - dialCorners[0].x;
        Vector2 dialCentre = (dialCorners[0] + dialCorners[2]) / 2;
        float speedometerNeedleSizeX = dialSize * 0.05f;
        float speedometerNeedleSizeY = dialSize * 0.35f;

        // GUI coordinates start at the top of the screen, and the canvas's at the bottom
        needlePivot = new Vector2(dialCentre.x, Screen.height - dialCentre.y);
        speedometerNeedleRect = new Rect(needlePivot.x - (speedometerNeedleSizeX / 2), needlePivot.y - speedometerNeedleSizeY,
                                         speedometerNeedleSizeX, speedometerNeedleSizeY);

        // zero_angle is the angle of the needle, when the vehicle is not moving
        if (!(_speed > 180))
        {
            needleAngle = zeroAngle + _speed * speedAddValue;
        }
        if (_speed < 0)
        {
            needleAngle = zeroAngle;
        }

        // Backup the GUI Matrix
        Matrix4x4 matrixBackup = GUI.matrix;

        // Do the actual rotation of the needle
        GUIUtility.RotateAroundPivot(needleAngle, needlePivot);

        // Draw the needle
        GUI.DrawTexture(speedometerNeedleRect, speedometerNeedleTexture);
        GUI.matrix = matrixBackup;
    }

    // Change speed for needle and speed text
    public virtual void changeSpeed(float speed)
    {
        _speed = speed;
        speedText.text = Mathf.Clamp(Mathf.Round(speed), 0f, 180f) + " KPH";
    }

    public void GameOver()
    {
        Game.GameOver();
        StartCoroutine(gameOverScreenDelay());
    }

    // Delay game over screen
    public IEnumerator gameOverScreenDelay()
    {
        yield return new WaitForSeconds(0.5f);
        GameOverPanel.transform.localScale = new Vector3(1f, 1f);
    }

    // Display out of bounds
    public IEnumerator FlashOutOfBounds()
    {
        for (int i = 0; i < 3; i++)
        {
            outOfBoundsText.transform.localScale = new Vector3(1f, 1f);
            yield return new WaitForSeconds(0.5f);
            outOfBoundsText.transform.localScale = new Vector3(0f, 1f);
            yield return new WaitForSeconds(0.5f);
        }

        outOfBoundsText.transform.localScale = new Vector3(0f, 1f);
    }
}
