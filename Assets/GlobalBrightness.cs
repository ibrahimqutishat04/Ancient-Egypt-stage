using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GlobalBrightness : MonoBehaviour
{
    public static GlobalBrightness Instance { get; private set; }
    [Range(0f, 1f)] public float maxAlpha = 0.6f;

    const string KEY = "bright";
    Canvas overlayCanvas;
    Image blackOverlay, whiteOverlay;
    float current = 0.5f;

    // Ì‰‘∆ «·ﬂ«∆‰  ·ﬁ«∆Ì« ﬁ»· √Ì ”Ì‰
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void AutoCreate()
    {
        if (Instance == null)
        {
            var go = new GameObject("GlobalBrightness");
            go.AddComponent<GlobalBrightness>();
        }
    }

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        CreateOverlayCanvas();

        current = PlayerPrefs.GetFloat(KEY, 0.5f);
        Apply(current);

        SceneManager.sceneLoaded += (_, __) => Apply(current);
    }

    public void SetBrightness(float v)
    {
        current = v;
        Apply(v);
        PlayerPrefs.SetFloat(KEY, v);
    }

    public void BindSlider(Slider s)
    {
        s.minValue = 0f; s.maxValue = 1f; s.value = current;
        s.onValueChanged.AddListener(SetBrightness);
    }

    void Apply(float v)
    {
        float t = v - 0.5f;
        float whiteA = Mathf.Clamp01(t * 2f) * maxAlpha;
        float blackA = Mathf.Clamp01(-t * 2f) * maxAlpha;

        if (whiteOverlay) { var c = whiteOverlay.color; c.a = whiteA; whiteOverlay.color = c; }
        if (blackOverlay) { var c = blackOverlay.color; c.a = blackA; blackOverlay.color = c; }
    }

    void CreateOverlayCanvas()
    {

        {

            var go = new GameObject("GlobalBrightnessCanvas",
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasGroup));

            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10000;   // ›Êﬁ «·ﬂ· »’—Ì«

            // >>> „Â„ Ãœ« Õ Ï „« Ì„‰⁄ «·‰ﬁ—«  ⁄·Ï «·√“—«—
            var cg = go.GetComponent<CanvasGroup>();
            cg.blocksRaycasts = false;
            cg.interactable = false;
            cg.ignoreParentGroups = true;   //  √ﬂÌœ ≈÷«›Ì

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;

            DontDestroyOnLoad(go);

            blackOverlay = CreateOverlay("BlackOverlay", new Color(0, 0, 0, 0));
            whiteOverlay = CreateOverlay("WhiteOverlay", new Color(1, 1, 1, 0));
        }

        Image CreateOverlay(string name, Color color)
        {
            var imgGO = new GameObject(name, typeof(Image));
            imgGO.transform.SetParent(GameObject.Find("GlobalBrightnessCanvas").transform, false);

            var rt = imgGO.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;

            var img = imgGO.GetComponent<Image>();
            img.color = color;
            img.raycastTarget = false;   // ·« Ì· ﬁÿ «·ﬂ»”
            return img;
        }
    }
}