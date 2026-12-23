using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class UpgradeCardUI
{
    public Button button;
    public TMP_Text titleText;
    public TMP_Text descriptionText;
    public Image backgroundImage;
}

public class UpgradePanelUI : MonoBehaviour
{
    [SerializeField] private PlayerLevel playerLevel;
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private UpgradeDataSO[] allUpgrades;
    [SerializeField] private UpgradeCardUI[] cards;

    private void Awake()
    {
        if (playerLevel == null) playerLevel = FindFirstObjectByType<PlayerLevel>();
        if (gameManager == null) gameManager = FindFirstObjectByType<GameManager>();
        if (panelRoot != null) panelRoot.SetActive(false);
    }

    private void OnEnable()
    {
        if (playerLevel != null)
            playerLevel.OnLevelUp += ShowUpgradeChoices;
    }

    private void OnDisable()
    {
        if (playerLevel != null)
            playerLevel.OnLevelUp -= ShowUpgradeChoices;
    }

    private void ShowUpgradeChoices(int newLevel)
    {
        if (panelRoot == null || cards == null || cards.Length == 0) return;

        if (allUpgrades == null || allUpgrades.Length == 0)
        {
            Debug.LogWarning("UpgradePanelUI: allUpgrades belum diisi!");
            if (playerLevel != null) playerLevel.ConsumePendingLevelUp();
            return;
        }

        if (gameManager != null)
            gameManager.SetUpgrading(true);

        // Acak daftar upgrade tanpa duplikat (Fisher-Yates shuffle)
        List<UpgradeDataSO> pool = new List<UpgradeDataSO>(allUpgrades);
        for (int i = pool.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (pool[i], pool[j]) = (pool[j], pool[i]);
        }

        for (int i = 0; i < cards.Length; i++)
        {
            UpgradeCardUI card = cards[i];
            if (card == null || card.button == null) continue;

            if (i < pool.Count)
            {
                UpgradeDataSO chosen = pool[i];
                card.button.gameObject.SetActive(true);
                if (card.titleText != null) card.titleText.text = chosen.upgradeName;
                if (card.descriptionText != null) card.descriptionText.text = chosen.description;
                if (card.backgroundImage != null) card.backgroundImage.color = chosen.cardColor;

                card.button.onClick.RemoveAllListeners();
                card.button.onClick.AddListener(() => SelectUpgrade(chosen));
            }
            else
            {
                card.button.gameObject.SetActive(false);
            }
        }

        panelRoot.SetActive(true);
    }

    private void SelectUpgrade(UpgradeDataSO chosen)
    {
        if (playerLevel != null)
        {
            playerLevel.ApplyUpgrade(chosen);
            playerLevel.ConsumePendingLevelUp();

            if (playerLevel.HasPendingLevelUp)
            {
                ShowUpgradeChoices(playerLevel.CurrentLevel);
                return;
            }
        }

        if (panelRoot != null) panelRoot.SetActive(false);
        if (gameManager != null) gameManager.SetUpgrading(false);
    }
}