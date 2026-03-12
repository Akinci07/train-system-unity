using UnityEngine;
using System.Collections;

public class TrainMotor : MonoBehaviour
{
    public TrainController controller;

    public float currentSpeed;
    public float maxSpeed = 100;
    public float acceleration = 10;
    public float brakeForce = 20;
    public float resistance = 2;

    void FixedUpdate()
    {
        currentSpeed += controller.throttle * acceleration * Time.fixedDeltaTime;

        currentSpeed -= controller.brake * brakeForce * Time.fixedDeltaTime;

        currentSpeed = Mathf.MoveTowards(currentSpeed, 0, resistance * Time.fixedDeltaTime);

        currentSpeed = Mathf.Clamp(currentSpeed, -maxSpeed, maxSpeed);
    }
}