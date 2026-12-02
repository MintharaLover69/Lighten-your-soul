using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FireMenu : MonoBehaviour
{
    [SerializeField] private CutScene_Section1Manager _section1;
    [SerializeField] private EndAnim _endAnim;

    [Header("Fire Menu")]
    [SerializeField] private TextMeshProUGUI _firewoodCounter;
    [SerializeField] private Button _lightHouseStar;
    [SerializeField] private Button _forestStar;

    [SerializeField] private Image _lightHouseImage;
    [SerializeField] private Image _forestImage;

    [SerializeField] private GameManager gameManager;

    [SerializeField] private Color _normalColor;
    [SerializeField] private Color _disabledColor;

    [SerializeField] private Button _lightHouseBTN;
    [SerializeField] private Button _forestBTN;

    [SerializeField] private Sprite _disabledImageFirst; // First disabled image for both buttons
    [SerializeField] private Sprite _disabledImageSecond; // Second disabled image for both buttons 
    [SerializeField] private Sprite _selectHover;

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

       _forestBTN.spriteState = new SpriteState
        {
           selectedSprite = _selectHover,
           highlightedSprite = _selectHover,
           disabledSprite = _disabledImageFirst
       };
        _lightHouseBTN.spriteState = new SpriteState
        {
            selectedSprite = _selectHover,
            highlightedSprite = _selectHover,
            disabledSprite = _disabledImageFirst
        };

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

            _forestBTN.spriteState = new SpriteState
            {
                selectedSprite = _selectHover,
                highlightedSprite = _selectHover,
                disabledSprite = _disabledImageSecond
            };

        }
    }
    public void UnlockLighthouse()
    {
        if (gameManager.FireWoodCounter >= 15)
        {
            _endAnim.lightHouseUnlocked = true;
            _lightHouseStar.interactable = false;
            lightHouseUnlocked = true;
            gameManager.FireWoodCounter -= 15;

            _section1.LightHouseBarrier();

            _lightHouseBTN.spriteState = new SpriteState
            {
                selectedSprite = _selectHover,
                highlightedSprite = _selectHover,
                disabledSprite = _disabledImageSecond
            };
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
