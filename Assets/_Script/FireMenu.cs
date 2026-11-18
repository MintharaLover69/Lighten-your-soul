using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FireMenu : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _firewoodCounter;
    [SerializeField] private Image _lightHouseStar;
    [SerializeField] private Image _forestStar;
    [SerializeField] private Color _disabledColor;
    [SerializeField] private Color _normalColor = Color.white;
    [SerializeField] private GameManager gameManager;

    [Header("Barriers")]
    [SerializeField] private GameObject forestBarrier;
    [SerializeField] private GameObject lightHouseBarrier;


    void Start()
    {
        _forestStar.color = _disabledColor;
        _lightHouseStar.color = _disabledColor;
    }
    void OnEnable()
    {
        _firewoodCounter.text = gameManager.FireWoodCounter.ToString();
    }
    public void UnlockForest()
    {
        if (gameManager.FireWoodCounter >= 5 && _forestStar.color != _normalColor)
        {
            gameManager.FireWoodCounter -= 5;
            _forestStar.color = _normalColor;
            forestBarrier.SetActive(false);
        }
    }
    public void UnlockLighthouse()
    {
        if (gameManager.FireWoodCounter >= 15 && _lightHouseStar.color != _normalColor)
        {
            gameManager.FireWoodCounter -= 15;
            _lightHouseStar.color = _normalColor;
            lightHouseBarrier.SetActive(false);
        }
    }
}
