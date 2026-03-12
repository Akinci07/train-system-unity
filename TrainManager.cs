using System.Collections.Generic;
using UnityEngine;

public class TrainManager : MonoBehaviour
{
    public TrainSplineFollower locomotive;

    public List<WagonBase> wagons;

    public float wagonSpacing = 11;

    void Start()
    {
        SetupTrain();
    }

    void SetupTrain()
    {
        for (int i = 0; i < wagons.Count; i++)
        {
            wagons[i].train = locomotive;
            wagons[i].offset = (i + 1) * wagonSpacing;
        }

        locomotive.distance = wagons.Count * wagonSpacing;
    }
}