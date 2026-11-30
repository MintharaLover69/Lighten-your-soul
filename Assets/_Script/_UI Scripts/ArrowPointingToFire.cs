using UnityEngine;
using UnityEngine.Rendering;

public class ArrowPointingToFire : MonoBehaviour
{
    [SerializeField] private GameObject arrow;
    [SerializeField] private Transform player;
    [SerializeField] private Transform campFire;
    [SerializeField] private Transform arrowImage;

    public GameManager manager;
    [SerializeField] private CutScene_Section1Manager section1Manager;
    private bool _hasPlayed = false;

    private void Start()
    {
        arrow.SetActive(false);
    }


    private void Update()
    {
        if (manager._firewoodCounter >= 5 && !section1Manager.forestUnlocked)
        {
            arrow.SetActive(true);
            Vector3 v = campFire.position - player.position;
            arrowImage.eulerAngles = new Vector3(0, 0, Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg);
            arrowImage.Rotate(0, 0, -90);
        }
        else if (section1Manager.forestUnlocked && !_hasPlayed)
        {
            _hasPlayed = true;
            arrow.SetActive(false);
        }
    }
}
