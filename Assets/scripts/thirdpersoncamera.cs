using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;        
    public float distance = 5f;
    public float height = 2f;
    public float sensitivity = 3f;

    private float yaw = 0f;
    private float pitch = 15f;

    void LateUpdate()
    {
        yaw   += Input.GetAxis("Mouse X") * sensitivity;
        pitch -= Input.GetAxis("Mouse Y") * sensitivity;
        pitch  = Mathf.Clamp(pitch, -10f, 60f);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 offset = rotation * new Vector3(0, 0, -distance);
        transform.position = target.position + Vector3.up * height + offset;
        transform.LookAt(target.position + Vector3.up * height);
    }
}
