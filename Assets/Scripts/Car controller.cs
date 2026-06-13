using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    public WheelCollider frontrightwheelcollider;
    public WheelCollider backrightwheelcollider;
    public WheelCollider frontleftwheelcollider;
    public WheelCollider backleftwheelcollider;

    public Transform frontrightwheelTransform;
    public Transform backrightwheelTransform; 
    public Transform frontleftwheelTransform; 
    public Transform backleftwheelTransform; 
    
    public float motorForce=100f;
    public float steeringAngle=30f; 
    public float brakeForce = 1000f;

     float verticalInput;
     float horizontalInput; 
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Motorforce();
        updateWheels();
        GetInput();
        steering();
        ApplyBrakes();
    }
    void GetInput()
    {
        verticalInput= Input.GetAxis("Vertical");
        horizontalInput= Input.GetAxis("Horizontal");
    }
    void ApplyBrakes()
    {
        if (Input.GetKey(KeyCode.Space))
        {
        frontrightwheelcollider.brakeTorque = brakeForce;
        backrightwheelcollider.brakeTorque = brakeForce;
        frontleftwheelcollider.brakeTorque = brakeForce;
        backleftwheelcollider.brakeTorque = brakeForce;
        }
        else
        {
           frontrightwheelcollider.brakeTorque = 0f;
        backrightwheelcollider.brakeTorque = 0f;
        frontleftwheelcollider.brakeTorque = 0f;
        backleftwheelcollider.brakeTorque = 0f; 
        }
       
    }
    void Motorforce()
    {
        frontrightwheelcollider.motorTorque = motorForce *verticalInput ;
        frontleftwheelcollider.motorTorque = motorForce * horizontalInput;
    }  
    void steering()
    {
        frontrightwheelcollider.steerAngle = steeringAngle*horizontalInput;
        frontleftwheelcollider.steerAngle = steeringAngle*horizontalInput;
    }
    void updateWheels()
    {
        Rotatewheel(frontrightwheelcollider,frontrightwheelTransform );
        Rotatewheel(backrightwheelcollider,backrightwheelTransform );
        Rotatewheel(frontleftwheelcollider,frontleftwheelTransform );
        Rotatewheel(backleftwheelcollider,backleftwheelTransform );
    }
  
    void Rotatewheel(WheelCollider wheelCollider,Transform transform)
    {
        Vector3 pos;
        Quaternion rot; 
        wheelCollider.GetWorldPose(out pos,out rot);
        transform.position = pos;
        transform.rotation = rot;

    }
}
