using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Cinemachine;

public class BounasStageManager : MonoBehaviour
{
    // Floating Joystickの参照を格納する変数
    public FloatingJoystick floatingJoystick; 

    // プレイヤーのRigidbody2Dコンポーネント
    private Rigidbody2D rb;
    
    // このスクリプトがアタッチされているオブジェクトのCollider2D
    private Collider2D playerCollider;

    // 取得したコインの数を格納する静的変数
    public static int coinNum = 0;
    private static int continueNum = 0;

    // AllBounasStageManagerへの参照
    public AllBounasStageManager allBounasStageManager;

    private bool isDeactivated = false;
    private bool isGameOver = false;

    // Y軸の速度調整用変数
    public float fallSpeedMultiplier = 2f;
    public float liftSpeedMultiplier = 0.5f;
    
    // プレイヤーの速度を一定の10に設定
    public float fixedMoveSpeed = 10f;

    // ゲームオーバー演出用変数
    public GameObject gameOverEffectPrefab;
    public CinemachineVirtualCamera virtualCamera;
    public TMP_Text gameOverText;

    // リザルト画面用UI
    public Image resultImage;
    public TMP_Text coinText;
    public Button returnButton;
    public Button continueButton;

    void Start()
    {
        SoundBGMManager.Instance.PlayBonusStageBGM();
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
        
        if (floatingJoystick == null)
        {
            floatingJoystick = FindObjectOfType<FloatingJoystick>();
        }
        
        if (playerCollider != null)
        {
            playerCollider.isTrigger = false;
        }

        // ゲームオーバー/リザルトUIを非表示にしておく
        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(false);
        }
        if (resultImage != null)
        {
            resultImage.gameObject.SetActive(false);
        }
        if (returnButton != null)
        {
            returnButton.gameObject.SetActive(false);
        }
        if (continueButton != null)
        {
            continueButton.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (isGameOver) return;

        float horizontalInput = floatingJoystick.Horizontal;
        Vector2 movement = new Vector2(horizontalInput * fixedMoveSpeed, rb.velocity.y);
        rb.velocity = movement;
        
        if (allBounasStageManager != null && !isDeactivated)
        {
            if (allBounasStageManager.objectToDeactivate == null || !allBounasStageManager.objectToDeactivate.activeSelf)
            {
                if (playerCollider != null)
                {
                    playerCollider.isTrigger = true;
                    Debug.Log("Player Collider isTrigger has been set to TRUE.");
                }
                isDeactivated = true;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isGameOver) return;

        if (other.CompareTag("Trap"))
        {
            isGameOver = true;
            StartCoroutine(GameOverSequence(this.transform.position));
        }
        else if (other.CompareTag("Coin"))
        {
            coinNum++;
            Debug.Log("Coin Count: " + coinNum);
            SoundSEManager.Instance.PlayRandomGetCoinClip();
            VibrationMng.ShortVibration();
            Destroy(other.gameObject);
        }
    }

    private IEnumerator GameOverSequence(Vector3 trapPosition)
    {
        rb.velocity = Vector2.zero;
        rb.isKinematic = true;
        
        if (gameOverEffectPrefab != null)
        {
            Instantiate(gameOverEffectPrefab, trapPosition, Quaternion.identity);
            SoundSEManager.Instance.PlayPlayerTouchTrapSound();
        }
        #if UNITY_IOS
        if (SystemInfo.supportsVibration)
        {
            Handheld.Vibrate();
        }
        #endif

        if (virtualCamera != null)
        {
            virtualCamera.Follow = null;
            virtualCamera.m_Lens.OrthographicSize = 3f;
        }

        yield return new WaitForSeconds(0.5f);

        // カメラのズームアウト
        if (virtualCamera != null)
        {
            virtualCamera.m_Lens.OrthographicSize = 10f;
        }
        SoundSEManager.Instance.PlayPlayerSkySound();

        // プレイヤーの消滅演出
        float timer = 0f;
        float duration = 2f;
        while (timer < duration)
        {
            float t = timer / duration;
            transform.rotation = Quaternion.Euler(0, 0, 360 * t * 2);
            float scale = Mathf.Lerp(1f, 0f, t);
            transform.localScale = new Vector3(scale, scale, scale);

            timer += Time.deltaTime;
            yield return null;
        }
        
        
        
        // ゲームオーバーテキストの表示
        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
            gameOverText.text = "";
            string gameOverString = "Game Over";
            
            for (int i = 0; i < gameOverString.Length; i++)
            {
                gameOverText.text += gameOverString[i];
                SoundSEManager.Instance.PlayStartGameSound();
                yield return new WaitForSeconds(0.1f);
            }
        }
        
        // リザルト画面の表示
        if (resultImage != null)
        {
            resultImage.gameObject.SetActive(true);
            SoundSEManager.Instance.PlayResultShowSound();
            PlayerPrefs.SetInt("CoinNum",coinNum);
            PlayerPrefs.Save();
            // コイン数のアニメーション表示を開始
            StartCoroutine(ShowCoinCount());
        }
    }
    
    /// <summary>
    /// コイン数をアニメーションで表示するコルーチン
    /// </summary>
    private IEnumerator ShowCoinCount()
    {
        int currentCoinCount = 0;
        float timer = 0f;
        float duration = 1.5f;
        
        // 最初の表示
        if (coinText != null)
        {
            coinText.text = "x" + currentCoinCount.ToString();
        }

        while (timer < duration)
        {
            // 時間の経過を0から1の値に変換
            float t = timer / duration;
            // 変化を滑らかにするためのカーブ（最初はゆっくり、徐々に早く）
            float easeT = t * t * t;

            // tの値に基づいて現在のコイン数を計算
            currentCoinCount = (int)Mathf.Lerp(0, coinNum, easeT);
            SoundSEManager.Instance.PlayIncreasingThingSound();
            
            if (coinText != null)
            {
                coinText.text = "x" + currentCoinCount.ToString();
            }
            
            timer += Time.deltaTime;
            yield return null;
        }

        // 最終的なコイン数に設定
        if (coinText != null)
        {
            coinText.text = "x" + coinNum.ToString();
        }

        // ボタンを出現させる
        if (returnButton != null)
        {
            returnButton.gameObject.SetActive(true);
        }
        if (continueButton != null &&continueNum < 1)
        {
            continueButton.gameObject.SetActive(true);
        }
        continueNum++;
    }
}