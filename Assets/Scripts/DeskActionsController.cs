using UnityEngine;

public class DeskActionsController : MonoBehaviour
{
    [Header("Окно действий")]
    [SerializeField] private GameObject deskPanel;

    [Header("Характеристики персонажа")]
    [SerializeField] private PetStats petStats;

    [Header("Эмоции персонажа")]
    [SerializeField] private CharacterEmotionController emotionController;

    [Header("Чтение")]
    [SerializeField] private float readMood = 15f;
    [SerializeField] private float readHunger = -5f;

    [Header("Уборка")]
    [SerializeField] private float cleanMood = 5f;
    [SerializeField] private float cleanHunger = -3f;

    [Header("Рисование")]
    [SerializeField] private float drawMood = 20f;
    [SerializeField] private float drawHunger = -5f;

    public void ReadBook()
    {
        petStats.ChangeMood(readMood);
        petStats.ChangeHunger(readHunger);

        emotionController.ShowHappy();

        CloseDeskPanel();
    }

    public void CleanDesk()
    {
        petStats.ChangeMood(cleanMood);
        petStats.ChangeHunger(cleanHunger);

        CloseDeskPanel();
    }

    public void Draw()
    {
        petStats.ChangeMood(drawMood);
        petStats.ChangeHunger(drawHunger);

        emotionController.ShowHappy();

        CloseDeskPanel();
    }

    private void CloseDeskPanel()
    {
        deskPanel.SetActive(false);
    }
}
