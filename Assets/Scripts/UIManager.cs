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
        // Hide the needle while paused
        if (Game.isPaused)
        {
            return;
        }

        // Calculate the desired rects and the GUI size
        Vector3[] speedometerCorners = new Vector3[4];
        speedometer.GetWorldCorners(speedometerCorners);
        float speedometerMainSize = speedometerCorners[2].x - speedometerCorners[0].x;
        Vector2 speedometerCenter = (speedometerCorners[0] + speedometerCorners[2]) / 2;
        float speedometerNeedleSizeX = speedometerMainSize * 0.05f;
        float speedometerNeedleSizeY = speedometerMainSize * 0.35f;

        speedometerNeedleRect = new Rect(speedometerCenter.x - (speedometerNeedleSizeX / 2),
                                         Screen.height - speedometerCenter.y - (speedometerNeedleSizeY),
                                         speedometerNeedleSizeX, speedometerNeedleSizeY);

        // Pivot rotation Vector2
        needlePivot = new Vector2(speedometerNeedleRect.x + (speedometerNeedleSizeX / 2), speedometerNeedleRect.y + (speedometerNeedleSizeY));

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
