using OpenTK.Mathematics;

namespace lab4
{
    public static class Geometry
    {
        public static Vector3 CalculatePlaneNormal(Vector3 p1, Vector3 p2, Vector3 p3)
        {
            Vector3 a = p2 - p1;
            Vector3 b = p3 - p1;
            return Vector3.Cross(a, b);
        }
    }
}
