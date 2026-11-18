using UnityEngine;
using UnityEngine.Playables;

public class DirectorStarter : MonoBehaviour
{
    [SerializeField] private PlayableDirector _director;

    [SerializeField] private PlayableAsset[] _playableAssets;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(!collision.CompareTag("Player")) return;

        if(_director.state != PlayState.Playing)
        {
            _director.Play();
        }
    }
    public void StartCutsceneByIndex(int index)
    {
        //Check if the current playableAsset is done, and if the new one is not a repeat
        if(_director.time >= _director.duration && _director.playableAsset != _playableAssets[index])
        {
            _director.playableAsset = _playableAssets[index];
            _director.Play();
        }
    }
}
