
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class RunnerUI : MonoBehaviour
{
    private Canvas canvas;
    private Text scoreText, coinText, distanceText;
    private Text titleText, infoText, buttonText;
    private GameObject panel;
    private Button actionButton;
    private string mode = "start";

    public void Build()
    {
        canvas = FindFirstObjectByType<Canvas>();

        if (canvas == null)
        {
            GameObject go = new GameObject("Runner Canvas");

            canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            go.AddComponent<GraphicRaycaster>();
        }

        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();

#if ENABLE_INPUT_SYSTEM
            es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            es.AddComponent<StandaloneInputModule>();
#endif
        }

        scoreText = MakeText(canvas.transform, "SCORE 0", 28,
            TextAnchor.MiddleLeft,
            new Vector2(0, 1), new Vector2(0, 1),
            new Vector2(30, -35), new Vector2(350, 60));

        coinText = MakeText(canvas.transform, "COINS 0", 28,
            TextAnchor.MiddleCenter,
            new Vector2(.5f, 1), new Vector2(.5f, 1),
            new Vector2(0, -35), new Vector2(300, 60));

        distanceText = MakeText(canvas.transform, "DISTANCE 0 m", 28,
            TextAnchor.MiddleRight,
            new Vector2(1, 1), new Vector2(1, 1),
            new Vector2(-30, -35), new Vector2(400, 60));

        panel = new GameObject("Runner Menu");
        panel.transform.SetParent(canvas.transform, false);

        panel.AddComponent<Image>().color =
            new Color(0.02f, 0.04f, 0.08f, 0.84f);

        RectTransform pr = panel.GetComponent<RectTransform>();
        pr.anchorMin = Vector2.zero;
        pr.anchorMax = Vector2.one;
        pr.offsetMin = Vector2.zero;
        pr.offsetMax = Vector2.zero;

        titleText = MakeText(panel.transform, "ENDLESS RUNNER", 64,
            TextAnchor.MiddleCenter,
            new Vector2(.5f, .68f), new Vector2(.5f, .68f),
            Vector2.zero, new Vector2(1100, 100));

        infoText = MakeText(panel.transform,
            "A / D or arrows: change lane    SPACE: jump",
            28, TextAnchor.MiddleCenter,
            new Vector2(.5f, .52f), new Vector2(.5f, .52f),
            Vector2.zero, new Vector2(1200, 90));

        GameObject buttonObject = new GameObject("Action Button");
        buttonObject.transform.SetParent(panel.transform, false);

        buttonObject.AddComponent<Image>().color =
            new Color(.12f, .65f, .35f);

        actionButton = buttonObject.AddComponent<Button>();

        RectTransform br = buttonObject.GetComponent<RectTransform>();
        br.anchorMin = br.anchorMax = new Vector2(.5f, .36f);
        br.sizeDelta = new Vector2(320, 80);
        br.anchoredPosition = Vector2.zero;

        buttonText = MakeText(buttonObject.transform, "PLAY", 30,
            TextAnchor.MiddleCenter,
            Vector2.zero, Vector2.one,
            Vector2.zero, Vector2.zero);

        buttonText.rectTransform.offsetMin = Vector2.zero;
        buttonText.rectTransform.offsetMax = Vector2.zero;

        actionButton.onClick.AddListener(OnButton);
    }

    private Text MakeText(
        Transform parent,
        string value,
        int size,
        TextAnchor alignment,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 position,
        Vector2 dimensions)
    {
        GameObject go = new GameObject("UI Text");
        go.transform.SetParent(parent, false);

        Text text = go.AddComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size;
        text.alignment = alignment;
        text.color = Color.white;
        text.raycastTarget = false;

        RectTransform rect = text.rectTransform;
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.anchoredPosition = position;
        rect.sizeDelta = dimensions;

        return text;
    }

    public void Refresh()
    {
        if (RunnerGameManager.I == null || scoreText == null)
            return;

        scoreText.text = "SCORE " + RunnerGameManager.I.Score;
        coinText.text = "COINS " + RunnerGameManager.I.Coins;

        distanceText.text = "DISTANCE " +
            Mathf.FloorToInt(RunnerGameManager.I.DistanceTravelled) + " m";
    }

    public void ShowStart()
    {
        mode = "start";
        panel.SetActive(true);

        titleText.text = "ENDLESS RUNNER";
        infoText.text = "A / D or arrows: change lane    SPACE: jump";
        buttonText.text = "PLAY";

        Time.timeScale = 0;
    }

    public void ShowPlaying()
    {
        panel.SetActive(false);
        Refresh();
    }

    public void ShowGameOver()
    {
        mode = "restart";
        panel.SetActive(true);

        titleText.text = "GAME OVER";

        infoText.text =
            "Score: " + RunnerGameManager.I.Score +
            "     Coins: " + RunnerGameManager.I.Coins +
            "     Distance: " +
            Mathf.FloorToInt(RunnerGameManager.I.DistanceTravelled) + " m" +
            "\nBest distance: " +
            Mathf.FloorToInt(RunnerGameManager.I.BestDistance) + " m";

        buttonText.text = "RUN AGAIN";
    }

    public void ShowPause(bool paused)
    {
        if (paused)
        {
            mode = "resume";
            panel.SetActive(true);

            titleText.text = "PAUSED";
            infoText.text = "Take a break!";
            buttonText.text = "RESUME";
        }
        else
        {
            panel.SetActive(false);
        }
    }

    private void OnButton()
    {
        if (mode == "start")
            RunnerGameManager.I?.StartRun();
        else if (mode == "resume")
            RunnerGameManager.I?.TogglePause();
        else
            RunnerGameManager.I?.RestartScene();
    }
}
