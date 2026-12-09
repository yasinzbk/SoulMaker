using UnityEngine;
using TMPro;
using System.Collections.Generic;
using DG.Tweening;

public class DaySummaryUI : MonoBehaviour
{
    public GameObject summaryPanel;
    public TextMeshProUGUI dayTitleText;
    public TextMeshProUGUI reportListText;
    public TextMeshProUGUI dailyTotalText;
    public TextMeshProUGUI netBalanceText;

    private bool closing;

    public void ShowSummary(int day, List<string> reports, int dailyEarn, int total)
    {
        closing = false;
        summaryPanel.SetActive(true);
        dayTitleText.text = Loc.Format("sum.title", day);

        reportListText.text = string.Join("\n", reports);
        dailyTotalText.text = Loc.Format("sum.daily", dailyEarn);
        netBalanceText.text = Loc.Format("sum.total", total);

        // Animasyonlu giriş
        summaryPanel.transform.DOKill();
        summaryPanel.transform.localScale = Vector3.zero;
        summaryPanel.transform.DOScale(1, 0.5f).SetEase(Ease.OutBack);
    }

    public void OnNextDayButtonClicked()
    {
        if (closing) return; // Çift tıklamada iki gün atlamasın
        closing = true;
        summaryPanel.transform.DOScale(0, 0.3f).OnComplete(() =>
        {
            summaryPanel.SetActive(false);
            FindAnyObjectByType<GameFlowManager>().StartNextDay();
        });
    }
}
