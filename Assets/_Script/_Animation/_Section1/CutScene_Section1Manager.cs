using UnityEngine;

public class CutScene_Section1Manager : MonoBehaviour
{
    public bool forestUnlocked = false;

    [SerializeField] private CamMovement _cam;

    [SerializeField] private RealUIManager _realUIManager;

    [Header("Animators")]
    [SerializeField] private BarrierAnim _forestAnim;
    [SerializeField] private BarrierAnim _lightHouseAnim;



    public void ForestBarrier()
    {
        forestUnlocked = true;
        _realUIManager.NoUI();
        _realUIManager.gameUIPanel.SetActive(false);
        _cam.followPlayer = false;
        _cam.showForestWall = true;

        _forestAnim.playAnim = true;

        Invoke("BackToPlayer", 5f);
    }

    public void LightHouseBarrier()
    {
        _realUIManager.NoUI();
        _realUIManager.gameUIPanel.SetActive(false);
        _cam.followPlayer = false;
        _cam.showLightHouseWall = true;

        _lightHouseAnim.playAnim = true;

        Invoke("BackToPlayer", 5f);
    }

    private void BackToPlayer()
    {
        _realUIManager.FireMenu();
        _realUIManager.gameUIPanel.SetActive(true);
        _cam.followPlayer = true;
        _cam.showForestWall = false;
        _cam.showLightHouseWall = false;

        _lightHouseAnim.playAnim = false;
        _forestAnim.playAnim = false;
    }

}
