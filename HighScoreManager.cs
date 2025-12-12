using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class HighScoreManager : MonoBehaviour
{
    public static HighScoreManager Instance { get; private set; }

    [SerializeField] private string prefsKey = "highscores_v1";
    [SerializeField] private int maxEntries = 5;

    private List<int> scores = new List<int>();

    // last submitted info (available for UI)
    public int LastSubmittedScore { get; private set; } = -1;
    public int LastSubmittedRank { get; private set; } = -1;
    public bool HasLastSubmission => LastSubmittedScore >= 0;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Load();
    }

    public IReadOnlyList<int> GetHighScores() => scores;

    /// <summary>
    /// Adds a score, persists top-N list, and returns 1-based rank for the submitted score.
    /// If rank > maxEntries, method still returns the rank where it would be (optional),
    /// but the saved list only keeps top maxEntries.
    /// </summary>
    public int AddScoreAndGetRank(int newScore)
    {
        if (newScore < 0) return -1;

        // create a temporary list to compute rank
        var temp = new List<int>(scores) { newScore };
        temp = temp.OrderByDescending(s => s).ToList();

        // find rank (1-based) — for equal values, earliest index is used
        int rank = temp.IndexOf(newScore) + 1;

        // store into actual persisted list (trim to maxEntries)
        scores.Add(newScore);
        scores = scores.OrderByDescending(s => s).Take(maxEntries).ToList();
        Save();

        // record last submitted info for UI
        LastSubmittedScore = newScore;
        LastSubmittedRank = rank;

        return rank;
    }

    private void Save()
    {
        var data = new HighScoreData { scores = scores };
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(prefsKey, json);
        PlayerPrefs.Save();
    }

    private void Load()
    {
        if (!PlayerPrefs.HasKey(prefsKey)) { scores = new List<int>(); return; }
        string json = PlayerPrefs.GetString(prefsKey);
        try
        {
            var data = JsonUtility.FromJson<HighScoreData>(json);
            scores = data != null && data.scores != null ? data.scores : new List<int>();
            scores = scores.OrderByDescending(s => s).Take(maxEntries).ToList();
        }
        catch
        {
            scores = new List<int>();
        }
    }

    [System.Serializable]
    private class HighScoreData { public List<int> scores; }

    public void Clear()
    {
        scores.Clear();
        PlayerPrefs.DeleteKey(prefsKey);
        LastSubmittedScore = -1;
        LastSubmittedRank = -1;
    }
}
