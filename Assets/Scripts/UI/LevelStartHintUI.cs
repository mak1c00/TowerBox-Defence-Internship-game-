using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelStartHintUI : MonoBehaviour
{
    public GameObject panelRoot;
    public TMP_Text messageText;
    public Button okButton;
    [TextArea] public string message = "Don't forget: you need Wood and Stone to build towers.\nTo get these resources, build Wood and Stone production buildings.";
    public string[] sceneNames = { "Level_01", "Level_02" };

    private bool hasShown;

    private void Awake()
    {
        if (okButton != null)
        {
            okButton.onClick.AddListener(Hide);
        }
    }

    private void Start()
    {
        if (ShouldShowInCurrentScene())
        {
            Show();
        }
    }

    public void Show()
    {
        if (hasShown)
        {
            return;
        }

        EnsurePanel();
        hasShown = true;

        if (messageText != null)
        {
            messageText.text = message;
        }

        if (panelRoot != null)
        {
            panelRoot.SetActive(true);
        }
    }

    public void Hide()
    {
        if (panelRoot != null)
        {
            panelRoot.SetActive(false);
        }
    }

    private bool ShouldShowInCurrentScene()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        for (int i = 0; i < sceneNames.Length; i++)
        {
            if (sceneNames[i] == currentScene)
            {
                return true;
            }
        }

        return false;
    }

    private void EnsurePanel()
    {
        if (panelRoot != null)
        {
            return;
        }

        Transform parent = transform;
        GameObject panel = new GameObject("LevelStartHintPanel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(parent, false);
        panelRoot = panel;

        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(720f, 260f);
        panelRect.anchoredPosition = Vector2.zero;

        Image background = panel.GetComponent<Image>();
        background.color = new Color(0.05f, 0.06f, 0.08f, 0.92f);

        GameObject textObject = new GameObject("Message", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(panel.transform, false);
        messageText = textObject.GetComponent<TMP_Text>();
        messageText.alignment = TextAlignmentOptions.Center;
        messageText.fontSize = 34f;
        messageText.color = Color.white;

        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0.08f, 0.35f);
        textRect.anchorMax = new Vector2(0.92f, 0.9f);
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        GameObject buttonObject = new GameObject("OKButton", typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(panel.transform, false);
        okButton = buttonObject.GetComponent<Button>();
        okButton.onClick.AddListener(Hide);

        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.12f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.12f);
        buttonRect.pivot = new Vector2(0.5f, 0.5f);
        buttonRect.sizeDelta = new Vector2(180f, 58f);

        Image buttonImage = buttonObject.GetComponent<Image>();
        buttonImage.color = new Color(0.2f, 0.55f, 0.3f, 1f);

        GameObject buttonTextObject = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        buttonTextObject.transform.SetParent(buttonObject.transform, false);
        TMP_Text buttonText = buttonTextObject.GetComponent<TMP_Text>();
        buttonText.text = "OK";
        buttonText.alignment = TextAlignmentOptions.Center;
        buttonText.fontSize = 30f;
        buttonText.color = Color.white;

        RectTransform buttonTextRect = buttonTextObject.GetComponent<RectTransform>();
        buttonTextRect.anchorMin = Vector2.zero;
        buttonTextRect.anchorMax = Vector2.one;
        buttonTextRect.offsetMin = Vector2.zero;
        buttonTextRect.offsetMax = Vector2.zero;
    }
}
