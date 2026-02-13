using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;
using System.Threading;
using System;

public class PayAfterTypewriter : MonoBehaviour
{
    [SerializeField] private GameObject rootObject;
    [SerializeField] private Text targetText;
    [SerializeField] private float typeSpeed = 0.2f;

    private Action _onTypeCharSound;

    public void Initialize(Action onTypeCharSound)
    {
        _onTypeCharSound = onTypeCharSound;
        if (rootObject != null) rootObject.SetActive(false);
    }

    public async UniTask ShowMessage(string message, CancellationToken token)
    {
        if (rootObject != null) rootObject.SetActive(true);
        if (targetText != null) targetText.text = "";

        foreach (char c in message)
        {
            if (targetText != null) targetText.text += c;
            _onTypeCharSound?.Invoke();
            await UniTask.Delay(TimeSpan.FromSeconds(typeSpeed), cancellationToken: token);
        }
    }

    public void Hide()
    {
        if (rootObject != null) rootObject.SetActive(false);
    }
}