using UnityEngine;
using UnityEngine.UIElements;

public class CameraScript : MonoBehaviour
{
    public Transform PlayerPosit;
    void Start()
    {
        
    }

    
    void Update()
    {
        transform.position = PlayerPosit.position + new Vector3(1, 2, -5);
    }
}
