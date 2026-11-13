using UnityEngine;
using UnityEngine.Playables;

public class DirectorStarter : MonoBehaviour
{
    [SerializeField] private PlayableDirector _director;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(_director.state != PlayState.Playing)
        {
            _director.Play();
        }
    }
    public void StartCutsceneByRef(PlayableAsset cutscene)
    {
        _director.playableAsset = cutscene;
        _director.Play();
    }
}
