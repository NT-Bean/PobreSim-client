using MathTools;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEngine;
using static OrbitalComputation;

public class OrbitalComputation
{
    public struct OrbitalElements
    {
        public double ecc; // eccentricity
        public double sma; // semi-major axis
        public double inc; // inclination
        public double longAsc; // longitude of ascending node
        public double argPer; // argument of periapsis
        public double manAtEpoch; // mean anomaly
        public double period; // period
        public double mu; // standard gravitational parameter
        public double epoch; // epoch

        public OrbitalElements(double ecc, double sma, double inc, double longAsc, double argPer, double manAtEpoch, double mu, double epoch)
        {
            this.ecc = ecc;
            this.sma = sma;
            this.inc = inc;
            this.longAsc = longAsc;
            this.argPer = argPer;
            this.manAtEpoch = manAtEpoch;
            this.mu = mu;
            this.epoch = epoch;

            period = 2 * Math.PI * Math.Sqrt(Math.Pow(sma, 3) / mu);
        }

        public /*static*/ OrbitalElements ComputeFromStateVectors(StateVectors stateVectors, double epoch, double mu)
        {
            Doctor3 pos = stateVectors.position;
            Doctor3 vel = stateVectors.velocity;

            //Stopwatch time = Stopwatch.StartNew();
            double distance = (pos /*- orbitingBodyPos*/).Magnitude();

            double radialVelocity = pos.Dot(vel) / distance;

            Doctor3 eccentricityVector = (1 / mu) * ( ( Math.Pow(vel.Magnitude(), 2) - ( mu / distance ) ) * pos - (distance * radialVelocity * vel));
            
            double ecc = eccentricityVector.Magnitude();

            // UnityEngine.Debug.Log(stateVectors.position);
            // UnityEngine.Debug.Log(stateVectors.velocity);
            Doctor3 specificAngularMomentum = Doctor3.Cross(pos, vel);
            // UnityEngine.Debug.Log(specificAngularMomentum);
            double hMag = specificAngularMomentum.Magnitude();
            
            Doctor3 nodeLine = Doctor3.Cross(Doctor3.up, specificAngularMomentum);
            double nodeLineMagnitude = nodeLine.Magnitude();

            double trueAnomaly = radialVelocity >= 0 ? Math.Acos(eccentricityVector.Dot(pos) / (ecc * distance)) : 2 * Math.PI - Math.Acos(eccentricityVector.Dot(pos) / (ecc * distance));
            double eccentricAnomaly = Math.Atan2(Math.Sqrt(1 - (ecc * ecc)) * Math.Sin(trueAnomaly), 1 + (ecc * Math.Cos(trueAnomaly)));

            double sma = (distance * mu) / (2 * mu - Math.Pow(vel.Magnitude(), 2) * distance);
            double inc = Math.Acos(specificAngularMomentum.z / hMag);
            double longAscPreQuadrant = Math.Acos(nodeLine.x / nodeLineMagnitude);
            double longAsc = nodeLine.y >= 0 ? longAscPreQuadrant : (2 * Math.PI) - longAscPreQuadrant;
            double argPerPreQuadrant = Math.Acos(nodeLine.Dot(eccentricityVector) / (nodeLineMagnitude * ecc));
            double argPer = eccentricityVector.z >= 0 ? argPerPreQuadrant : 2 * Math.PI - argPerPreQuadrant;
            double manAtEpoch = Math.Atan2(Math.Sqrt(1 - ecc * ecc) * Math.Sin(trueAnomaly), ecc + Math.Cos(trueAnomaly)) - (ecc * ((Math.Sqrt(1 - ecc * ecc) * Math.Sin(trueAnomaly)) / (1 + (ecc * Math.Cos(trueAnomaly)))));

            UnityEngine.Debug.Log($"nodeLine: {nodeLine}\n");
            UnityEngine.Debug.Log("hMag: " + hMag);
            UnityEngine.Debug.Log("inc: " + inc);
            UnityEngine.Debug.Log("longAsc: " + longAsc);
            UnityEngine.Debug.Log("ecc: " + ecc);
            UnityEngine.Debug.Log("argPer: " + argPer);
            UnityEngine.Debug.Log("trueAn: " + trueAnomaly);

            //time.Stop();
            //UnityEngine.Debug.Log("Orbital element compute time: " + time.Elapsed);
            //UnityEngine.Debug.Log(ecc);
            //UnityEngine.Debug.Log(sma);
            //UnityEngine.Debug.Log(inc);
            //UnityEngine.Debug.Log(longAsc);
            //UnityEngine.Debug.Log(argPer);
            //UnityEngine.Debug.Log(manAtEpoch);

            OrbitalElements oe = new OrbitalElements(ecc, sma, inc, longAsc, argPer, manAtEpoch, mu, epoch);
            UnityEngine.Debug.Log(oe);
            return oe;
        }

        public override string ToString()
        {
            return $"OE[ecc:{ecc},sma:{sma},inc:{inc},longAsc:{longAsc},argPer:{argPer},manAtEpoch:{manAtEpoch},mu:{mu},epoch:{epoch}]";
        }
    }

