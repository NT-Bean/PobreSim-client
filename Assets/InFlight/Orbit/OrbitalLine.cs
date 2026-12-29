using MathTools;
using System.Diagnostics;
using UnityEngine;

public class OrbitalLine : MonoBehaviour
{
    private LineRenderer lineRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    int resolution = 128;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = resolution + 1;
    }

    // Update is called once per frame
    void Update()
    {
        //Stopwatch time = Stopwatch.StartNew();
        OrbitalComputation.OrbitalElements oe = PhysicsManager.oth.oe;

        Vector3[] points = new Vector3[resolution + 1];

        for (int i = 0; i < points.Length; i++)
        {
            points[i] = PhysicsManager.oth.stateVectors.DeterministicUpdate(oe, (i * oe.period) / resolution).position.ToVector3();
            //Debug.Log(i);
        }

        //time.Stop();
        //UnityEngine.Debug.Log("Trajectory compute time: " + time.Elapsed);

        lineRenderer.SetPositions(points);
    }
}
