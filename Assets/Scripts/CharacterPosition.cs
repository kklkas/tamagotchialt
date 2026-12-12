using UnityEngine;

public class CharacterPosition : MonoBehaviour
{
    [Header("Персонаж")]
    [SerializeField] private RectTransform character;

    [Header("Положение в комнатах")]
    [SerializeField] private Vector2 bedroomPosition;
    [SerializeField] private Vector2 kitchenPosition;

    public void SetBedroomPosition()
    {
        character.anchoredPosition = bedroomPosition;
    }

    public void SetKitchenPosition()
    {
        character.anchoredPosition = kitchenPosition;
    }
}
