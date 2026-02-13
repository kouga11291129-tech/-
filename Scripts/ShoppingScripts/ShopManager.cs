using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System;

// アイテムの種類を定義する列挙型
public enum ItemType
{
    ContinueTicket,
    GatyaTicket,
    Stamina
}

[System.Serializable]
public class ShopItem
{
    public string itemName;
    public int costPerItem;
    public Button purchaseButton;
    [Tooltip("このアイテムの種類を選択してください")]
    public ItemType itemType;
    // ▼▼▼ 追加: アイテムの説明文 ▼▼▼
    [Tooltip("アイテムの説明文をここに入力します。")]
    [TextArea(3, 5)] // インスペクターで複数行入力できるようにする属性
    public string itemDescription;
}

[System.Serializable]
public class ShopInfo
{
    public Button button;
    public RectTransform panel;
    public Animator chestAnimator;
    [Tooltip("宝箱が開くアニメーションの長さ（秒）")]
    public float openAnimationDuration = 0.5f;
    [Tooltip("宝箱が閉じるアニメーションの長さ（秒）")]
    public float closeAnimationDuration = 0.5f;
}


public class ShopManager : MonoBehaviour
{
    [Header("UI 全般")]
    [SerializeField] private Text coinText;

    [Header("メインの宝箱ボタンとパネル")]
    [SerializeField] private ShopInfo iapShopInfo;
    [SerializeField] private ShopInfo coinShopInfo;

    [Header("コインショップ関連")]
    [SerializeField] private List<ShopItem> shopItems;

    [Header("購入確認パネル関連")]
    [SerializeField] private RectTransform purchaseConfirmationPanel;
    // ▼▼▼ 追加: 説明文を表示するためのText UI ▼▼▼
    [SerializeField] private Text itemDescriptionText;
    [SerializeField] private Slider quantitySlider;
    [SerializeField] private Text totalCostText;
    [SerializeField] private Button confirmPurchaseButton;
    [SerializeField] private Button cancelPurchaseButton;

    [Header("広告視聴")]
    [SerializeField] private Button adForGatyaButton;
    [SerializeField] private Text adForGatyaCountText;
    [SerializeField] private Button adForStaminaButton;
    [SerializeField] private Text adForStaminaCountText;

    // --- プライベート変数 ---
    private int currentCoins;
    private Coroutine activePanelAnimation;
    private ShopItem currentItemForPurchase;
    private ShopInfo currentlyOpenShop;
    private int adGatyaWatchCount;
    private int adStaminaWatchCount;


    // --- PlayerPrefs Keys ---
    private const string CoinKey = "CoinCount";
    private const string ContinueKey = "ContinueNum";
    private const string GatyaKey = "GatyaNum";
    private const string StaminaKey = "StaminaNum";
    private const string AdGatyaWatchCountKey = "AdGatyaWatchCount";
    private const string AdStaminaWatchCountKey = "AdStaminaWatchCount";
    private const string LastAdResetTimeKey = "LastAdResetTime";

    // --- 広告の仕様に関する定数 ---
    private const int MAX_AD_GATYA_VIEWS = 1;
    private const int MAX_AD_STAMINA_VIEWS = 3;
    private const int RESET_HOUR_JST = 17;


    void Start()
    {
        SoundBGMManager.Instance.PlayShopBGM();
        CheckForDailyAdReset();
        LoadState();
        SetupButtonListeners();

        iapShopInfo.panel.gameObject.SetActive(false);
        coinShopInfo.panel.gameObject.SetActive(false);
        purchaseConfirmationPanel.gameObject.SetActive(false);
    }
    
    private void LoadState()
    {
        currentCoins = PlayerPrefs.GetInt(CoinKey, 1000);
        adGatyaWatchCount = PlayerPrefs.GetInt(AdGatyaWatchCountKey, 0);
        adStaminaWatchCount = PlayerPrefs.GetInt(AdStaminaWatchCountKey, 0);

        UpdateCoinText();
        UpdateAdButtonsUI();
    }

