using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;

public class ArrowMoving : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    [SerializeField] private Animator animator;

    [Header("Goop Trail")]
    [SerializeField] private GameObject goopTrail;
    [SerializeField] private GameObject creature;
    [SerializeField] private GameObject ballWant;
    [SerializeField] private GameObject cutscene3;
    [SerializeField] private GameObject kidSign;

    private int AnimationCount = 0;

    private void Start()
    {
        GameManager.FindAnyObjectByType<GameManager>();
        cutscene3.SetActive(false);
        kidSign.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && gameManager.cutSceneOver && AnimationCount < 1)
        {
            //Debug.Log("Trigger entered");

            animator.SetTrigger("TurnTheArrow");

            //Debug.Log("Arrow show move");
            goopTrail.SetActive(true);
            creature.SetActive(false);
            ballWant.SetActive(false);
            cutscene3.SetActive(true);
            kidSign.SetActive(true);
            AnimationCount++;
        }
    }
}
