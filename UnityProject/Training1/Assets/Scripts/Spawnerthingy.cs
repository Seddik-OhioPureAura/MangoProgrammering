using UnityEngine;
using UnityEngine.InputSystem;

public class Spawnerthingy : MonoBehaviour
{
    [SerializeField] private InputActionReference clicked;
    [SerializeField] private GameObject ball;
    private void onEnabled()
    {
        clicked.action.Enable();
        clicked.action.performed += onClicked;
    }
    private void onDisabled()
    {
        clicked.action.Disable();
        clicked.action.performed -= onClicked;
    }

   
    private void onClicked(InputAction.CallbackContext context)
    {
        Instantiate(ball);
        Debug.Log("Clicked!");
    }
}
