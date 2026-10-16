using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityTracery;
using TMPro;
using Leguar.TotalJSON;
using System;

public class textGenOneShot : MonoBehaviour
{
    public string startingGrammarName;
    public bool generated;

    [HideInInspector] public GameObject gc;
    [HideInInspector] public traceGrammarControl gcScript;
    [HideInInspector] public TextMeshPro myText;
    [HideInInspector] public TextAsset currentGrammarJSON;
    [HideInInspector] public TraceryGrammar currentGrammar;

    private string wordListToParse;
    public string grammarParse;
    public StationScheduler ss;
    private TextFitController tfc;
    private string savedText;
    public int length;
    private string yardlength;

    // How long Start() will wait for the word list before giving up (seconds).
    private const float WordListTimeout = 10f;

    // Shared cache across all instances — grammar only needs to be built once per name.
    // Grammars are only ever cached if they were built WITH a word list.
    private static Dictionary<string, TraceryGrammar> grammarCache = new Dictionary<string, TraceryGrammar>();

    // Clears the static cache at the start of every play session, even when
    // Enter Play Mode Options has "Reload Domain" disabled.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetCache()
    {
        grammarCache.Clear();
    }

    // Start as a coroutine so we can wait for traceGrammarControl to load the word list.
    IEnumerator Start()
    {
        gc = GameObject.Find("grammarController");
        gcScript = gc.GetComponent<traceGrammarControl>();
        myText = gameObject.GetComponent<TextMeshPro>();
        ss = GameObject.Find("stationScheduleController").GetComponent<StationScheduler>();

        if (GetComponent<TextFitController>() != null)
            tfc = GetComponent<TextFitController>();

        // Wait until the controller has populated the word list.
        float waited = 0f;
        while (string.IsNullOrEmpty(gcScript.wordListString))
        {
            waited += Time.unscaledDeltaTime;
            if (waited > WordListTimeout)
            {
                Debug.LogError($"[textGenOneShot] Timed out waiting for word list ('{startingGrammarName}' on {gameObject.name}).");
                yield break;
            }
            yield return null;
        }

        GenerateText();
    }


    private void GenerateText()
    {
        if (!SetGrammarForObject(startingGrammarName))
            return;

        if (startingGrammarName == "tunnelnamegrammar")
        {
            length = length * 10;
            yardlength = length.ToString();
        }

        savedText = GenerateTextFromGrammar(myText);

        if (tfc != null)
            tfc.SetText(savedText);

        generated = true;
    }


