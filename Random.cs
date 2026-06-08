using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SeanWelton
{
    public static class Random
    {
        private static System.Random rng;
        public static int Seed { get; private set; }


        #region Initialization
        static Random()
        {
            SetSeed(DateTime.Now.GetHashCode());
        }

        public static void SetSeed(string seed) => SetSeed(seed.GetHashCode());

        public static void SetSeed(int seed)
        {
            Seed = seed;
            rng = new System.Random(seed);
            Debug.Log("RNGesus initialized with seed " + seed);
        }
        #endregion

        #region Numbers
        public static int Integer(int minInclusive, int maxExclusive)
        {
            if (maxExclusive < minInclusive)
                throw new ArgumentException("maxExclusive must be greater than or equal to minInclusive.");

            return rng.Next(minInclusive, maxExclusive);
        }

        public static int Sign()
        {
            return Boolean() ? 1 : -1;
        }

        public static double Double(double minInclusive, double maxExclusive)
        {
            if (maxExclusive < minInclusive)
                throw new ArgumentException("maxExclusive must be greater than or equal to minInclusive.");

            double span = maxExclusive - minInclusive;
            return (rng.NextDouble() * span) + minInclusive;
        }

        public static float Float(float minInclusive, float maxExclusive)
        {
            if (maxExclusive < minInclusive)
                throw new ArgumentException("maxExclusive must be greater than or equal to minInclusive.");

            return (float)Double(minInclusive, maxExclusive);
        }

        public static float Float01()
        {
            return (float)rng.NextDouble();
        }
        #endregion

        #region Booleans
        public static bool Boolean() => Chance(0.5f);

        public static bool Chance(float probability)
        {
            if (probability < 0 || probability > 1)
                throw new ArgumentOutOfRangeException(nameof(probability), probability, "Argument has to be within range [0; 1].");

            return probability > Float01();
        }
        #endregion

        #region Chars & Strings
        public static char Char(char[] candidates)
        {
            if (candidates == null || candidates.Length == 0)
                throw new ArgumentException("Parameter candidates of type array can not be null or empty.", nameof(candidates));

            int index = rng.Next(candidates.Length);
            return candidates[index];
        }

        public static string String(int length, char[] characters)
        {
            if (length < 0)
                throw new ArgumentException("Parameter length can not be lower than 0.", nameof(length));

            if (characters == null || characters.Length == 0)
                throw new ArgumentException("Characters can not be null or empty.", nameof(characters));

            StringBuilder stringBuilder = new StringBuilder(length);

            for (int i = 0; i < length; i++)
            {
                stringBuilder.Append(Char(characters));
            }

            return stringBuilder.ToString();
        }
        #endregion

        #region Colors
        public static Color ColorRGB() => ColorRGBA(false);

        public static Color ColorRGBA(bool randomAlpha = false)
        {
            float r = Float01();
            float g = Float01();
            float b = Float01();
            float a = randomAlpha ? Float01() : 1.0f;

            return new Color(r, g, b, a);
        }

        public static Color32 Color32(bool randomAlpha = false)
        {
            byte r = (byte)Integer(0, 256);
            byte g = (byte)Integer(0, 256);
            byte b = (byte)Integer(0, 256);
            byte a = (byte)(randomAlpha ? Integer(0, 256) : 255);

            return new Color32(r, g, b, a);
        }
        #endregion

        #region Collections
        public static T Element<T>(IList<T> candidates)
        {
            if (candidates == null || candidates.Count == 0)
                throw new ArgumentException("Candidates can not be null or empty.", nameof(candidates));

            return candidates[Integer(0, candidates.Count)];
        }

        public static int Index<T>(IList<T> list)
        {
            if (list == null || list.Count == 0)
                throw new ArgumentException("List can not be null or empty.", nameof(list));

            return Integer(0, list.Count);
        }
        #endregion

        #region Vectors
        public static Vector2 Vector2(float minInclusive, float maxExclusive)
        {
            return new Vector2(Float(minInclusive, maxExclusive), Float(minInclusive, maxExclusive));
        }

        public static Vector2 Vector2(Vector2 minInclusive, Vector2 maxExclusive)
        {
            return new Vector2(Float(minInclusive.x, maxExclusive.x), Float(minInclusive.y, maxExclusive.y));
        }

        public static Vector3 Vector3(float minInclusive, float maxExclusive)
        {
            return new Vector3(Float(minInclusive, maxExclusive), Float(minInclusive, maxExclusive), Float(minInclusive, maxExclusive));
        }

        public static Vector3 Vector3(Vector3 minInclusive, Vector3 maxExclusive)
        {
            return new Vector3(Float(minInclusive.x, maxExclusive.x), Float(minInclusive.y, maxExclusive.y), Float(minInclusive.z, maxExclusive.z));
        }
        #endregion

        #region Rotations
        public static float AngleDegrees()
        {
            return Float(0f, 360f);
        }

        public static float AngleRadians()
        {
            return Float(0f, Mathf.PI * 2f);
        }

        public static Quaternion RotationEuler(float minInclusive, float maxExclusive)
        {
            return Quaternion.Euler(Float(minInclusive, maxExclusive), Float(minInclusive, maxExclusive), Float(minInclusive, maxExclusive));
        }

        public static Quaternion RotationEuler(Vector3 minInclusive, Vector3 maxExclusive)
        {
            return Quaternion.Euler(Float(minInclusive.x, maxExclusive.x), Float(minInclusive.y, maxExclusive.y), Float(minInclusive.z, maxExclusive.z));
        }

        public static Quaternion Rotation()
        {
            double u1 = rng.NextDouble();
            double u2 = rng.NextDouble();
            double u3 = rng.NextDouble();

            double sqrt1MinusU1 = Math.Sqrt(1d - u1);
            double sqrtU1 = Math.Sqrt(u1);

            double theta1 = 2d * Math.PI * u2;
            double theta2 = 2d * Math.PI * u3;

            float x = (float)(sqrt1MinusU1 * Math.Sin(theta1));
            float y = (float)(sqrt1MinusU1 * Math.Cos(theta1));
            float z = (float)(sqrtU1 * Math.Sin(theta2));
            float w = (float)(sqrtU1 * Math.Cos(theta2));

            return new Quaternion(x, y, z, w);
        }
        #endregion
    }
}