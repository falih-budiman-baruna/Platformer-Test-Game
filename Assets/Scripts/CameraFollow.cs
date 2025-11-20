using UnityEngine;

public class Camera : MonoBehaviour
{
    public Transform target; //target that the camera is following
    public Vector3 offset;




    // Update is called once per frame
    void Update()
    {
        transform.position = target.position + offset; //tracks position transform of target with set offset
        
    }
}
