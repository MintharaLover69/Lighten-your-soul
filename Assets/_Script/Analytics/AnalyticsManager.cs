using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Xasu;
using Xasu.HighLevel;

public class AnalyticsManager : MonoBehaviour
{
    async void Start()
    {
        await XasuTracker.Instance.Init();
        await CompletableTracker.Instance.Initialized("Lighten_your_soul", CompletableTracker.CompletableType.Game);
        await AccessibleTracker.Instance.Accessed(SceneManager.GetActiveScene().name, AccessibleTracker.AccessibleType.Area);
        SceneManager.sceneLoaded += SceneLoaded;
    }

    private void SceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AccessibleTracker.Instance.Accessed(scene.name, AccessibleTracker.AccessibleType.Area);
    }

    void Update()
    {
        
    }
}
