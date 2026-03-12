using UnityEngine;
using System.Collections;

public class TrainController : MonoBehaviour
{
    public float throttle;
    public float brake;

    void Update()
    {
        if (Input.GetKey(KeyCode.U))
            throttle = Mathf.Clamp01(throttle + 0.5f * Time.deltaTime);

        if (Input.GetKey(KeyCode.J))
            throttle = Mathf.Clamp01(throttle - 0.5f * Time.deltaTime);

        if (Input.GetKey(KeyCode.H))
            brake = Mathf.Clamp01(brake + 0.5f * Time.deltaTime);

        if (Input.GetKey(KeyCode.K))
            brake = Mathf.Clamp01(brake - 0.5f * Time.deltaTime);
    }
}