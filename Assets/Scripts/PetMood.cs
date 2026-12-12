
using UnityEngine;
using UnityEngine.UI;

public class PetMood : MonoBehaviour
{
    [Header("Изображение персонажа")]
    [SerializeField] private Image characterImage;

    [Header("Спрайты эмоций")]
    [SerializeField] private Sprite afk;
    [SerializeField] private Sprite cry;
    [SerializeField] private Sprite cute;
    [SerializeField] private Sprite sad;
    [SerializeField] private Sprite sleep;
    [SerializeField] private Sprite smile;

    [Header("Характеристики")]
    [SerializeField] private PetStats petStats;

    private void Update()
    {
        if (petStats == null || characterImage == null)
            return;

        UpdateEmotion();
    }

    private void UpdateEmotion()
    {
        if (petStats.health < 100f)
        {
            characterImage.sprite = sad;
        }
        else if (petStats.mood < 20f)
        {
            characterImage.sprite = cry;
        }
        else
        {
            characterImage.sprite = afk;
        }
    }
    public void SetAfk()
    {
        characterImage.sprite = afk;
    }

    public void SetSleep()
    {
        characterImage.sprite = sleep;
    }

    public void SetSmile()
    {
        characterImage.sprite = smile;
    }

    public void SetCute()
    {
        characterImage.sprite = cute;
    }
}
