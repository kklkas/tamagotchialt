using UnityEngine;
using UnityEngine.UI;

public class CharacterEmotionController : MonoBehaviour
{
    [Header("Изображение персонажа")]
    [SerializeField] private Image characterImage;

    [Header("Спрайты эмоций")]
    [SerializeField] private Sprite afkSprite;
    [SerializeField] private Sprite happySprite;
    [SerializeField] private Sprite cuteSprite;
    [SerializeField] private Sprite painSprite;
    [SerializeField] private Sprite sadSprite;

    [Header("Характеристики")]
    [SerializeField] private PetStats petStats;

    [Header("Длительность эмоций")]
    [SerializeField] private float happyDuration = 5f;
    [SerializeField] private float cuteDuration = 4f;

    [Header("Порог эмоций")]
    [SerializeField] private float lowStatThreshold = 45f;

    private float emotionTimer = 0f;

    private bool isInjured = false;
    private bool isHappy = false;
    private bool isCute = false;

    private void Start()
    {
        RefreshEmotion();
    }

    private void Update()
    {
        if (isHappy || isCute)
        {
            emotionTimer -= Time.deltaTime;

            if (emotionTimer <= 0f)
            {
                isHappy = false;
                isCute = false;
            }
        }

        RefreshEmotion();
    }

    public void ShowHappy()
    {
        if (isInjured || HasLowHealth()) return;

        isHappy = true;
        isCute = false;
        emotionTimer = happyDuration;

        RefreshEmotion();
    }

    public void ShowCute()
    {
        if (isInjured || isHappy || isCute) return;
        if (petStats == null) return;
        if (HasLowHealth()) return;

        if (petStats.hunger < lowStatThreshold ||
            petStats.mood < lowStatThreshold)
            return;

        isCute = true;
        emotionTimer = cuteDuration;

        RefreshEmotion();
    }

    public void SetInjured()
    {
        isInjured = true;
        isHappy = false;
        isCute = false;

        RefreshEmotion();
    }

    public void Heal()
    {
        isInjured = false;
        RefreshEmotion();
    }

    private bool HasLowHealth()
    {
        return petStats != null &&
               petStats.health < lowStatThreshold;
    }

    public void RefreshEmotion()
    {
        if (characterImage == null) return;

        if (isInjured || HasLowHealth())
        {
            characterImage.sprite = painSprite;
        }
        else if (petStats != null &&
                 (petStats.hunger < lowStatThreshold ||
                  petStats.mood < lowStatThreshold))
        {
            characterImage.sprite = sadSprite;
        }
        else if (isHappy)
        {
            characterImage.sprite = happySprite;
        }
        else if (isCute)
        {
            characterImage.sprite = cuteSprite;
        }
        else
        {
            characterImage.sprite = afkSprite;
        }
    }
}
