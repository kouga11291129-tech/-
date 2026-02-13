using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DailyMissionView : MonoBehaviour
{

    [SerializeField] private Button _dailyMissionOpenButton;
    // Start is called before the first frame update
    public event Action OnOpenDaily;
    void Start()
    {
        _dailyMissionOpenButton.onClick.AddListener(() => OnOpenDaily?.Invoke());
    }

    
}
