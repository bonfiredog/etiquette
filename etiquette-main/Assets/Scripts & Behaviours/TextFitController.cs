using UnityEngine;
using TMPro;

/// <summary>
/// Dynamically scales a TextMeshPro 3D text object so that its rendered bounds
/// always fit within a defined world-space box size, without breaking words
/// mid-wrap.
///
/// Works in two modes:
///   - Standalone: no TMP on this GameObject → creates a child TMP automatically.
///   - Companion:  a TMP already exists on this GameObject → uses that one directly.
///
/// Usage with textGenOneShot:
///   1. Attach both TextFitController and TextMeshPro to the SAME GameObject.
///   2. In textGenOneShot, call tfc.SetText(savedtext) and do NOT clear myText.text.
/// </summary>
[ExecuteAlways]
public class TextFitController : MonoBehaviour
{
    [Header("Box Constraints")]
    [Tooltip("Maximum width and height (world units) the text must stay within.")]
    public Vector2 boxSize = new Vector2(4f, 1f);

    [Tooltip("Draw a Gizmo in the editor so you can see the box bounds.")]
    public bool showGizmo = true;

    [Header("Text Settings (Standalone mode only)")]
    [Tooltip("Initial text to display. Only used if no external script sets the text.")]
    [TextArea] public string initialText = "";

    [Tooltip("Font asset to use. If null, TMP will use its default.")]
    public TMP_FontAsset fontAsset;

    [Header("Fit Settings")]
    [Tooltip("Upper font size cap before fitting begins.")]
    public float maxFontSize = 36f;

    [Tooltip("Smallest allowed font size (prevents text becoming unreadable).")]
    public float minFontSize = 1f;

    [Tooltip("Binary-search iterations. Higher = more accurate.")]
    [Range(4, 20)] public int fitIterations = 12;

    [Tooltip("Safety margin (0.98 = fit within 98% of the box). Helps avoid edge-touching.")]
    [Range(0.8f, 1f)] public float fitMargin = 0.98f;

    [Tooltip("If true, shrink text further so no word is ever split across lines.")]
    public bool preventWordBreaks = true;

    // ── Private state ─────────────────────────────────────────────────────────

    private TextMeshPro _tmp;
    private bool _initialised = false;

    // ── Unity lifecycle ───────────────────────────────────────────────────────

    private void Awake()
    {
        Initialise();

        // Only auto-display initialText if it's set (standalone mode).
        if (!string.IsNullOrEmpty(initialText))
            SetText(initialText);
    }

    // ── Public API ────────────────────────────────────────────────────────────

    /// <summary>
    /// Set the text and resize it to fit the box.
    /// Call this instead of setting myText.text directly.
    /// </summary>
    public void SetText(string text)
    {
        Initialise();
        _tmp.text = text;
        FitTextToBox();
    }

    /// <summary>
    /// Re-run the fit on the current text (e.g. after changing boxSize at runtime).
    /// </summary>
    public void Refit()
    {
        Initialise();
        FitTextToBox();
    }

    // ── Initialisation ────────────────────────────────────────────────────────

    private void Initialise()
    {
        if (_initialised && _tmp != null) return;
        _initialised = true;

        // Prefer an existing TMP on this GameObject (companion mode).
        _tmp = GetComponent<TextMeshPro>();

        if (_tmp == null)
        {
            // Standalone mode: create a child GameObject with its own TMP.
            var go = new GameObject("DynamicText3D");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            go.transform.localScale    = Vector3.one;

            _tmp = go.AddComponent<TextMeshPro>();

            if (fontAsset != null)
                _tmp.font = fontAsset;
        }

        // Common TMP configuration.
        _tmp.enableAutoSizing = false;
        _tmp.overflowMode     = TextOverflowModes.Overflow;
        _tmp.alignment        = TextAlignmentOptions.Center;

        // Wrapping must be ON so text wraps at the box width.
        // (On older TMP versions use: _tmp.enableWordWrapping = true;)
        _tmp.textWrappingMode = TextWrappingModes.Normal;

        // The rect defines the wrap width — match it to the box.
        _tmp.rectTransform.sizeDelta = boxSize;
    }

    // ── Core fitting logic ────────────────────────────────────────────────────

    private void FitTextToBox()
    {
        if (_tmp == null || string.IsNullOrEmpty(_tmp.text)) return;

        // Keep the rect in sync with boxSize (it may have changed in the Inspector).
        _tmp.rectTransform.sizeDelta = boxSize;

        float maxW = boxSize.x * fitMargin;
        float maxH = boxSize.y * fitMargin;

        float lo = minFontSize;
        float hi = maxFontSize;

        for (int i = 0; i < fitIterations; i++)
        {
            float mid = (lo + hi) * 0.5f;
            _tmp.fontSize = mid;
            _tmp.ForceMeshUpdate(true, true);

            // Actual laid-out size of the wrapped text mesh.
            Vector2 rendered = _tmp.GetRenderedValues(false);

            bool fits = rendered.x <= maxW
                     && rendered.y <= maxH
                     && (!preventWordBreaks || !HasMidWordBreak());

            if (fits)
                lo = mid;   // fits — try bigger
            else
                hi = mid;   // overflows or splits a word — try smaller
        }

        _tmp.fontSize = lo;
        _tmp.ForceMeshUpdate(true, true);
    }

    /// <summary>
    /// Returns true if any line begins mid-word, i.e. TMP split a word
    /// because it was too wide to fit on one line at the current font size.
    /// </summary>
    private bool HasMidWordBreak()
    {
        var info = _tmp.textInfo;

        for (int i = 1; i < info.lineCount; i++)
        {
            int firstCharIndex = info.lineInfo[i].firstCharacterIndex;
            if (firstCharIndex <= 0) continue;

            char prev = info.characterInfo[firstCharIndex - 1].character;

            // If the char before the line break isn't whitespace or a hyphen,
            // TMP split a word to make it fit.
            if (!char.IsWhiteSpace(prev) && prev != '-')
                return true;
        }
        return false;
    }

    // ── Editor Gizmo ─────────────────────────────────────────────────────────

    private void OnDrawGizmos()
    {
        if (!showGizmo) return;

        Gizmos.color  = Color.cyan;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(boxSize.x, boxSize.y, 0.01f));
    }
}