    private void SaveAndUpdateCoins(int newAmount)
    {
        currentCoins = newAmount;
        PlayerPrefs.SetInt(CoinKey, currentCoins);
        UpdateCoinText();
    }

    private void UpdateCoinText()
    {
        coinText.text = currentCoins.ToString();
    }

    private void SetupButtonListeners()
    {
        iapShopInfo.button.onClick.AddListener(() => OnMainButtonPressed(iapShopInfo));
        coinShopInfo.button.onClick.AddListener(() => OnMainButtonPressed(coinShopInfo));

        foreach (var item in shopItems)
        {
            item.purchaseButton.onClick.AddListener(() => OnShopItemPressed(item));
        }

        confirmPurchaseButton.onClick.AddListener(OnConfirmPurchase);
        cancelPurchaseButton.onClick.AddListener(OnCancelPurchase);
        quantitySlider.onValueChanged.AddListener(delegate { UpdateTotalCostText(); });
        
        adForGatyaButton.onClick.AddListener(OnWatchAdForGatyaTicket);
        adForStaminaButton.onClick.AddListener(OnWatchAdForStamina);
    }

    #region 広告視聴処理

    private void CheckForDailyAdReset()
    {
        string lastResetString = PlayerPrefs.GetString(LastAdResetTimeKey, new DateTime(1970, 1, 1).ToBinary().ToString());
        DateTime lastResetTime = DateTime.FromBinary(Convert.ToInt64(lastResetString));

        DateTime now = DateTime.Now;
        DateTime todayResetTime = new DateTime(now.Year, now.Month, now.Day, RESET_HOUR_JST, 0, 0);
        DateTime previousResetTime;

        if (now.Hour < RESET_HOUR_JST)
        {
            previousResetTime = todayResetTime.AddDays(-1);
        }
        else
        {
            previousResetTime = todayResetTime;
        }

        if (lastResetTime < previousResetTime)
        {
            adGatyaWatchCount = 0;
            adStaminaWatchCount = 0;
            PlayerPrefs.SetInt(AdGatyaWatchCountKey, 0);
            PlayerPrefs.SetInt(AdStaminaWatchCountKey, 0);
            PlayerPrefs.SetString(LastAdResetTimeKey, now.ToBinary().ToString());
            PlayerPrefs.Save();
            Debug.Log("広告の視聴回数をリセットしました。");
        }
    }

    private void UpdateAdButtonsUI()
    {
        bool canWatchGatyaAd = adGatyaWatchCount < MAX_AD_GATYA_VIEWS;
        adForGatyaButton.interactable = canWatchGatyaAd;
        adForGatyaCountText.text = $"残り: {MAX_AD_GATYA_VIEWS - adGatyaWatchCount}/{MAX_AD_GATYA_VIEWS}";

        bool canWatchStaminaAd = adStaminaWatchCount < MAX_AD_STAMINA_VIEWS;
        adForStaminaButton.interactable = canWatchStaminaAd;
        adForStaminaCountText.text = $"残り: {MAX_AD_STAMINA_VIEWS - adStaminaWatchCount}/{MAX_AD_STAMINA_VIEWS}";
    }
    
    private void OnWatchAdForGatyaTicket()
    {
        if (adGatyaWatchCount >= MAX_AD_GATYA_VIEWS) return;
        OnGatyaAdSuccess();
    }

    private void OnWatchAdForStamina()
    {
        if (adStaminaWatchCount >= MAX_AD_STAMINA_VIEWS) return;
        OnStaminaAdSuccess();
    }

    private void OnGatyaAdSuccess()
    {
        Debug.Log("ガチャチケット広告の視聴成功！");
        adGatyaWatchCount++;
        PlayerPrefs.SetInt(AdGatyaWatchCountKey, adGatyaWatchCount);
        GrantPurchasedItems(ItemType.GatyaTicket, 2);
        UpdateAdButtonsUI();
        PlayerPrefs.Save();
    }

