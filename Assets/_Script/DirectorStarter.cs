using UnityEngine;
using UnityEngine.Playables;

public class DirectorStarter : MonoBehaviour
{
    [SerializeField] private PlayableDirector _director;

    [SerializeField] private PlayableAsset[] _playableAssets;
    [SerializeField] private double _cut1 = 0.0f;
    [SerializeField] private double _cut2 = 0.0f;
    [SerializeField] private double _cut3 = 0.0f;

    private bool cut1pause = false;
    private bool cut2pause = false;
    private bool cut3pause = false;

    public bool _shouldContinue = false;    //collider cut1 will set this to true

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
            _director.time = 0.0f; // Reset the director's time to the beginning
            _director.playableAsset = _playableAssets[index];
            _director.Play();
        }
    }
    
    public void Update()
    {
        Debug.Log(_director.state);
        if(_director.state == PlayState.Playing && _director.time >= _cut1 && !cut1pause)
        {
            Debug.Log("Pausing at time: " + _cut1);
            _director.time = _cut1;
            //_director.Pause();
            _director.playableGraph.GetRootPlayable(0).Pause();
            _director.Evaluate();
            cut1pause = true;
        }
        
        if(cut1pause && _shouldContinue)
        {
            _director.playableGraph.GetRootPlayable(0).Play();
            _shouldContinue = false;
            Debug.Log("resuming" + _director.state);
        }

    }
}
