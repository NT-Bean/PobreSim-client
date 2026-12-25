namespace MathTools
{
    using System;
    using System.Runtime.InteropServices.WindowsRuntime;
    using Unity.VisualScripting;
    using UnityEngine;
    using UnityEngine.Rendering;

    // get it? like double, and vector, and a smashed them together so now it's do-ctor! ha! ha!
    public class Doctor3
    {
        public double x;
        public double y;
        public double z;

        public static readonly Doctor3 right = new Doctor3(1, 0, 0);
        public static readonly Doctor3 left = new Doctor3(-1, 0, 0);
        public static readonly Doctor3 up = new Doctor3(0, 0, 1);
        public static readonly Doctor3 down = new Doctor3(0, 0, -1);
        public static readonly Doctor3 forward = new Doctor3(0, 1, 0);
        public static readonly Doctor3 back = new Doctor3(0, -1, 0);
        public static readonly Doctor3 zero = new Doctor3(0, 0, 0);

        public Doctor3(double x, double y, double z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }
        public Doctor3(Vector3 vec3)
        {
            x = vec3.x;
            y = vec3.z;
            z = vec3.y;
        }
        public Doctor3(double[] vector)
        {
            x = vector[0];
            y = vector[1];
            z = vector[2];
        }
        public Doctor3(float[] vector)
        {
            x = (double)vector[0];
            y = (double)vector[1];
            z = (double)vector[2];
        }

        public double Magnitude()
        {
            return Math.Sqrt((x * x) + (y * y) + (z * z));
        }
        public Doctor3 Normalized()
        {
            return new Doctor3(x / this.Magnitude(), y / this.Magnitude(), z / this.Magnitude());
        }
        public double Dot(Doctor3 vector)
        {
            return (x * vector.x) + (y * vector.y) + (z * vector.z);
        }
        public static double Dot(Doctor3 a, Doctor3 b)
        {
            return (a.x * b.x) + (a.y * b.y) + (a.z * b.z);
        }
        public double AngleTo(Doctor3 vector)
        {
            return Math.Acos(this.Dot(vector) / this.Magnitude() * vector.Magnitude());
        }
        public static Doctor3 Cross(Doctor3 a, Doctor3 b)
        {
            return new Doctor3
            (
                a.y * b.z - a.z * b.y,
                a.z * b.x - a.x * b.z,
                a.x * b.y - a.y * b.x
            );
        }

        public Vector3 ToVector3()
        {
            return new Vector3((float)x, (float)z, (float)y);
        }

        public override string ToString()
        {
            return $"({x},{y},{z})";
        }


        public static Doctor3 operator -(Doctor3 vector) => new Doctor3(-vector.x, -vector.y, -vector.z);
        public static Doctor3 operator +(Doctor3 left, Doctor3 right) => new Doctor3(left.x + right.x, left.y + right.y, left.z + right.z);
        public static Doctor3 operator -(Doctor3 left, Doctor3 right) => new Doctor3(left.x - right.x, left.y - right.y, left.z - right.z);
        public static Doctor3 operator *(double left, Doctor3 right) => new Doctor3(left * right.x, left * right.y, left * right.z);
        public static Doctor3 operator *(Doctor3 left, double right) => new Doctor3(left.x * right, left.y * right, left.z * right);
    }

}