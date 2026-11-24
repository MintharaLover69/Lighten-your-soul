using UnityEngine;
using UnityEngine.Playables;

public class Trigger : MonoBehaviour
{
    [SerializeField] private DirectorStarter directorStarter;
    [SerializeField] private int cutsceneToPlay;
    [SerializeField] private GameObject stupidBall;
    [SerializeField] private SpriteRenderer spriteRenderer;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Ball")) return;
        directorStarter.StartCutsceneByIndex(cutsceneToPlay);
        //destroy the ball that collided
        collision.gameObject.SetActive(false);
        spriteRenderer.sprite = null;
        Invoke("KillBall", 4.5f);
    }
    private void KillBall()
    {
        Destroy(stupidBall);
    }
}