    private void OnStaminaAdSuccess()
    {
        Debug.Log("スタミナ広告の視聴成功！");
        adStaminaWatchCount++;
        PlayerPrefs.SetInt(AdStaminaWatchCountKey, adStaminaWatchCount);
        GrantPurchasedItems(ItemType.Stamina, 4);
        UpdateAdButtonsUI();
        PlayerPrefs.Save();
    }

    #endregion

    private void OnMainButtonPressed(ShopInfo selectedShop)
    {
        if (activePanelAnimation != null) return;

        if (currentlyOpenShop == selectedShop)
        {
            StartCoroutine(CloseSequence(currentlyOpenShop));
        }
        else if (currentlyOpenShop != null)
        {
            StartCoroutine(CloseSequence(currentlyOpenShop, () =>
            {
                StartCoroutine(OpenSequence(selectedShop));
            }));
        }
        else
        {
            StartCoroutine(OpenSequence(selectedShop));
        }
    }

    #region 開閉シーケンス

    private IEnumerator OpenSequence(ShopInfo shopToOpen)
    {
        currentlyOpenShop = shopToOpen;

        shopToOpen.chestAnimator.SetBool("Open", true);
        SoundSEManager.Instance.PlayOpenChestSound();

        yield return new WaitForSeconds(shopToOpen.openAnimationDuration);

        if (shopToOpen.panel == coinShopInfo.panel)
        {
            CheckCoinShopButtons();
        }
        activePanelAnimation = StartCoroutine(AnimatePanel(shopToOpen.panel, shopToOpen.button.transform, true));
    }

    private IEnumerator CloseSequence(ShopInfo shopToClose, System.Action onComplete = null)
    {
        currentlyOpenShop = null;
        bool panelAnimationFinished = false;

        System.Action onPanelClosed = () =>
        {
            SoundSEManager.Instance.PlayOpenChestSound();
            shopToClose.chestAnimator.SetBool("Open", false);
            panelAnimationFinished = true;
        };

        activePanelAnimation = StartCoroutine(AnimatePanel(shopToClose.panel, shopToClose.button.transform, false, onPanelClosed));

        while (!panelAnimationFinished)
        {
            yield return null;
        }

        yield return new WaitForSeconds(shopToClose.closeAnimationDuration);
        onComplete?.Invoke();
    }

    #endregion

    #region コインショップと購入処理

    private void CheckCoinShopButtons()
    {
        foreach (var item in shopItems)
        {
            item.purchaseButton.interactable = (currentCoins >= item.costPerItem);
        }
    }

    private void OnShopItemPressed(ShopItem item)
    {
        currentItemForPurchase = item;
        purchaseConfirmationPanel.gameObject.SetActive(true);

        // ▼▼▼ 変更点: 説明文をUIにセットする ▼▼▼
        if (itemDescriptionText != null)
        {
            itemDescriptionText.text = currentItemForPurchase.itemDescription;
        }

        quantitySlider.minValue = 1;
        int maxQuantity = (item.costPerItem > 0) ? (currentCoins / item.costPerItem) : int.MaxValue;
        quantitySlider.maxValue = (maxQuantity > 0) ? maxQuantity : 1; 
        quantitySlider.value = 1;

        UpdateTotalCostText();
        activePanelAnimation = StartCoroutine(AnimatePanel(purchaseConfirmationPanel, item.purchaseButton.transform, true));
    }

    private void UpdateTotalCostText()
    {
        if (currentItemForPurchase == null) return;
        SoundSEManager.Instance.PlaySliderChangeSound();
        int quantity = (int)quantitySlider.value;
        int totalCost = quantity * currentItemForPurchase.costPerItem;
        totalCostText.text = $"購入数: {quantity}個 / 合計: {totalCost}コイン";
    }

    private void OnConfirmPurchase()
    {
        int quantity = (int)quantitySlider.value;
        int totalCost = quantity * currentItemForPurchase.costPerItem;

        if (currentCoins >= totalCost)
        {
            SaveAndUpdateCoins(currentCoins - totalCost);

            GrantPurchasedItems(currentItemForPurchase.itemType, quantity);

            StartCoroutine(AnimatePanel(purchaseConfirmationPanel, currentItemForPurchase.purchaseButton.transform, false, () =>
            {
                StartCoroutine(CloseSequence(coinShopInfo));
            }));
        }
    }

