using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StoryData 
{
    // Start is called before the first frame update
    private const string KeyOpenStoryScene = "StorySceneDone";

    void Start()
    {

    }
    public void ResetStoryDone()
    {
        PlayerPrefs.SetInt(KeyOpenStoryScene, 0);
        PlayerPrefs.Save();
    }
    public bool IsStoryDone()
    {
        return PlayerPrefs.GetInt(KeyOpenStoryScene, 0) == 1;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
