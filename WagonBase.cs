using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WagonBase : MonoBehaviour
{
    public TrainSplineFollower train;
    public float offset;

    void LateUpdate()
    {
        float dist = train.distance - offset;

        transform.position = train.GetPosition(dist);
        transform.rotation = train.GetRotation(dist);
    }
}
