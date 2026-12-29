using UnityEngine;
using System;
using MathTools;

using static OrbitalComputation;
using Unity.VisualScripting;

public class OrbitalTrajectoryHandler
{

    public GameObject activeCraft;
    public Transform transform;
    public Rigidbody rb;

    Vector3 previousPosition;
    Vector3 previousVelocity;

    public double planetMu = 3.9870476 * Math.Pow(10, 14);
    public StateVectors stateVectors;
    public OrbitalElements oe;


    public bool isDeterministic = false;

    public OrbitalTrajectoryHandler(GameObject gameObject, StateVectors stateVectors)
    {
        activeCraft = gameObject;
        transform = gameObject.transform;
        rb = gameObject.GetComponent<Rigidbody>();

        this.stateVectors = stateVectors;

        oe = oe.ComputeFromStateVectors(stateVectors, UniverseData.universalTime, planetMu);
        // Debug.Log("copyright laws are comical bc wdym masquerade qaltz isnt in the " + orbitalElements.mu);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void SwitchToDeterministic()
    {

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Debug.Log(stateVectors.position);
        oe = oe.ComputeFromStateVectors(stateVectors, UniverseData.universalTime, planetMu);
        // Debug.Log(orbitalElements);

        //Debug.Log(orbitalElements.epoch);

        rb.isKinematic = true;
        isDeterministic = true;
        // Debug.Log(isDeterministic);
    }
    public void SwitchToRecursive()
    {
        rb.isKinematic = false;

        // calculate state vectors from orbital elements

        isDeterministic = false;
    }

    // DO NOT UNCOMMENT PLEASE
    // THIS IS FROM THE DAYS WHEN THIS WAS A MONOBEHAVIOR
    //public static void Update()
    //{
    //    if(isDeterministic)
    //    {
    //        stateVectors.DeterministicUpdate(orbitalElements, UniverseData.universalTime);
    //    }
    //    else
    //    {
    //        stateVectors.NewtonianUpdate(orbitalElements.mu, Time.fixedDeltaTime);
    //    }
    //    Debug.Log("position " + stateVectors.position);
    //}
}
