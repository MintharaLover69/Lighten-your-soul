using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Animations;

public class Sec12_CutSceneController : MonoBehaviour
{
    public bool introSequence;
    [SerializeField] private Animator introAnimator;

    [SerializeField] private PlayableGraph graph;
    [SerializeField] private AnimationClip clip;
    [SerializeField] private AnimationClipPlayable clipPlayable;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Create and name the graph.
        graph = PlayableGraph.Create("ControlTiming");

        var output = AnimationPlayableOutput.Create(graph, "Animation", GetComponent<Animator>());

        // Wrap the clip in a playable.
        clipPlayable = AnimationClipPlayable.Create(graph, clip);

        // Connect the Playable to an output.
        output.SetSourcePlayable(clipPlayable);

        // Play the graph.
        graph.Play();

        // Pause the clip playable. This stops time from progressing automatically.
        clipPlayable.Pause();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //intro sequnce plays
        if (collision.CompareTag("Player") && introSequence)
        {
            //introAnimator.SetBool("PlayAnim", true);
            clipPlayable.Play();
            Debug.Log("Played");
        }
        //outro sequence plays
        else if (collision.CompareTag("Player") && !introSequence)
        {

        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && introSequence)
        {
            //introAnimator.SetBool("PlayAnim", false);
            clipPlayable.Pause();
            Debug.Log("Paused");

        }
        else if (collision.CompareTag("Player") && !introSequence)
        {

        }
    }

    void OnDisable()
    {
        // Destroy all Playables and Outputs created by the graph.
        graph.Destroy();
    }
}
