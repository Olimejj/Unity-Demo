using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform toFollow;
    public float zoff;
    public float yoff;
    public float slew;

    // Update is called once per frame
    void Update()
    {
        Vector3 newPosition = toFollow.position - toFollow.forward * zoff;
        newPosition.y += yoff;
        this.transform.position = newPosition;

        Quaternion newRotation = Quaternion.LookRotation(toFollow.position - this.transform.position);
        this.transform.rotation = Quaternion.Slerp(this.transform.rotation, newRotation, slew);
        
    }
}
