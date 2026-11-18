using UnityEngine;
using UnityEngine.Playables;

public class DirectorStarter : MonoBehaviour
{
    [SerializeField] private PlayableDirector _director;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(!collision.CompareTag("Player")) return;

        if(_director.state != PlayState.Playing)
        {
            Debug.Log(collision.gameObject.name);
            Debug.Log("Started cutscene");
            _director.Play();
        }
    }
    public void StartCutsceneByRef(PlayableAsset cutscene)
    {
        _director.playableAsset = cutscene;
        _director.Play();
    }
}
