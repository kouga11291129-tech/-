using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;
using System.Threading;
using System;

public class MenuTutorialTypeWriter : MonoBehaviour
{
    [SerializeField] private Text targetText;
    [SerializeField] private float charDelay = 0.05f;

    private bool _isTyping;
    private string _currentFullText = "";
    private CancellationTokenSource _cts;

    
    public bool IsTyping => _isTyping;

    public async UniTask PlayAsync(string text, CancellationToken token)
    {
        CancelCurrent();
        
        _cts = CancellationTokenSource.CreateLinkedTokenSource(token);
        
        _currentFullText = text;
        _isTyping = true;
        targetText.text = "";

        int currentLength = 0;

        try
        {
            while (currentLength < text.Length)
            {
                if (!_isTyping) break;

                currentLength++;
                targetText.text = text.Substring(0, currentLength);

                await UniTask.Delay(TimeSpan.FromSeconds(charDelay), cancellationToken: _cts.Token);
            }
        }
        finally
        {
            targetText.text = _currentFullText;
            _isTyping = false;
            DisposeCts();
        }
    }
    public void Skip()
    {
        if (_isTyping)
        {
            _isTyping = false; 
            if (targetText != null)
            {
                targetText.text = _currentFullText;
            }
            CancelCurrent();
        }
    }

    private void CancelCurrent()
    {
        if (_cts != null)
        {
            _cts.Cancel();
            DisposeCts();
        }
    }

    public void Clear()
    {
        targetText.text = "";
        _isTyping = false;
    }

    private void DisposeCts()
    {
        if (_cts != null)
        {
            _cts.Dispose();
            _cts = null;
        }
    }
}