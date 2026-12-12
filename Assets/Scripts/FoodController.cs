using UnityEngine;

public class FoodController : MonoBehaviour
{
    [Header("Окно кормления")]
    [SerializeField] private GameObject foodPanel;

    [Header("Характеристики персонажа")]
    [SerializeField] private PetStats petStats;

    [Header("Эмоции персонажа")]
    [SerializeField] private CharacterEmotionController emotionController;

    [Header("Восстановление сытости")]
    [SerializeField] private float saladValue = 10f;
    [SerializeField] private float soupValue = 15f;
    [SerializeField] private float teaValue = 3f;

    [Header("Лечение")]
    [SerializeField] private float soupHealing = 15f;

    public void OpenFoodPanel()
    {
        foodPanel.SetActive(true);
    }

    public void CloseFoodPanel()
    {
        foodPanel.SetActive(false);
    }

    public void EatSalad()
    {
        Feed(saladValue);
    }

    public void EatSoup()
    {
        Feed(soupValue);
        petStats.ChangeHealth(soupHealing);

        if (emotionController != null)
            emotionController.Heal();
    }

    public void DrinkTea()
    {
        Feed(teaValue);
    }

    private void Feed(float foodValue)
    {
        petStats.ChangeHunger(foodValue);

        if (emotionController != null)
            emotionController.ShowHappy();

        CloseFoodPanel();
    }
}
