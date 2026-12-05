using UnityEngine;

public class CameraScript : MonoBehaviour
{
    
    void Start()
    {
        // To make the camera look at the origin
        Camera.main.transform.position = new Vector3(75f, 60f, 45f);
        Camera.main.transform.LookAt(Vector3.zero);
    }


    void Update()
    {
        
    }
}
