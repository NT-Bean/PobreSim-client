using System.Diagnostics;
using UnityEngine;

public class UniverseData : MonoBehaviour
{
    // public static Stopwatch universalTimeStopwatch;
    public static double universalTime = 0.0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        universalTime += Time.fixedUnscaledDeltaTime * InFlightTimeWarpManager.currentWarpAmount;
    }
}
