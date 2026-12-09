using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using TMPro;

public class GameFlowManager : MonoBehaviour
{
    [Header("HUD (Oyun İçi Ekran)")]
    public TextMeshProUGUI hudCoinText; // Sol üstte duracak para metni

    [Header("Geliş Sırası")]
    public List<SoulData> initialSouls; // Oyun başında hazır olanlar
    private List<SoulData> activeQueue = new List<SoulData>(); // O gün gelecekler
    private Dictionary<int, List<SoulData>> futureSouls = new Dictionary<int, List<SoulData>>();

    [Header("Ekonomi")]
    public int totalPlayerCoins = 0;
    private int dailyEarnings = 0;
    private int dailyGross = 0; // Günlük maaş (alışverişten bağımsız)
    private List<string> dailyReports = new List<string>();

    public int currentDay = 1;
    private int currentSoulIndex = 0;
    private const int SOULS_PER_DAY = 3;

    public List<SoulResult> allPickedResults = new List<SoulResult>();

    // ---- Dükkan eşyalarının etkileri ----
    private readonly HashSet<ItemEffect> ownedEffects = new HashSet<ItemEffect>();
    private int mercyCharges = 0;
    public readonly List<ShopItemData> OwnedItems = new List<ShopItemData>();
    public event System.Action OnInventoryChanged;

    public bool HasEffect(ItemEffect e) => ownedEffects.Contains(e);
    public bool IsOwned(ShopItemData item) => item != null && item.effect != ItemEffect.None && ownedEffects.Contains(item.effect);

    // Şu an harcanabilir para (kasa + bugünkü kazanç)
    public int AvailableCoins => totalPlayerCoins + dailyEarnings;

    void Start()
    {
        UpdateHUD();
        activeQueue.AddRange(initialSouls.Take(SOULS_PER_DAY));
        StartDay();
    }

    public void ProcessDecision(SoulData soul, ChoiceLife choice)
    {
        int gain;
        string reportEntry;
        string name = soul.DisplayName;

        if (soul.soulCoins >= choice.coinCost)
        {
            gain = soul.soulCoins - choice.coinCost;
            int reward = HasEffect(ItemEffect.GoldenScales) ? 2 : 1; // Her başarılı seçim için ödül
            reportEntry = "<color=#1F9E3A>" + Loc.Format("sum.success", name, gain, reward) + "</color>";
            gain += reward;
        }
        else if (mercyCharges > 0)
        {
            mercyCharges--;
            // Muska kullanıldı: envanterden düş
            int idx = OwnedItems.FindIndex(i => i.effect == ItemEffect.MercyAmulet);
            if (idx >= 0) { OwnedItems.RemoveAt(idx); ownedEffects.Remove(ItemEffect.MercyAmulet); OnInventoryChanged?.Invoke(); }
            gain = 0;
            reportEntry = "<color=#B8860B>" + Loc.Format("sum.mercy", name) + "</color>";
        }
        else
        {
            gain = soul.soulCoins - choice.coinCost;
            reportEntry = "<color=#C0392B>" + Loc.Format("sum.fail", name, gain) + "</color>";
        }

        dailyEarnings += gain;
        dailyGross += gain;
        dailyReports.Add(reportEntry);
        UpdateHUD();

        allPickedResults.Add(new SoulResult { soul = soul, selectedLife = choice, day = currentDay });

        // Gelecek gün için ruh ekleme
        if (choice.bonusSoul != null)
        {
            int targetDay = currentDay + Mathf.Max(1, choice.appearanceDayOffset);
            if (!futureSouls.ContainsKey(targetDay)) futureSouls[targetDay] = new List<SoulData>();
            futureSouls[targetDay].Add(choice.bonusSoul);
        }
    }

    // Dükkan: para yetiyorsa düşer ve etkiyi kaydeder
    public bool TryPurchase(ShopItemData item)
    {
        if (item == null || IsOwned(item) || AvailableCoins < item.price) return false;

        // Önce bugünkü kazançtan, yetmezse kasadan düş
        int fromDaily = Mathf.Clamp(item.price, 0, Mathf.Max(0, dailyEarnings));
        dailyEarnings -= fromDaily;
        totalPlayerCoins -= item.price - fromDaily;

        if (item.effect != ItemEffect.None) ownedEffects.Add(item.effect);
        if (item.effect == ItemEffect.MercyAmulet) mercyCharges++;
        OwnedItems.Add(item);
        OnInventoryChanged?.Invoke();

        UpdateHUD();
        return true;
    }

    public void NextStep()
    {
        currentSoulIndex++;
        if (currentSoulIndex < activeQueue.Count) SpawnNextSoul();
        else EndDay();
    }

    void UpdateHUD()
    {
        if (hudCoinText != null) hudCoinText.text = AvailableCoins.ToString();
    }

    void EndDay()
    {
        totalPlayerCoins += dailyEarnings;
        int earnedToday = dailyGross;
        dailyEarnings = 0; // Kasaya aktarıldı (HUD'da çift sayılmasın)
        UpdateHUD();

        if (CheckIfGameIsOver())
            FindAnyObjectByType<EndGameManager>().ShowFinalResults();
        else
            FindAnyObjectByType<DaySummaryUI>().ShowSummary(currentDay, dailyReports, earnedToday, totalPlayerCoins);
    }

    private bool CheckIfGameIsOver()
    {
        // 1. Ana listede sırası gelmemiş ruh kaldı mı?
        bool isMainListFinished = currentDay * SOULS_PER_DAY >= initialSouls.Count;

        // 2. Gelecek günler için bekleyen bonus ruh var mı?
        bool isFutureListEmpty = !futureSouls.Keys.Any(d => d > currentDay);

        return isMainListFinished && isFutureListEmpty;
    }

    public void StartNextDay()
    {
        currentDay++;
        currentSoulIndex = 0;
        dailyEarnings = 0;
        dailyGross = 0;
        dailyReports.Clear();
        activeQueue.Clear();

        // 1. O güne özel tetiklenen ruhlar
        if (futureSouls.ContainsKey(currentDay)) activeQueue.AddRange(futureSouls[currentDay]);

        // 2. Ana listeden sıradakiler
        int start = (currentDay - 1) * SOULS_PER_DAY;
        if (start < initialSouls.Count) activeQueue.AddRange(initialSouls.Skip(start).Take(SOULS_PER_DAY));

        // Güvenlik: kuyruk boşsa günü direkt bitir
        if (activeQueue.Count == 0) { EndDay(); return; }

        FindAnyObjectByType<ShopManager>()?.GenerateDailyItems();
        StartDay();
    }

    void SpawnNextSoul()
    {
        FindAnyObjectByType<DialogueManager>().LoadSoul(activeQueue[currentSoulIndex]);
    }

    void StartDay()
    {
        SpawnNextSoul();
    }
}
