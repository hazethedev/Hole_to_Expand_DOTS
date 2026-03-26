using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class IncrementalUIController : MonoBehaviour
{
    public Image activeImage;
    public Image deactiveImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI priceText;
    public Button incrementalButton;
    public Incremental currentIncremental { get; private set; }

    public void Initialize(Incremental incremental)
    {
        currentIncremental = incremental;

        activeImage.sprite = currentIncremental.activeUISprite;
        deactiveImage.sprite = currentIncremental.deactiveUISprite;

        int currentMoney = GameManager.Instance.currentMoney;

        nameText.text = currentIncremental.displayName;
        levelText.text = "LVL " + currentIncremental.level;
        priceText.text = currentIncremental.CalculateUpgradePrice(currentIncremental.level + 1).ToString();

        bool isEnoughMoney = currentMoney >= currentIncremental.CalculateUpgradePrice(currentIncremental.level + 1);

        ChangeState(isEnoughMoney);
    }

    public void ChangeState(bool state)
    {
        deactiveImage.gameObject.SetActive(!state);

        incrementalButton.interactable = state;
    }
}
