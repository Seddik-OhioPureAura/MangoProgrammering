using UnityEngine;
using UnityEngine.InputSystem;
public class MovingThing : MonoBehaviour
{
    [SerializeField] private InputActionReference controls;
    private float speed = 5;
    private float speedx = 0;
    private float speedy = 0;
    [SerializeField] private float Smoothness;
    void Start()
    {
                        
    }

    
    void Update()
    {
        Vector2 moveInfo = controls.action.ReadValue<Vector2>();
        
        moveInfo *= speed * Time.deltaTime;

        speedx = Mathf.Lerp(speedx, moveInfo.x, Smoothness * Time.deltaTime);
        speedy = Mathf.Lerp(speedy, moveInfo.y, Smoothness * Time.deltaTime);
        
        transform.Translate(speedx, 0, speedy);

    }
}
