using UnityEngine;
using UnityEngine.InputSystem;

public class Camerarot : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;
    [SerializeField] private InputActionReference controls;
    [SerializeField] private float rotSpeed;
    [SerializeField] private float smoothie;
    Vector2 angles = new Vector2(0f, 0f);

    void Update()
    {
        Cursor.lockState = CursorLockMode.Locked;

        Vector2 input = controls.action.ReadValue<Vector2>();
        input *= rotSpeed;
        
        
        angles.y += input.x;
        angles.x -= input.y;    
        angles.x = Mathf.Clamp(angles.x, -10, 90);
        

        Vector3 rotation = new Vector3(angles.x, angles.y);
        Vector3 playerRot = new Vector3(0f, angles.y, 0f);

        transform.rotation = Quaternion.Euler(rotation);
        playerTransform.transform.rotation = Quaternion.Euler(playerRot);
        
        Vector3 Newposit = transform.position;
        transform.position = Vector3.Lerp(transform.position, playerTransform.position, smoothie * Time.deltaTime);
        
    }
}
