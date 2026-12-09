
using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    [SerializeField] private InteractType interactType;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (UiManager.Instance != null)
            {
                UiManager.Instance.ShowInteractButton();
                UiManager.Instance.GetInteractObjectInstance(this);
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (UiManager.Instance != null)
            {
                UiManager.Instance.HideInteractButton();
            }
        }
    }

    private void TouchDoor()
    {
        Door door = GetComponentInChildren<Door>();
        door.HandleDoorOpen();
    }

    private void TouchButton()
    {
        SwitchButton switchButton = GetComponentInChildren<SwitchButton>();
        switchButton.HandleMovePlatform();
    }

    public void HandleInteract()
    {
        switch (interactType)
        {
            case InteractType.Door:
                TouchDoor();
                break;
            case InteractType.Button:
                TouchButton();
                break;
        }
    }


}
