using UnityEngine;
using UnityEngine.Playables;

public class Trigger : MonoBehaviour
{
    [SerializeField] private DirectorStarter directorStarter;
    [SerializeField] private PlayableAsset cutsceneToPlay;
    private void OnTriggerEnter2D()
    {
        Debug.Log("67");
        //directorStarter.StartCutsceneByRef(cutsceneToPlay);
    }
}
