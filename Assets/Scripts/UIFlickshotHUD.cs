using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIFlickshotHUD : MonoBehaviour
{
    public static UIFlickshotHUD Instance;

    [Header("HUD")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI accText;

    [Header("Results")]
    public GameObject resultsPanel;
    public TextMeshProUGUI finalText;
    public TextMeshProUGUI bestText;
    public Button retryButton;
    public Button menuButton;

    FlickshotManager manager;

    void Awake()
    {
        Instance = this;
        manager = FindFirstObjectByType<FlickshotManager>(); 
        if (resultsPanel) resultsPanel.SetActive(false);
    }

    public void SetStats(float timeLeft, int hits, int shots, float acc)
    {
        if (timerText) timerText.text = Mathf.CeilToInt(timeLeft).ToString();
        if (scoreText) scoreText.text = $"Hits: {hits}";
        if (accText)   accText.text   = $"Acc: {(acc * 100f):0}%";
    }

    public void ShowResults(int hits, int shots, int best)
    {
        if (resultsPanel) resultsPanel.SetActive(true);

        float accPct = shots == 0 ? 0f : (100f * hits / shots);
        if (finalText) finalText.text = $"Score: {hits}\nShots: {shots}\nAcc: {accPct:0}%";
        if (bestText)  bestText.text  = $"Best: {best}";

        if (retryButton)
        {
            retryButton.onClick.RemoveAllListeners();
            retryButton.onClick.AddListener(() => manager.Retry());
        }
        if (menuButton)
        {
            menuButton.onClick.RemoveAllListeners();
            menuButton.onClick.AddListener(() => manager.ToMenu());
        }
    }
}