    private void GrantPurchasedItems(ItemType type, int quantity)
    {
        string keyToUpdate = "";
        switch (type)
        {
            case ItemType.ContinueTicket: keyToUpdate = ContinueKey; break;
            case ItemType.GatyaTicket: keyToUpdate = GatyaKey; break;
            case ItemType.Stamina: keyToUpdate = StaminaKey; break;
        }
        SoundSEManager.Instance.PlayBuyItemSound();

        if (!string.IsNullOrEmpty(keyToUpdate))
        {
            int currentAmount = PlayerPrefs.GetInt(keyToUpdate, 0);
            PlayerPrefs.SetInt(keyToUpdate, currentAmount + quantity);
            PlayerPrefs.Save();
            Debug.Log($"{keyToUpdate}を{quantity}個追加。合計: {currentAmount + quantity}個");
        }
    }

    private void OnCancelPurchase()
    {
        StartCoroutine(AnimatePanel(purchaseConfirmationPanel, currentItemForPurchase.purchaseButton.transform, false));
    }

    #endregion

    #region アニメーション
    private IEnumerator AnimatePanel(RectTransform panel, Transform targetTransform, bool opening, System.Action onComplete = null)
    {
        if (opening)
        {
            panel.gameObject.SetActive(true);
            panel.position = targetTransform.position;
            panel.localScale = new Vector3(0.1f, 0.1f, 1f);

            float duration1 = 0.3f;
            float timer = 0f;
            Vector2 startPos = panel.anchoredPosition;
            Vector3 startScale = panel.localScale;
            Vector3 targetScale1 = new Vector3(1f, 0.1f, 1f);

            while (timer < duration1)
            {
                float progress = timer / duration1;
                float easeInCurve = progress * progress;
                panel.anchoredPosition = Vector2.Lerp(startPos, Vector2.zero, progress);
                panel.localScale = Vector3.Lerp(startScale, targetScale1, easeInCurve);
                timer += Time.deltaTime;
                yield return null;
            }
            panel.anchoredPosition = Vector2.zero;
            panel.localScale = targetScale1;

            float duration2 = 0.15f;
            timer = 0f;
            Vector3 startScale2 = panel.localScale;

            while (timer < duration2)
            {
                float progress = timer / duration2;
                panel.localScale = Vector3.Lerp(startScale2, Vector3.one, progress);
                timer += Time.deltaTime;
                yield return null;
            }
            panel.localScale = Vector3.one;
        }
        else
        {
            float duration2 = 0.15f;
            float timer = 0f;
            Vector3 startScale2 = panel.localScale;
            Vector3 targetScale1 = new Vector3(1f, 0.1f, 1f);

            while (timer < duration2)
            {
                float progress = timer / duration2;
                panel.localScale = Vector3.Lerp(startScale2, targetScale1, progress);
                timer += Time.deltaTime;
                yield return null;
            }
            panel.localScale = targetScale1;

            float duration1 = 0.3f;
            timer = 0f;
            Vector2 startPos = panel.anchoredPosition;
            RectTransform targetRect = targetTransform.GetComponent<RectTransform>();
            Vector2 endPos = targetRect.anchoredPosition;
            Vector3 startScale = panel.localScale;
            Vector3 endScale = new Vector3(0.1f, 0.1f, 1f);

            while (timer < duration1)
            {
                float progress = timer / duration1;
                float easeOutCurve = 1 - (1 - progress) * (1 - progress);
                panel.anchoredPosition = Vector2.Lerp(startPos, endPos, progress);
                panel.localScale = Vector3.Lerp(startScale, endScale, easeOutCurve);
                timer += Time.deltaTime;
                yield return null;
            }

            panel.gameObject.SetActive(false);
        }

        activePanelAnimation = null;
        onComplete?.Invoke();
    }
    #endregion
}