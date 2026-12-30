using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Builds the whole UI from code, so no scene setup is needed: just press Play.
public class Stopwatch : MonoBehaviour
{
    private double elapsed;      // seconds counted so far
    private double lastTime;
    private bool running;

    private Text timeText, statusText;
    private Font font;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Boot()
    {
        new GameObject("Stopwatch").AddComponent<Stopwatch>();
    }

    private void Awake()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        BuildUI();
        StopWatch();
    }

    private void Update()
    {
        double now = Time.realtimeSinceStartupAsDouble;
        if (running) elapsed += now - lastTime;
        lastTime = now;
        ShowTime();
    }

    public void Run()
    {
        if (running) return;
        lastTime = Time.realtimeSinceStartupAsDouble;
        running = true;
        statusText.text = "Running";
    }

    public void Pause()
    {
        if (!running) return;
        elapsed += Time.realtimeSinceStartupAsDouble - lastTime;
        running = false;
        statusText.text = "Paused";
        ShowTime();
    }

    public void StopWatch()
    {
        running = false;
        elapsed = 0;
        statusText.text = "Stopped";
        ShowTime();
    }

    private void ShowTime()
    {
        TimeSpan t = TimeSpan.FromSeconds(elapsed);
        timeText.text = string.Format("{0:00}:{1:00}:{2:00}.{3:00}",
            (int)t.TotalHours, t.Minutes, t.Seconds, t.Milliseconds / 10);
    }

    private void BuildUI()
    {
        if (Camera.main == null)
        {
            var cam = new GameObject("Main Camera").AddComponent<Camera>();
            cam.tag = "MainCamera";
        }

        var canvasObj = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObj.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObj.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;
        Transform root = canvasObj.transform;

        if (FindObjectOfType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        var bg = MakeImage("Background", root, new Color(0.08f, 0.09f, 0.12f), Vector2.zero, Vector2.zero);
        bg.anchorMin = Vector2.zero;
        bg.anchorMax = Vector2.one;

        timeText = MakeText(root, "", 110, new Vector2(0, 100), new Vector2(900, 160));
        statusText = MakeText(root, "", 36, new Vector2(0, -10), new Vector2(600, 60));

        MakeButton(root, "Run", new Color(0.15f, 0.65f, 0.3f), -260, Run);
        MakeButton(root, "Pause", new Color(0.9f, 0.6f, 0.1f), 0, Pause);
        MakeButton(root, "Stop", new Color(0.8f, 0.2f, 0.2f), 260, StopWatch);
    }

    private RectTransform MakeImage(string name, Transform parent, Color color, Vector2 pos, Vector2 size)
    {
        var obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        var rect = obj.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;
        obj.GetComponent<Image>().color = color;
        return rect;
    }

    private Text MakeText(Transform parent, string value, int fontSize, Vector2 pos, Vector2 size)
    {
        var obj = new GameObject("Text", typeof(RectTransform), typeof(Text));
        var rect = obj.GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;
        var text = obj.GetComponent<Text>();
        text.font = font;
        text.text = value;
        text.fontSize = fontSize;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.raycastTarget = false;
        return text;
    }

    private void MakeButton(Transform parent, string label, Color color, float x, UnityEngine.Events.UnityAction action)
    {
        var rect = MakeImage(label + "Button", parent, color, new Vector2(x, -150), new Vector2(220, 90));
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = rect.GetComponent<Image>();
        button.onClick.AddListener(action);
        MakeText(rect, label, 40, Vector2.zero, rect.sizeDelta);
    }
}
