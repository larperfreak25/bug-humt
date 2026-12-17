using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class BugHuntGame : MonoBehaviour
{
    public static BugHuntGame Instance;

    public List<BugFact> facts = new List<BugFact>();

    [Header("Screens")]
    public GameObject startScreen;
    public GameObject scanMessage;
    public GameObject counterBox;
    public GameObject factCard;
    public GameObject endScreen;

    [Header("Text")]
    public TMP_Text counterText;
    public TMP_Text factTitle;
    public TMP_Text factBody;
    public TMP_Text factSection;

    [Header("Sound")]
    public AudioSource clickSound;

    public bool Started { get; private set; }
    bool pageFound;
    bool cardOpen;
    int squashed;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        startScreen.SetActive(true);
        factCard.SetActive(false);
        endScreen.SetActive(false);
        UpdateUI();
    }

    public void PressStart()
    {
        Click();
        Started = true;
        startScreen.SetActive(false);
        UpdateUI();
    }

    public void PageFound(bool found)
    {
        pageFound = found;
        UpdateUI();
    }

    public bool CanSquash => Started && pageFound && !cardOpen;

    public void BugSquashed(BugFact fact)
    {
        Click();
        squashed++;
        cardOpen = true;
        factTitle.text = fact.title;
        factBody.text = fact.body;
        factSection.text = "Read more on the page: " + fact.section;
        factCard.SetActive(true);
        UpdateUI();
    }

    public void CloseCard()
    {
        Click();
        cardOpen = false;
        factCard.SetActive(false);
        if (squashed >= facts.Count) endScreen.SetActive(true);
        UpdateUI();
    }

    public void PlayAgain()
    {
        Click();
        squashed = 0;
        endScreen.SetActive(false);
        PageContent page = FindAnyObjectByType<PageContent>();
        if (page != null) page.SpawnBugs();
        UpdateUI();
    }

    void UpdateUI()
    {
        scanMessage.SetActive(Started && !pageFound && squashed < facts.Count);
        counterBox.SetActive(Started);
        counterText.text = "Bugs squashed: " + squashed + " / " + facts.Count;
    }

    public void Click()
    {
        if (clickSound != null) clickSound.Play();
    }
}
