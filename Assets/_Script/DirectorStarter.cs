using UnityEngine;
using UnityEngine.Playables;

public class DirectorStarter : MonoBehaviour
{
    [SerializeField] private PlayableDirector _director;
    void OnTriggerEnter2D(Collider2D collision)
    {
        _director.Play();
    }
}
