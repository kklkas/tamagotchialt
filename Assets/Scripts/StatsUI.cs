using UnityEngine;

public class StatsUI : MonoBehaviour
{
    [Header("Характеристики")]
    [SerializeField] private PetStats petStats;

    [Header("Заполнение полосок")]
    [SerializeField] private RectTransform healthFill;
    [SerializeField] private RectTransform moodFill;
    [SerializeField] private RectTransform hungerFill;

    [Header("Ширина полосок")]
    [SerializeField] private float maxWidth = 500f;

    private void Update()
    {
        if (petStats == null) return;

        UpdateBar(healthFill, petStats.health);
        UpdateBar(moodFill, petStats.mood);
        UpdateBar(hungerFill, petStats.hunger);
    }

    private void UpdateBar(RectTransform fill, float value)
    {
        if (fill == null) return;

        float percent = value / 100f;

        fill.sizeDelta = new Vector2(
            maxWidth * percent,
            fill.sizeDelta.y
        );
    }
}
