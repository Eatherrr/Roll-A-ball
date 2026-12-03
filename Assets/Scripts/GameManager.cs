using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    private GameObject mainMenuPanel;
    private GameObject resultPanel;
    private TextMeshProUGUI resultTitle;
    private TextMeshProUGUI finalScoreText;
    private TMP_FontAsset uiFont;

    void Start()
    {
        Canvas canvas = GetComponent<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("GameManager must be attached to a Canvas.");
            return;
        }

        Transform scoreTransform = transform.Find("CountText");
        if (scoreTransform != null)
        {
            uiFont = scoreTransform.GetComponent<TextMeshProUGUI>().font;
        }

        EnsureEventSystem();
        CreateMenus();
        Time.timeScale = 0;
    }

    public void StartGame()
    {
        mainMenuPanel.SetActive(false);
        Time.timeScale = 1;
    }

    public void EndGame(bool didWin, int score)
    {
        if (resultPanel == null)
        {
            Debug.LogError("The result menu has not been created.");
            return;
        }

        resultTitle.text = didWin ? "YOU WIN!" : "GAME OVER";
        finalScoreText.text = "FINAL SCORE: " + score.ToString("D3");
        resultPanel.SetActive(true);
        Time.timeScale = 0;
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMenu()
    {
        RestartGame();
    }

    private void EnsureEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() != null)
        {
            return;
        }

        GameObject eventSystemObject = new GameObject("EventSystem");
        eventSystemObject.AddComponent<EventSystem>();
        InputSystemUIInputModule inputModule = eventSystemObject.AddComponent<InputSystemUIInputModule>();
        inputModule.AssignDefaultActions();
    }

    private void CreateMenus()
    {
        Color panelColor = new Color(0.025f, 0.045f, 0.12f, 0.97f);
        Color buttonColor = new Color(0.0f, 0.72f, 0.68f, 1.0f);

        mainMenuPanel = CreatePanel("MainMenuPanel", panelColor);
        CreateText(mainMenuPanel.transform, "TitleText", "PINBALL\nROLL-A-BALL",
            54, new Vector2(0, 130), new Vector2(850, 180), new Color(0.0f, 1.0f, 0.86f));
        CreateText(mainMenuPanel.transform, "InstructionsText",
            "COLLECT 12 NEON TARGETS - DODGE THE ENEMY",
            24, new Vector2(0, 5), new Vector2(850, 60), Color.white);
        CreateButton(mainMenuPanel.transform, "StartButton", "START GAME",
            new Vector2(0, -105), buttonColor, StartGame);

        resultPanel = CreatePanel("ResultPanel", panelColor);
        resultTitle = CreateText(resultPanel.transform, "ResultTitle", "YOU WIN!",
            58, new Vector2(0, 125), new Vector2(850, 120), new Color(0.0f, 1.0f, 0.86f));
        finalScoreText = CreateText(resultPanel.transform, "FinalScoreText", "FINAL SCORE: 000",
            30, new Vector2(0, 25), new Vector2(700, 70), Color.white);
        CreateButton(resultPanel.transform, "PlayAgainButton", "PLAY AGAIN",
            new Vector2(-175, -100), buttonColor, RestartGame);
        CreateButton(resultPanel.transform, "MainMenuButton", "MAIN MENU",
            new Vector2(175, -100), new Color(0.25f, 0.32f, 0.48f, 1.0f), ReturnToMenu);
        resultPanel.SetActive(false);
    }

    private GameObject CreatePanel(string objectName, Color color)
    {
        GameObject panel = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(transform, false);

        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        panel.GetComponent<Image>().color = color;

        return panel;
    }

    private TextMeshProUGUI CreateText(Transform parent, string objectName, string value,
        float size, Vector2 position, Vector2 dimensions, Color color)
    {
        GameObject textObject = new GameObject(objectName, typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = dimensions;

        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.text = value;
        text.fontSize = size;
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.textWrappingMode = TextWrappingModes.Normal;
        if (uiFont != null)
        {
            text.font = uiFont;
        }

        return text;
    }

    private void CreateButton(Transform parent, string objectName, string label,
        Vector2 position, Color color, UnityEngine.Events.UnityAction action)
    {
        GameObject buttonObject = new GameObject(objectName, typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);

        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(300, 76);

        Image image = buttonObject.GetComponent<Image>();
        image.color = color;
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);

        TextMeshProUGUI buttonText = CreateText(buttonObject.transform, objectName + "Text",
            label, 25, Vector2.zero, rect.sizeDelta, Color.white);
        buttonText.raycastTarget = false;
    }
}
