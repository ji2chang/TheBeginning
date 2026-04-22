using UnityEngine;

public static class BezierCurve
{
    public static Vector3 GetPoint(Vector3 a, Vector3 b, Vector3 c, float t)
    {
        t = Mathf.Clamp01(t);
        float u = 1f - t;
        return u * u * a + 2f * u * t * b + t * t * c;
    }

    public static Vector3 GetPoint(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float t)
    {
        t = Mathf.Clamp01(t);
        Vector3 ab = GetPoint(a, b, c, t);
        Vector3 bc = GetPoint(b, c, d, t);
        return Vector3.Lerp(ab, bc, t);
    }
}
