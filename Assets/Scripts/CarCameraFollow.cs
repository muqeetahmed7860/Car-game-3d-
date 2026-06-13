using UnityEngine;

public class CarCameraFollow : MonoBehaviour
{
    public Transform target; // Car ka Transform drag karo
    public Vector3 offset = new Vector3(0f, 5f, -10f); // Camera ka position car ke piche
    public float smoothSpeed = 0.125f; // Position smoothness
    public float rotationSmooth = 5f;  // Rotation smoothness

    void LateUpdate()
    {
        if (target == null) return;

        // Desired position car ke piche
        Vector3 desiredPosition = target.position + target.TransformDirection(offset);

        // Smooth position
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // Smooth rotation (camera always looks forward in car's direction)
        Quaternion desiredRotation = Quaternion.LookRotation(target.position - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationSmooth * Time.deltaTime);
    }
}
