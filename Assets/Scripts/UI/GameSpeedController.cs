using TMPro;
using UnityEngine;

public class GameSpeedController : MonoBehaviour
{
    public TMP_Text speedText;

    private bool isDoubleSpeed;

    private void Start()
    {
        isDoubleSpeed = Mathf.Approximately(Time.timeScale, 2f);
        UpdateSpeedText();
    }

    public void SetNormalSpeed()
    {
        Time.timeScale = 1f;
        isDoubleSpeed = false;
        UpdateSpeedText();
    }

    public void SetDoubleSpeed()
    {
        Time.timeScale = 2f;
        isDoubleSpeed = true;
        UpdateSpeedText();
    }

    public void ToggleSpeed()
    {
        if (isDoubleSpeed)
        {
            SetNormalSpeed();
        }
        else
        {
            SetDoubleSpeed();
        }
    }

    private void UpdateSpeedText()
    {
        if (speedText != null)
        {
            speedText.text = isDoubleSpeed ? "2x" : "1x";
        }
    }
}
