using TMPro;
using UnityEngine;

public class ResourceBuildingUI : MonoBehaviour
{
    public TMP_Text countdownText;
    public string countdownFormat = "{0:0}s";
    public Color textColor = Color.white;

    private void Awake()
    {
        EnsureText();
    }

    public void SetRemaining(float remainingTime)
    {
        EnsureText();

        if (countdownText != null)
        {
            countdownText.text = string.Format(countdownFormat, Mathf.CeilToInt(Mathf.Max(0f, remainingTime)));
        }
    }

    private void EnsureText()
    {
        if (countdownText == null)
        {
            countdownText = GetComponent<TMP_Text>();
        }

        if (countdownText == null)
        {
            countdownText = gameObject.AddComponent<TextMeshPro>();
        }

        countdownText.alignment = TextAlignmentOptions.Center;
        countdownText.fontSize = 2.2f;
        countdownText.color = textColor;

        MeshRenderer meshRenderer = countdownText.GetComponent<MeshRenderer>();

        if (meshRenderer != null)
        {
            meshRenderer.sortingOrder = 80;
        }
    }
}
