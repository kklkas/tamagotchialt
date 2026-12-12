using UnityEngine;

public class SleepController : MonoBehaviour
{
    [Header("Окно сна")]
    [SerializeField] private GameObject sleepPanel;

    [Header("Персонаж")]
    [SerializeField] private GameObject character;

    [Header("Характеристики")]
    [SerializeField] private PetStats petStats;

    [Header("Эмоции")]
    [SerializeField] private CharacterEmotionController emotionController;

    [Header("Исследование")]
    [SerializeField] private ExplorationController explorationController;

    [Header("Восстановление здоровья")]
    [SerializeField] private float healthRecovery = 20f;

    private bool isSleeping = false;

    public bool IsSleeping => isSleeping;

    private void Update()
    {
        if (isSleeping && petStats != null)
        {
            petStats.ChangeHealth(healthRecovery * Time.deltaTime);

            if (emotionController != null)
                emotionController.RefreshEmotion();
        }
    }

    public void StartSleeping()
    {
        if (isSleeping)
            return;

        if (explorationController != null &&
            explorationController.IsExploring)
            return;

        isSleeping = true;
        character.SetActive(false);
        sleepPanel.SetActive(true);
    }

    public void WakeUp()
    {
        if (!isSleeping)
            return;

        isSleeping = false;

        sleepPanel.SetActive(false);
        character.SetActive(true);

        if (emotionController != null)
            emotionController.RefreshEmotion();
    }
}
