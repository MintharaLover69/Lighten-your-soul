using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FireMenu : MonoBehaviour
{
    [SerializeField] private CutScene_Section1Manager _section1;

    [Header("Fire Menu")]
    [SerializeField] private TextMeshProUGUI _firewoodCounter;
    [SerializeField] private Button _lightHouseStar;
    [SerializeField] private Button _forestStar;

    [SerializeField] private Image _lightHouseImage;
    [SerializeField] private Image _forestImage;

    [SerializeField] private GameManager gameManager;

    [SerializeField] private Color _normalColor;
    [SerializeField] private Color _disabledColor;

    [Header("Barriers")]
    [SerializeField] private GameObject forestBarrier;
    [SerializeField] private GameObject lightHouseBarrier;


    private bool forestUnlocked = false;
    private bool lightHouseUnlocked = false;

    void Start()
    {
        forestUnlocked = false;
        lightHouseUnlocked = false;

        _forestStar.interactable = false;
        _lightHouseStar.interactable = false;
    }
    void OnEnable()
    {
        _firewoodCounter.text = gameManager.FireWoodCounter.ToString();
    }
    public void UnlockForest()
    {
        if (gameManager.FireWoodCounter >= 5)
        {
            _forestStar.interactable = false;
            forestUnlocked = true;
            gameManager.FireWoodCounter -= 5;

            _section1.ForestBarrier();
        }
    }
    public void UnlockLighthouse()
    {
        if (gameManager.FireWoodCounter >= 15)
        {
            _lightHouseStar.interactable = false;
            lightHouseUnlocked = true;
            gameManager.FireWoodCounter -= 15;

            _section1.LightHouseBarrier();
        }
    }

    private void Update()
    {
        if (gameManager.FireWoodCounter >= 5 && !forestUnlocked)
        {
            _forestStar.interactable = true;
            _forestImage.color = _normalColor;

        }
        else if (!forestUnlocked)
        {
            _forestStar.interactable = false;
            _forestImage.color = _disabledColor;
        }

        if (gameManager.FireWoodCounter >= 15 && !lightHouseUnlocked)
        {
            _lightHouseStar.interactable = true;
            _lightHouseImage.color = _normalColor;
        }
        else if (!lightHouseUnlocked)
        {
            _lightHouseStar.interactable = false;
            _lightHouseImage.color = _disabledColor;
        }

    }

}
