using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hourglass : Shape
{
    LineRenderer lineRenderer;
    LineRenderer arrowRenderer;
    LineRenderer outlineRenderer;
    LineRenderer arrowOutlineRenderer;

    ObjectFader shapeFader;
    ObjectFader arrowFader;
    ObjectFader outlineFader;
    ObjectFader arrowOutlineFader;

    Vector3 shapeOrigin;
    Vector3 shapeNormal;
    float scale;
    bool clockwise;

    int segments = 100; // Increased segments for smoother curve

    float currentT;
    float lastT;
    float totalTravelled;
    float wrongDirection;

    public Hourglass(LineRenderer lineRenderer, LineRenderer arrowRenderer,
            LineRenderer outlineRenderer, LineRenderer arrowOutlineRenderer,
            Vector3 shapeOrigin, Vector3 shapeNormal, float scale,
            bool clockwise, float time)
    {
        this.lineRenderer = lineRenderer;
        this.arrowRenderer = arrowRenderer;
        this.outlineRenderer = outlineRenderer;
        this.arrowOutlineRenderer = arrowOutlineRenderer;
        this.shapeOrigin = shapeOrigin;
        this.shapeNormal = shapeNormal.normalized;
        this.scale = scale;
        this.clockwise = clockwise;

        shapeFader = lineRenderer.GetComponent<ObjectFader>();
        arrowFader = arrowRenderer.GetComponent<ObjectFader>();
        outlineFader = outlineRenderer.GetComponent<ObjectFader>();
        arrowOutlineFader = arrowOutlineRenderer.GetComponent<ObjectFader>();

        currentT = 0f;
        lastT = -1f;
        totalTravelled = 0f;
        wrongDirection = 0f;

        lineRenderer.positionCount = segments + 1;
        lineRenderer.useWorldSpace = false;

        outlineRenderer.positionCount = segments + 1;
        outlineRenderer.useWorldSpace = false;

        arrowRenderer.positionCount = 3;
        arrowRenderer.useWorldSpace = false;

        arrowOutlineRenderer.positionCount = 3;
        arrowOutlineRenderer.useWorldSpace = false;

        if (shapeNormal == Vector3.up)
        {
            lineRenderer.gameObject.layer = LayerMask.NameToLayer("Default");
            arrowRenderer.gameObject.layer = LayerMask.NameToLayer("Default");
            outlineRenderer.gameObject.layer = LayerMask.NameToLayer("Default");
            arrowOutlineRenderer.gameObject.layer = LayerMask.NameToLayer("Default");
        }
        else
        {
            lineRenderer.gameObject.layer = LayerMask.NameToLayer("UI");
            arrowRenderer.gameObject.layer = LayerMask.NameToLayer("UI");
            outlineRenderer.gameObject.layer = LayerMask.NameToLayer("UI");
            arrowOutlineRenderer.gameObject.layer = LayerMask.NameToLayer("UI");
        }

        CreateShape(time);
    }

    public override void CreateShape(float time)
    {
        shapeFader.FadeIn(time);
        arrowFader.FadeIn(time);
        outlineFader.FadeIn(time);
        arrowOutlineFader.FadeIn(time);

        // Generate infinity shape points
        for (int i = 0; i <= segments; i++)
        {
            float t = (float)i / segments * 2f * Mathf.PI;
            Vector3 point = GetInfinityPoint(t);

            lineRenderer.SetPosition(i, point);
            outlineRenderer.SetPosition(i, point);
        }

        CreateArrow(0.1f);
    }

    private Vector3 GetInfinityPoint(float t)
    {
        // Parametric equations for infinity shape (lemniscate of Bernoulli)
        float x = scale * Mathf.Sin(t);
        float y = scale * Mathf.Sin(t) * Mathf.Cos(t);

        // Adjust for different planes
        Vector3 freeAxes = new Vector3(1, 1, 1) - shapeNormal;
        return new Vector3(freeAxes.x * x, freeAxes.y * y, freeAxes.z * y);
    }

    public override void ClearShape(float time)
    {
        shapeFader.FadeOut(time);
        arrowFader.FadeOut(time);
        outlineFader.FadeOut(time);
        arrowOutlineFader.FadeOut(time);
    }

    private void CreateArrow(float lineLength)
    {
        // Place arrow at t = π/2 (top of right lobe)
        float arrowT = Mathf.PI / 2f;
        Vector3 arrowBase = GetInfinityPoint(arrowT);

        // Get point slightly ahead for direction
        float lookAheadT = arrowT + 0.1f * (clockwise ? 1 : -1);
        Vector3 nextPoint = GetInfinityPoint(lookAheadT);

        // Calculate direction (tangent to the curve)
        Vector3 direction = (nextPoint - arrowBase).normalized;
        Vector3 perpendicular = Vector3.Cross(shapeNormal, direction).normalized;

        // Create arrow points
        Vector3 arrowTip = arrowBase + direction * lineLength;
        Vector3 arrowLeft = arrowBase + perpendicular * lineLength * 0.5f;
        Vector3 arrowRight = arrowBase - perpendicular * lineLength * 0.5f;

        arrowRenderer.SetPosition(0, arrowTip);
        arrowRenderer.SetPosition(1, arrowLeft);
        arrowRenderer.SetPosition(2, arrowRight);

        arrowOutlineRenderer.SetPosition(0, arrowTip);
        arrowOutlineRenderer.SetPosition(1, arrowLeft);
        arrowOutlineRenderer.SetPosition(2, arrowRight);
    }

    //save angle each time the distance is calculated
    //should be called ~ every frame
    //public override float DistanceToPoint(Vector3 point, bool switching)
    //{
    //    if (shapeFader.isFadingIn || arrowFader.isFadingIn)
    //    {
    //        // If the shape is still fading in, don't calculate the score yet (can get rid of switching with this)
    //        return -1f;
    //    }

    //    // Player is switching shapes, so we don't want to add points this round
    //    // But we still want to track the angles traveled
    //    // Check angles for direction and shape completion, return -1 if the points shouldn't be added this round
    //    //if (!CheckAnglesTraveled(point, switching))
    //    //{
    //    //    return -1;
    //    //}
    //    Vector3 offset = point - shapeOrigin;
    //    float xp = offset.x;
    //    float yp = offset.y;
    //    float zp = offset.z;

    //    // Compute angle of the point in XY plane
    //    float theta = Mathf.Atan2(yp, xp);

    //    // Radius of the lemniscate at angle theta (approximation)
    //    float r = scale * Mathf.Sin(theta);

    //    // Closest point on the lemniscate (XY plane)
    //    float closestX = r * Mathf.Cos(theta);
    //    float closestY = r * Mathf.Sin(theta);

    //    // Euclidean distance
    //    float dx = xp - closestX;
    //    float dy = yp - closestY;
    //    float dz = zp; // Since the curve is at z=0

    //    Debug.Log("Distance to point: " + Mathf.Sqrt(dx * dx + dy * dy + dz * dz));
    //    return Mathf.Sqrt(dx * dx + dy * dy + dz * dz);
    //}

    public override float DistanceToPoint(Vector3 point, bool switching)
    {

        if (shapeFader.isFadingIn || arrowFader.isFadingIn)
        {
            // If the shape is still fading in, don't calculate the score yet (can get rid of switching with this)
            return -1f;
        }

        // Player is switching shapes, so we don't want to add points this round
        // But we still want to track the angles traveled
        // Check angles for direction and shape completion, return -1 if the points shouldn't be added this round
        //if (!CheckAnglesTraveled(point, switching))
        //{
        //    return -1;
        //}
        Vector3 offset = point - shapeOrigin;
        float xp = offset.x;
        float yp = offset.y;
        float zp = offset.z;

        if (Mathf.Approximately(xp, 0f) && Mathf.Approximately(yp, 0f))
            return Mathf.Abs(zp);

        float theta = Mathf.Atan2(yp, xp);
        float sin2Theta = Mathf.Sin(2f * theta);

        if (sin2Theta <= 0f)
            return Mathf.Sqrt(xp * xp + yp * yp + zp * zp); // Point is outside the lemniscate's domain

        float r = scale * Mathf.Sqrt(sin2Theta);
        float closestX = r * Mathf.Cos(theta);
        float closestY = r * Mathf.Sin(theta);

        float dx = xp - closestX;
        float dy = yp - closestY;
        float dz = zp;

        Debug.Log("Distance to point: " + Mathf.Sqrt(dx * dx + dy * dy + dz * dz));

        return Mathf.Sqrt(dx * dx + dy * dy + dz * dz);
    }

    private float FindClosestT(Vector2 point)
    {
        // Convert to 2D coordinates
        Vector2 p = new Vector2(point.x, point.y);

        // Newton-Raphson method to find closest t parameter
        float t = Mathf.Atan2(point.y, point.x); // Initial guess
        float epsilon = 0.0001f;
        float diff = float.MaxValue;
        int iterations = 0;
        const int maxIterations = 100;

        while (Mathf.Abs(diff) > epsilon && iterations++ < maxIterations)
        {
            // Infinity shape equations: x = sin(t), y = sin(t)cos(t)
            Vector2 position = new Vector2(
                Mathf.Sin(t),
                Mathf.Sin(t) * Mathf.Cos(t)
            );

            // Derivatives
            Vector2 derivative = new Vector2(
                Mathf.Cos(t),
                Mathf.Cos(2 * t) // Since d/dt(sin(t)cos(t)) = cos(2t)
            );

            // Function we're trying to find root of: (p - r(t)) · r'(t) = 0
            float f = Vector2.Dot(p - position, derivative);

            // Second derivative for Newton's method
            Vector2 secondDeriv = new Vector2(
                -Mathf.Sin(t),
                -2f * Mathf.Sin(2 * t)
            );

            float df = Vector2.Dot(-derivative, derivative) + Vector2.Dot(p - position, secondDeriv);

            // Avoid division by zero
            if (Mathf.Abs(df) < 0.0001f) break;

            diff = f / df;
            t -= diff;

            // Keep t within [0, 2π]
            if (t < 0) t += 2 * Mathf.PI;
            if (t > 2 * Mathf.PI) t -= 2 * Mathf.PI;
        }

        return t;
    }
    public override bool WrongDirection()
    {
        return wrongDirection > 0.5f; // Threshold for wrong direction in t units
    }

    public override float PercentCompleted()
    {
        // Infinity shape is complete when t reaches 2π (full loop)
        return totalTravelled / (2f * Mathf.PI);
    }

    private bool CheckProgress(Vector3 point, bool switching)
    {
        if (totalTravelled >= 2f * Mathf.PI) return false;

        // Find closest t value for the point
        float closestT = 0f;
        float minDistance = float.MaxValue;

        for (int i = 0; i <= segments; i++)
        {
            float t = (float)i / segments * 2f * Mathf.PI;
            Vector3 shapePoint = shapeOrigin + lineRenderer.transform.TransformPoint(GetInfinityPoint(t));
            float distance = Vector3.Distance(point, shapePoint);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestT = t;
            }
        }

        currentT = closestT;

        // First frame initialization
        if (lastT < 0)
        {
            lastT = currentT;
            return true;
        }

        // Calculate direction difference
        float tDiff = (currentT - lastT) * (clockwise ? 1f : -1f);

        // Handle wrapping around 2π
        if (tDiff < -Mathf.PI)
        {
            tDiff += 2f * Mathf.PI;
        }
        else if (tDiff > Mathf.PI)
        {
            tDiff -= 2f * Mathf.PI;
        }

        // Moving in wrong direction
        if (tDiff < 0)
        {
            if (!switching)
            {
                wrongDirection -= tDiff;
            }
            lastT = currentT;
            return false;
        }

        totalTravelled += tDiff;
        lastT = currentT;
        return !switching;
    }
}