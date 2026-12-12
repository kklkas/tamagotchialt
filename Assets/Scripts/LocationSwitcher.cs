using UnityEngine;

public class LocationSwitcher : MonoBehaviour
{
    [Header("Фоны комнат")]
    [SerializeField] private GameObject bedroomBackground;
    [SerializeField] private GameObject kitchenBackground;

    [Header("Кнопки переключения комнат")]
    [SerializeField] private GameObject nextRoomButton;
    [SerializeField] private GameObject previousRoomButton;

    [Header("Кнопки спальни")]
    [SerializeField] private GameObject bedButton;
    [SerializeField] private GameObject bookButton;
    [SerializeField] private GameObject deskButton;

    [Header("Кнопки кухни")]
    [SerializeField] private GameObject foodButton;

    [Header("Всплывающие окна")]
    [SerializeField] private GameObject foodPanel;
    [SerializeField] private GameObject deskPanel;

    [Header("Положение персонажа")]
    [SerializeField] private CharacterPosition characterPosition;

    private bool isKitchen = false;

    private void Start()
    {
        UpdateLocation();
    }

    public void GoToKitchen()
    {
        isKitchen = true;
        UpdateLocation();
    }

    public void GoToBedroom()
    {
        isKitchen = false;
        UpdateLocation();
    }

    private void UpdateLocation()
    {
        bedroomBackground.SetActive(!isKitchen);
        kitchenBackground.SetActive(isKitchen);

        nextRoomButton.SetActive(!isKitchen);
        previousRoomButton.SetActive(isKitchen);

        if (bedButton != null)
            bedButton.SetActive(!isKitchen);

        if (bookButton != null)
            bookButton.SetActive(!isKitchen);

        if (deskButton != null)
            deskButton.SetActive(!isKitchen);

        if (foodButton != null)
            foodButton.SetActive(isKitchen);

        if (foodPanel != null)
            foodPanel.SetActive(false);

        if (deskPanel != null)
            deskPanel.SetActive(false);

        if (characterPosition != null)
        {
            if (isKitchen)
                characterPosition.SetKitchenPosition();
            else
                characterPosition.SetBedroomPosition();
        }
    }
}
