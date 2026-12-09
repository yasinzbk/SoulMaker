using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class DialogueManager : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI dialogueText;
    public Image soulImage;
    public GameObject dialoguePanel;

    [Header("Settings")]
    public float typeSpeed = 0.05f;

    public SoulData currentSoul;

    private int lineIndex = 0;
    private bool isTyping;
    private Tween textTween;
    private string fullLineText = "";
    private int lastAdvanceFrame = -1;
    private bool shownDialogueHint;

    private bool isDialogueActive = false;

    public void LoadSoul(SoulData data)
    {
        currentSoul = data;
        lineIndex = 0;
        isTyping = false;
        textTween?.Kill();

        dialogueText.text = "";

        // 1. Ruhun giriş animasyonu
        soulImage.DOKill();
        soulImage.transform.DOKill();
        soulImage.sprite = data.baseSprite;
        soulImage.color = new Color(1, 1, 1, 0); // Görünmez başla
        soulImage.transform.localScale = Vector3.one * 0.8f; // Küçük başla

        DOTween.To(() => soulImage.color, x => soulImage.color = x, new Color(1, 1, 1, 1), 1f).SetTarget(soulImage);
        soulImage.transform.DOScale(1f, 1f).SetEase(Ease.OutBack).OnComplete(() =>
        {
            OpenDialoguePanel();
            isDialogueActive = true;
        });
    }

    void OpenDialoguePanel()
    {
        dialoguePanel.SetActive(true);
        EnsurePanelClickable();
        dialoguePanel.transform.localScale = new Vector3(1, 0, 1); // Dikeyde kapalı
        dialoguePanel.transform.DOScaleY(1, 0.5f).SetEase(Ease.OutExpo).OnComplete(() =>
        {
            ShowLine();
            if (!shownDialogueHint)
            {
                shownDialogueHint = true;
                GameOverlay.ShowHint(Loc.Get("hint.dialogue"), 4f);
            }
        });
    }

    // Diyalog kutusunun kendisine tıklayınca da ilerlesin
    void EnsurePanelClickable()
    {
        if (dialoguePanel.GetComponent<Button>() != null) return;
        var btn = dialoguePanel.AddComponent<Button>();
        btn.transition = Selectable.Transition.None;
        btn.onClick.AddListener(OnDialogueAreaClicked);
    }

    void Update()
    {
        if (!isDialogueActive || GameOverlay.IsOpen) return;

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            OnDialogueAreaClicked();
    }

    // Görünmez tıklama alanı / diyalog kutusu / klavye buraya gelir
    public void OnDialogueAreaClicked()
    {
        if (!isDialogueActive || GameOverlay.IsOpen) return;
        if (lastAdvanceFrame == Time.frameCount) return; // Aynı karede iki kez tetiklenmesin
        lastAdvanceFrame = Time.frameCount;

        if (isTyping) CompleteText(); // Yazı bitmediyse anında bitir
        else ShowLine();              // Yazı bittiyse sonrakine geç
    }

    void ShowLine()
    {
        if (lineIndex < currentSoul.dialogueLines.Count)
        {
            var line = currentSoul.dialogueLines[lineIndex];

            ApplyEmotion(line.emotion, line.expression);

            if (AudioManager.Instance != null) AudioManager.Instance.PlayVO(line.voiceLine);

            // Yazı yazma efekti
            fullLineText = line.Text ?? "";
            dialogueText.text = fullLineText;
            dialogueText.maxVisibleCharacters = 0;
            isTyping = true;

            textTween?.Kill();
            int total = fullLineText.Length;
            textTween = DOTween.To(() => dialogueText.maxVisibleCharacters, x => dialogueText.maxVisibleCharacters = x, total, Mathf.Max(0.05f, total * typeSpeed))
                .SetEase(Ease.Linear)
                .SetTarget(dialogueText)
                .OnComplete(() => isTyping = false);

            lineIndex++;
        }
        else
        {
            EndDialogue();
        }
    }

    void ApplyEmotion(SoulEmotion emotion, Sprite expression)
    {
        if (expression != null) soulImage.sprite = expression;

        soulImage.transform.DOKill();
        soulImage.color = Color.white;
        soulImage.transform.localScale = Vector3.one;

        switch (emotion)
        {
            case SoulEmotion.Angry:
                soulImage.transform.DOShakePosition(0.5f, 15f);
                DOTween.To(() => soulImage.color, x => soulImage.color = x, new Color(1f, 0.55f, 0.55f), 0.25f)
                    .SetLoops(2, LoopType.Yoyo).SetTarget(soulImage);
                break;
            case SoulEmotion.Thinking:
                soulImage.transform.DOScale(1.1f, 0.8f).SetLoops(2, LoopType.Yoyo);
                break;
            case SoulEmotion.Sad:
                soulImage.transform.DOMoveY(soulImage.transform.position.y - 10f, 0.5f).SetLoops(2, LoopType.Yoyo);
                break;
            case SoulEmotion.Surprised:
                soulImage.transform.DOPunchScale(Vector3.one * 0.12f, 0.4f, 6, 0.8f);
                break;
        }
    }

    void CompleteText()
    {
        textTween?.Kill();
        dialogueText.text = fullLineText;
        dialogueText.maxVisibleCharacters = 99999;
        isTyping = false;
    }

    void EndDialogue()
    {
        isDialogueActive = false;
        isTyping = false;
        dialogueText.maxVisibleCharacters = 99999;

        FindAnyObjectByType<DecisionManager>().StartJudgementPhase(currentSoul);
        dialoguePanel.SetActive(false);
    }
}
