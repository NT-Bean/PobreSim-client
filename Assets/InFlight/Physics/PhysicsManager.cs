using Unity.VisualScripting;
using UnityEngine;
using System;
using MathTools;

using static OrbitalComputation;
using static OrbitalTrajectoryHandler;

public class PhysicsManager : MonoBehaviour
{
    [SerializeField] private GameObject localSpace;

    [SerializeField] private GameObject activeCraft;

    [SerializeField] private GameObject mockOrigin;
    [SerializeField] private float thrust = 20.0f;

    private Transform craftTransform;
    private Rigidbody rb;

    public static OrbitalTrajectoryHandler oth;

    double planetMu = 3.9870476 * Math.Pow(10, 14);

    Vector3 oldCraftPos;
    Vector3 oldCraftVel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        StateVectors testingStateVectors = new StateVectors(new Doctor3(-6045000, -3490000, 2500000), new Doctor3(-3457, 6618, 2533));
        OrbitalElements testingOE = new OrbitalElements().ComputeFromStateVectors(testingStateVectors, 0, planetMu);

        oth = new OrbitalTrajectoryHandler(activeCraft, new StateVectors(new Doctor3(0.0, 8000000.0, 0.0), new Doctor3(-8000.0, 0.0, 0.0))); // `Doctor3`s in StateVectors are in right handed coordinates

        // Debug.Log("what " + oth.stateVectors.position);

        craftTransform = activeCraft.transform;
        rb = activeCraft.GetComponent<Rigidbody>();

        craftTransform.position = oth.stateVectors.position.ToVector3();
        // Debug.Log("please be correct " + craftTransform.position);

        TestThrustHandler.Init(rb);

        RecenterOrigin();

        oldCraftPos = craftTransform.position;
        oldCraftVel = rb.linearVelocity;
        // rb.linearVelocity = oth.stateVectors.velocity.ToVector3();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        StateVectors oldStateVectors = oth.stateVectors;

        if (oth.isDeterministic)
        {
            oldStateVectors = oth.stateVectors;
            oth.stateVectors = oth.stateVectors.DeterministicUpdate(oth.oe, UniverseData.universalTime);
            // Debug.Log("thawed pos: " + oth.stateVectors.position);
            //Debug.Log(UniverseData.universalTime);
        }
        else
        {
            TestThrustHandler.ApplyThrust(thrust);
            Doctor3 changeInPos = new Doctor3(craftTransform.position - oldCraftPos);
            Doctor3 changeInVel = new Doctor3(rb.linearVelocity - oldCraftVel);

            rb.linearVelocity = Vector3.zero;

            oldCraftPos = craftTransform.position;
            oldCraftVel = rb.linearVelocity;

            //Debug.Log(rb.linearVelocity);
            //Debug.Log(changeInVel);

            oth.stateVectors.position = oth.stateVectors.position + changeInPos;
            oth.stateVectors.velocity = oth.stateVectors.velocity + changeInVel;

            oldStateVectors = oth.stateVectors;

            oth.stateVectors.NewtonianUpdate(planetMu, Time.fixedDeltaTime * Time.timeScale);

            oth.oe = oth.oe.ComputeFromStateVectors(oth.stateVectors, UniverseData.universalTime, planetMu);

            // Debug.Log(oth.orbitalElements);
        }

        //Debug.Log(oth.orbitalElements.manAtEpoch);

        // Debug.Log(oth.stateVectors.position);

        Vector3 changeInPosOrbital = (oth.stateVectors.position - oldStateVectors.position).ToVector3();
        Vector3 changeInVelOrbital = (oth.stateVectors.velocity - oldStateVectors.velocity).ToVector3();

        // Debug.Log("new pos: " + oth.stateVectors.position);
        // Debug.Log("diff " + changeInPosOrbital);

        craftTransform.position += changeInPosOrbital;

        //Debug.Log(oth.stateVectors.position);

        

        RecenterOrigin();

        mockOrigin.transform.position = -oth.stateVectors.position.ToVector3();

        // Debug.Log(craftTransform.position);
    }

    void RecenterOrigin()
    {
        localSpace.transform.position -= craftTransform.position;
        craftTransform.position = Vector3.zero;
    }
}