    public struct StateVectors
    {
        public Doctor3 position;
        public Doctor3 velocity;

        public StateVectors(Doctor3 position, Doctor3 velocity)
        {
            this.position = position;
            this.velocity = velocity;
        }

        public void NewtonianUpdate(double mu, float deltaTime)
        {
            //UnityEngine.Debug.Log(mu);
            //UnityEngine.Debug.Log("VEL INIT " + velocity);
            //UnityEngine.Debug.Log("POS INIT " + position);
            Doctor3 acceleration = (mu / Math.Pow(position.Magnitude(), 2)) * -position.Normalized();
            //UnityEngine.Debug.Log("ACC " + acceleration);
            velocity = velocity + acceleration * deltaTime;
            position = position + (velocity * deltaTime);
            //UnityEngine.Debug.Log("VEL POST " + velocity);
            //UnityEngine.Debug.Log("POS POST " + position);
        }

        public StateVectors DeterministicUpdate(OrbitalElements oe, double universalTime)
        {
            //UnityEngine.Debug.Log(oe);
            //UnityEngine.Debug.Log(universalTime);

            double man = (oe.manAtEpoch + ((2 * Math.PI / oe.period) * (universalTime - oe.epoch))) % (2 * Math.PI);

            //UnityEngine.Debug.Log(man);

            double eccentricAnomaly = ComputeEccentricAnomaly(man, oe.ecc);
            double trueAnomaly = 2 * Math.Atan2(Math.Sqrt(1 + oe.ecc) * Math.Sin(eccentricAnomaly / 2), Math.Sqrt(1 - oe.ecc) * Math.Cos(eccentricAnomaly / 2));

            double distance = oe.sma * (1 - oe.ecc * Math.Cos(eccentricAnomaly));
            // UnityEngine.Debug.Log(oe);

            double semiLatusRectum = oe.sma * (1 - (oe.ecc * oe.ecc));
            double specificAngularMomentum = Math.Sqrt(oe.mu * semiLatusRectum);

            //Doctor3 position = distance * new Doctor3(Math.Cos(trueAnomaly), 0.0, Math.Sin(trueAnomaly));
            //Doctor3 velocity = Math.Sqrt(oe.mu / semiLatusRectum) * new Doctor3(-Math.Sin(trueAnomaly), 0.0, oe.ecc + Math.Cos(trueAnomaly));

            // CONVERT TO THE OTHER COORDINATE SYSTEM ECI AND NOT THE PLANE ONE PQW

            

            Doctor3 position = new Doctor3(
                distance * (Math.Cos(oe.longAsc) * Math.Cos(oe.argPer + trueAnomaly) - Math.Sin(oe.longAsc) * Math.Sin(oe.argPer + trueAnomaly) * Math.Cos(oe.inc)),
                distance * (Math.Sin(oe.longAsc) * Math.Cos(oe.argPer + trueAnomaly) + Math.Cos(oe.longAsc) * Math.Sin(oe.argPer + trueAnomaly) * Math.Cos(oe.inc)),
                distance * Math.Sin(oe.argPer + trueAnomaly) * Math.Sin(oe.inc)
            );

            //UnityEngine.Debug.Log(position);

            Doctor3 velocity = new Doctor3(
                -(oe.mu / specificAngularMomentum) * (Math.Cos(oe.longAsc) * (Math.Sin(oe.argPer + trueAnomaly) + oe.ecc * Math.Sin(oe.argPer)) + Math.Sin(oe.longAsc) * (Math.Cos(oe.argPer + trueAnomaly) + oe.ecc * Math.Cos(oe.argPer)) * Math.Cos(oe.inc)),
                -(oe.mu / specificAngularMomentum) * (Math.Sin(oe.longAsc) * (Math.Sin(oe.argPer + trueAnomaly) + oe.ecc * Math.Sin(oe.argPer)) - Math.Cos(oe.longAsc) * (Math.Cos(oe.argPer + trueAnomaly) + oe.ecc * Math.Cos(oe.argPer)) * Math.Cos(oe.inc)),
                (oe.mu / specificAngularMomentum) * (Math.Cos(oe.argPer + trueAnomaly) + oe.ecc * Math.Cos(oe.argPer)) * Math.Sin(oe.inc)
            );

            return new StateVectors(position, velocity);

            // UnityEngine.Debug.Log(eccentricAnomaly);

        }
    }


    public static double ComputeEccentricAnomaly(double man, double ecc)
    {
        int interations = 6;

        //UnityEngine.Debug.Log("man: " + man);
        //UnityEngine.Debug.Log("ecc: " + ecc);
        double approximation = man;
        for (int i = 0; i < interations; i++)
        {
            double oldApprox = approximation;
            // UnityEngine.Debug.Log($"Incoming approx. at iteration {i + 1}: {oldApprox}");

            approximation = oldApprox - ((oldApprox - (ecc * Math.Sin(oldApprox)) - man) / (1 - ecc * Math.Cos(oldApprox)));
            // UnityEngine.Debug.Log($"Approximation at iteration {i + 1}: {approximation}");
        }

        return approximation;
    }

}
