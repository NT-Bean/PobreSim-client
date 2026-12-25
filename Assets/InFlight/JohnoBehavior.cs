using UnityEngine;
using System;

using static OrbitalComputation;
using MathTools;

public class JohnoBehavior : MonoBehaviour
{
    public OrbitalElements orbitalElements;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // orbitalElements.ComputeFromStateVectors(new StateVectors(new Doctor3(0.0, 0.0, -7000000), new Doctor3(-7000.0, 0.0, 0.0)), 0.0, 3.986004418 * Math.Pow(10, 14));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
