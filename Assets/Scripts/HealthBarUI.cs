using UnityEngine;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private PetStats petStats;
    [SerializeField] private RectTransform healthFill;

    private float maxWidth = 300f;

    private void Update()
    {
        if (petStats == null || healthFill == null) return;

        float fillPercent = petStats.health / 100f;

        healthFill.sizeDelta = new Vector2(
            maxWidth * fillPercent,
            healthFill.sizeDelta.y
        );
    }
}
