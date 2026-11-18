using UnityEngine;
using UnityEngine.Playables;

public class Trigger : MonoBehaviour
{
    [SerializeField] private DirectorStarter directorStarter;
    [SerializeField] private int cutsceneToPlay;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Ball")) return;
        directorStarter.StartCutsceneByIndex(cutsceneToPlay);
    }
}
