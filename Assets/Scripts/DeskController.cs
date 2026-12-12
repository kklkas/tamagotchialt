using UnityEngine;

public class DeskController : MonoBehaviour
{
    [SerializeField] private GameObject deskPanel;

    public void OpenDeskPanel()
    {
        deskPanel.SetActive(true);
    }

    public void CloseDeskPanel()
    {
        deskPanel.SetActive(false);
    }
}
