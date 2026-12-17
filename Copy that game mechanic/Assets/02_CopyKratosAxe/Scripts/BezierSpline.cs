using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BezierSpline
{
    public List<Vector3> ControlPoints { get; private set; }  = new List<Vector3>();

    // Bezier cúbica: 4 puntos de control. P0 = inicio, P3 = final,
    // P1 y P2 son los puntos intermedios que "tiran" de la curva hacia un lado
    public BezierSpline(Vector3 initialPosition, Vector3 finalPosition, float curveAmount = 2f)
    {
        Vector3 direction = finalPosition - initialPosition;

        // Dirección lateral (perpendicular al trayecto, en horizontal) hacia la que se curvará la spline
        Vector3 sideDirection = Vector3.Cross(Vector3.up, direction).normalized;
        if (sideDirection == Vector3.zero)
            sideDirection = Vector3.right; // El trayecto es vertical: cualquier lateral sirve

        Vector3 sideOffset = -sideDirection * curveAmount;

        ControlPoints.Add(initialPosition);
        ControlPoints.Add(initialPosition + direction / 3f + sideOffset);
        ControlPoints.Add(initialPosition + direction * 2f / 3f + sideOffset);
        ControlPoints.Add(finalPosition);
    }

    // Devuelve el punto de la curva en t (0 = inicio, 1 = final)
    public Vector3 GetPoint(float t)
    {
        t = Mathf.Clamp01(t);
        float u = 1f - t;

        return u * u * u * ControlPoints[0]
             + 3f * u * u * t * ControlPoints[1]
             + 3f * u * t * t * ControlPoints[2]
             + t * t * t * ControlPoints[3];
    }

    public Vector3 GetInitialPoint() => ControlPoints.First();

    public Vector3 GetFinalPoint() => ControlPoints.Last();
}
