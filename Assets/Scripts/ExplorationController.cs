using System.Collections;
using UnityEngine;

public class ExplorationController : MonoBehaviour
{
    [Header("Персонаж")]
    [SerializeField] private GameObject character;
    [SerializeField] private CharacterEmotionController emotionController;
    [SerializeField] private SleepController sleepController;

    [Header("Исследование")]
    [SerializeField] private float explorationDuration = 30f;

    [Range(0f, 100f)]
    [SerializeField] private float injuryChance = 30f;

    public bool IsExploring { get; private set; }

    public void StartExploration()
    {
        if (IsExploring)
            return;

        if (sleepController != null && sleepController.IsSleeping)
            return;

        StartCoroutine(Explore());
    }

    private IEnumerator Explore()
    {
        IsExploring = true;
        character.SetActive(false);

        yield return new WaitForSeconds(explorationDuration);

        character.SetActive(true);

        float randomValue = Random.Range(0f, 100f);

        if (randomValue < injuryChance)
        {
            emotionController.SetInjured();
        }

        IsExploring = false;
    }
}