    /// <summary>
    /// Builds (or fetches from cache) the grammar with the given name.
    /// Returns true if currentGrammar is ready to use, false otherwise
    /// (e.g. word list not loaded yet, file missing, or parse error).
    /// Existing callers that ignore the return value still work.
    /// </summary>
    public bool SetGrammarForObject(string grammarName, traceGrammarControl cachedGcScript = null)
    {
        startingGrammarName = grammarName;

        // Use passed-in reference if available, avoiding a Find() call.
        if (cachedGcScript != null)
            gcScript = cachedGcScript;
        else if (gcScript == null)
        {
            gc = GameObject.Find("grammarController");
            gcScript = gc.GetComponent<traceGrammarControl>();
        }

        if (ss == null)
            ss = GameObject.Find("stationScheduleController").GetComponent<StationScheduler>();

        // Return cached grammar if we've already built this one.
        if (grammarCache.TryGetValue(grammarName, out var cached))
        {
            currentGrammar = cached;
            return true;
        }

        var grammarFile = gcScript.FindJsonFileByName(gcScript.GrammarFiles, grammarName);

        if (grammarFile == null)
        {
            Debug.LogWarning($"[textGenOneShot] Could not find grammar file: '{grammarName}'");
            return false;
        }

        wordListToParse = RemoveCurlyBraces(gcScript.wordListString);

        // Never build or cache a grammar without its word list — a word-list-less
        // grammar parses "fine" but outputs every undefined symbol as plain text.
        if (string.IsNullOrEmpty(wordListToParse))
        {
            Debug.LogWarning($"[textGenOneShot] Word list not loaded yet for '{grammarName}'; grammar not built.");
            return false;
        }

        var grammarToParse = RemoveCurlyBraces(grammarFile.text);
        var finalGrammarString = BuildGrammarString(wordListToParse, grammarToParse);

        if (string.IsNullOrEmpty(finalGrammarString))
        {
            Debug.LogWarning($"[textGenOneShot] Grammar string was empty for: '{grammarName}'");
            return false;
        }

        try
        {
            currentGrammar = new TraceryGrammar(finalGrammarString);
            grammarCache[grammarName] = currentGrammar;
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"[textGenOneShot] Failed to parse grammar '{grammarName}': {e.Message}");
            Debug.LogError($"Offending string: {finalGrammarString}");
            return false;
        }
    }


    public string GenerateTextFromGrammar(TextMeshPro targetText, StationScheduler cachedSs = null)
    {
        // Use passed-in reference if available, avoiding a Find() call.
        if (cachedSs != null)
            ss = cachedSs;
        else if (ss == null)
            ss = GameObject.Find("stationScheduleController").GetComponent<StationScheduler>();

        if (ss == null)
        {
            Debug.LogWarning("[textGenOneShot] StationScheduler not found.");
            return "";
        }

        if (currentGrammar == null)
        {
            Debug.LogWarning("[textGenOneShot] currentGrammar is null — was SetGrammarForObject called, and was the word list loaded?");
            return "";
        }

        switch (startingGrammarName)
        {
            case "tracknamegrammar":
            case "trackgrammar":
                grammarParse = BuildContextPush(false, null)
                             + "#origin#";
                break;

            case "backgrammar":
            case "middlegrammar":
            case "closegrammar":
                var urbanDensity = Math.Clamp(ss.currentUrbanDensity, 1, 100);
                int urbanCount = (int)Math.Round((10.0 / 100) * urbanDensity);
                int ruralCount = 10 - urbanCount;

                var parts = new List<string>();
                for (int x = 0; x < urbanCount; x++) parts.Add("#urbanlines#");
                for (int x = 0; x < ruralCount; x++) parts.Add("#rurallines#");
                string ruralUrbanOrigin = string.Join(", ", parts);

                grammarParse = BuildContextPush(false, null)
                             + "[origin:" + ruralUrbanOrigin + "]"
                             + "#origin#";
                break;

            case "tunnelnamegrammar":
                grammarParse = BuildContextPush(false, null, includeTunnel: true)
                             + "#origin#";
                break;

            default:
                grammarParse = BuildContextPush(false, null) + "#origin#";
                break;
        }

        targetText.text = currentGrammar.Parse(currentGrammar.Parse(grammarParse));
        return targetText.text;
    }


    // Builds the shared Tracery context-push string.
    private string BuildContextPush(bool includeRuralUrban, string ruralUrbanOrigin, bool includeTunnel = false)
    {
        var result =
              "[current_person_type:"    + currentGrammar.Parse(ss.appropriateperson)       + "]"
            + "[current_locations:"      + currentGrammar.Parse(ss.appropriatelocs)          + "]"
            + "[current_timeofday:"      + currentGrammar.Parse(ss.currenttod)               + "]"
            + "[current_season:"         + currentGrammar.Parse(ss.currentseason)            + "]"
            + "[current_month:"          + currentGrammar.Parse(ss.currentmonth)             + "]"
            + "[current_mealtime:"       + currentGrammar.Parse(ss.currentmealtime)          + "]"
            + "[current_terrain:"        + currentGrammar.Parse(ss.currentterrain)           + "]"
            + "[current_buildings:"      + currentGrammar.Parse(ss.appropriatebuildings)     + "]"
            + "[current_buildings_rare:" + currentGrammar.Parse(ss.appropriatebuildingsrare) + "]"
            + "[current_weather_types:"  + currentGrammar.Parse(ss.currentweather)           + "]"
            + "[current_station:"        + currentGrammar.Parse(ss.nextStationName)          + "]"
            + "[current_vehicles:"       + currentGrammar.Parse(ss.current_vehicles)         + "]"
            + "[current_vehicles_rare:"  + currentGrammar.Parse(ss.current_vehicles_rare)    + "]"
            + "[current_county:"         + currentGrammar.Parse(ss.currentCounty)            + "]";

        result += "[current_time_discrepancy:" + currentGrammar.Parse(Math.Abs(ss.timediff).ToString("F0")) + "]";

        if (includeRuralUrban && ruralUrbanOrigin != null)
            result += "[origin:" + ruralUrbanOrigin + "]";

        return result;
    }


    // Safely removes the outer curly braces from a JSON string.
    public string RemoveCurlyBraces(string originalString)
    {
        if (originalString != null && originalString.Length >= 2)
            return originalString.Substring(1, originalString.Length - 2);
        return "";
    }


    // Builds a valid JSON grammar string, gracefully handling empty word lists or grammar bodies.
    private string BuildGrammarString(string wordList, string grammar)
    {
        bool hasWordList = !string.IsNullOrEmpty(wordList);
        bool hasGrammar  = !string.IsNullOrEmpty(grammar);

        if (hasWordList && hasGrammar)  return "{" + wordList + ", " + grammar + "}";
        else if (hasWordList)           return "{" + wordList + "}";
        else if (hasGrammar)            return "{" + grammar + "}";
        else                            return "";
    }
}