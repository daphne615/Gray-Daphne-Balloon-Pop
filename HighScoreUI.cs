using TMPro;
using UnityEngine;

public class HighScoreUI : MonoBehaviour
{
    public TMP_Text[] entryTexts;          // rows 1..N
    public string emptyText = "—";
    public TMP_Text yourScoreText;         // optional: "Your Score: X — Rank Y"
    public Color highlightColor = Color.yellow; // editor-only default; you can set via inspector

    private void OnEnable() => Refresh();

    public void Refresh()
    {
        if (HighScoreManager.Instance == null)
        {
            for (int i = 0; i < entryTexts.Length; i++)
                entryTexts[i].text = $"{i + 1}. {emptyText}";
            if (yourScoreText != null) yourScoreText.text = "";
            return;
        }

        var scores = HighScoreManager.Instance.GetHighScores();
        int max = entryTexts.Length;
        for (int i = 0; i < max; i++)
        {
            if (i < scores.Count)
                entryTexts[i].text = $"{i + 1}. {scores[i]}";
            else
                entryTexts[i].text = $"{i + 1}. {emptyText}";

            // reset formatting (if you used rich text highlight)
            entryTexts[i].fontStyle = FontStyles.Normal;
            entryTexts[i].alpha = 1f;
        }

        // show last submitted score + rank if available
        if (HighScoreManager.Instance.HasLastSubmission && yourScoreText != null)
        {
            int s = HighScoreManager.Instance.LastSubmittedScore;
            int r = HighScoreManager.Instance.LastSubmittedRank;
            yourScoreText.text = $"Your Score: {s} — Rank: {r}";
        }
        else if (yourScoreText != null)
        {
            yourScoreText.text = "";
        }

        // Optional: highlight the row that matches LastSubmittedScore (if present in displayed rows)
        if (HighScoreManager.Instance.HasLastSubmission)
        {
            int last = HighScoreManager.Instance.LastSubmittedScore;
            for (int i = 0; i < Mathf.Min(entryTexts.Length, scores.Count); i++)
            {
                if (scores[i] == last)
                {
                    // simple visual cue: wrap the text in rich tag or change style if TMP supports it
                    entryTexts[i].text = $"<mark=#{ColorUtility.ToHtmlStringRGBA(highlightColor)}>{entryTexts[i].text}</mark>";
                    break; // highlight first matching row
                }
            }
        }
    }
}
