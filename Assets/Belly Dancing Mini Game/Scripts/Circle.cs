using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Circle : Shape
{
    LineRenderer lineRenderer;
    LineRenderer arrowRenderer;
    LineRenderer outlineRenderer;
    LineRenderer arrowOutlineRenderer; // New outline for the arrow

    ObjectFader shapeFader;
    ObjectFader arrowFader;
    ObjectFader outlineFader;
    ObjectFader arrowOutlineFader; // New fader for arrow outline

    Vector3 circleOrigin;
    Vector3 circleNormal; // Normal vector for the XZ plane

    float radius;
    bool clockwise;

    int segments = 50;

    float currentAngle;
    float lastAngle;
    float totalAngleMoved; // Total amount the player has moved in radians
    float wrongDirection; // The amount traveled in the wrong direction (in radians)

    public Circle(LineRenderer lineRenderer, LineRenderer arrowRenderer,
                LineRenderer outlineRenderer, LineRenderer arrowOutlineRenderer,
                Vector3 circleOrigin, Vector3 circleNorml, float radius,
                bool clockwise, float time)
    {
        this.lineRenderer = lineRenderer;
        this.arrowRenderer = arrowRenderer;
        this.outlineRenderer = outlineRenderer;
        this.arrowOutlineRenderer = arrowOutlineRenderer; // Initialize new outline
        this.circleOrigin = circleOrigin;
        this.circleNormal = circleNorml.normalized; // Ensure the normal is normalized
        this.radius = radius;
        this.clockwise = clockwise;

        shapeFader = lineRenderer.GetComponent<ObjectFader>();
        arrowFader = arrowRenderer.GetComponent<ObjectFader>();
        outlineFader = outlineRenderer.GetComponent<ObjectFader>();
        arrowOutlineFader = arrowOutlineRenderer.GetComponent<ObjectFader>(); // Get fader component

        currentAngle = 0f;
        lastAngle = -1f;
        totalAngleMoved = 0f;
        wrongDirection = 0f;

        lineRenderer.positionCount = segments + 1;
        lineRenderer.useWorldSpace = false;

        outlineRenderer.positionCount = segments + 1;
        outlineRenderer.useWorldSpace = false;

        arrowRenderer.positionCount = 3;
        arrowRenderer.useWorldSpace = false;

        arrowOutlineRenderer.positionCount = 3; // Match arrow renderer settings
        arrowOutlineRenderer.useWorldSpace = false;

        if (circleNormal == Vector3.up)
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
        arrowOutlineFader.FadeIn(time); // Fade in the arrow outline

        float angle = 0f;

        for (int i = 0; i < (segments + 1); i++)
        {
            float x = Mathf.Sin(Mathf.Deg2Rad * angle) * radius;
            float y = Mathf.Cos(Mathf.Deg2Rad * angle) * radius;

            Vector3 freeAxes = new Vector3(1, 1, 1) - circleNormal; // normal axis is set to 0
            lineRenderer.SetPosition(i, new Vector3(x, freeAxes.y * y, freeAxes.z * y));
            outlineRenderer.SetPosition(i, new Vector3(x, freeAxes.y * y, freeAxes.z * y));

            angle += (360f / segments);
        }

        CreateArrow(0.1f); // Create initial arrow at 0 degrees
    }

    public override void ClearShape(float time)
    {
        shapeFader.FadeOut(time);
        arrowFader.FadeOut(time);
        outlineFader.FadeOut(time);
        arrowOutlineFader.FadeOut(time); // Fade out the arrow outline
    }

    private void CreateArrow(float lineLength)
    {
        float x = lineLength * 0.707f;
        float y = lineLength * 0.707f;
        if (clockwise)
        {
            x = -x; // Reverse the x coordinate if not clockwise
        }

        // Circle is in the XZ plane
        if (circleNormal == Vector3.up)
        {
            Vector3 arrowPos1 = new Vector3(x, y, radius);
            Vector3 arrowPos2 = new Vector3(0, 0, radius);
            Vector3 arrowPos3 = new Vector3(x, -y, radius);

            arrowRenderer.SetPosition(0, arrowPos1);
            arrowRenderer.SetPosition(1, arrowPos2);
            arrowRenderer.SetPosition(2, arrowPos3);

            // Set the same positions for the outline
            arrowOutlineRenderer.SetPosition(0, arrowPos1);
            arrowOutlineRenderer.SetPosition(1, arrowPos2);
            arrowOutlineRenderer.SetPosition(2, arrowPos3);
        }
        // Circle is in the YZ plane
        else
        {
            Vector3 arrowPos1 = new Vector3(x, y + radius, 0);
            Vector3 arrowPos2 = new Vector3(0, radius, 0);
            Vector3 arrowPos3 = new Vector3(x, -y + radius, 0);

            arrowRenderer.SetPosition(0, arrowPos1);
            arrowRenderer.SetPosition(1, arrowPos2);
            arrowRenderer.SetPosition(2, arrowPos3);

            // Set the same positions for the outline
            arrowOutlineRenderer.SetPosition(0, arrowPos1);
            arrowOutlineRenderer.SetPosition(1, arrowPos2);
            arrowOutlineRenderer.SetPosition(2, arrowPos3);
        }
    }

    //save angle each time the distance is calculated
    //should be called ~ every frame
    public override float DistanceToPoint(Vector3 point, bool switching)
    {
        if(shapeFader.isFadingIn || arrowFader.isFadingIn)
        {
            // If the shape is still fading in, don't calculate the score yet (can get rid of switching with this)
            return -1f;
        }

        // Player is switching shapes, so we don't want to add points this round
        // But we still want to track the angles traveled
        // Check angles for direction and shape completion, return -1 if the points shouldn't be added this round
        if (!CheckAnglesTraveled(point, switching))
        {
            return -1;
        }

        // Vector from circle origin to the point
        Vector3 originToPoint = point - circleOrigin;

        // Distance from point to the circle's plane
        float distanceToPlane = Vector3.Dot(originToPoint, circleNormal);

        // Projection of the point onto the circle's plane
        Vector3 pointInPlane = point - distanceToPlane * circleNormal;

        // Vector from circle center to the projected point
        Vector3 centerToProjection = pointInPlane - circleOrigin;

        // Distance from circle center to the projected point
        float distanceToCenter = centerToProjection.magnitude;

        if (distanceToCenter == 0)
        {
            // Point is exactly at the circle center
            return Mathf.Abs(radius);
        }

        // Distance from the projected point to the circle edge
        float distanceToCircleEdge = Mathf.Abs(distanceToCenter - radius);

        // The overall distance is the hypotenuse of the right triangle formed by
        // the distance to plane and distance to circle edge
        return Mathf.Sqrt(distanceToPlane * distanceToPlane + distanceToCircleEdge * distanceToCircleEdge);
    }



    // Check if the player has gone the wrong direction for more than 90 degrees
    public override bool WrongDirection()
    {
        return wrongDirection > 90f;
    }



    // Returns the percent of the shape that has been completed
    public override float PercentCompleted()
    {
        return totalAngleMoved / 360f;
    }




    // *************** Helper methods ***************

    private bool CheckAnglesTraveled(Vector3 point, bool switching)
    {
        if (totalAngleMoved >= 360f) return false;

        Vector3 flattenedPoint = point - circleOrigin;

        if(circleNormal == Vector3.up)
        {
            flattenedPoint.y = 0; // Flatten the point to the XZ plane
        }
        else
        {
            flattenedPoint.z = 0; // Flatten the point to the XY plane
        }

        Vector3 referenceAngleVector = Vector3.right;
        currentAngle = Vector3.SignedAngle(referenceAngleVector, flattenedPoint.normalized, circleNormal);

        if (currentAngle < 0)
        {
            // If the angle is negative, adjust it to be in the range of 0-360
            currentAngle += 360f;
        }

        // First frame initialization
        if (lastAngle < 0)
        {
            lastAngle = currentAngle;
            return true;
        }

        // Calculate shortest angle difference
        float angleDiff = (currentAngle - lastAngle);

        // Apply direction multiplier
        angleDiff *= clockwise ? 1f : -1f;

        if(angleDiff < -180f)
        {
            angleDiff += 360f; // Normalize to positive angle
        }
        else if (angleDiff > 180f)
        {
            angleDiff -= 360f; // Normalize to negative angle
        }

        //Debug.Log($"Current Angle: {currentAngle}, Last Angle: {lastAngle}, Angle Diff: {angleDiff}");

        // Moving in wrong direction
        if (angleDiff < 0)
        {
            if (!switching)
            {
                // Only count the actual wrong movement, not the full angle
                wrongDirection -= angleDiff;
            }

            lastAngle = currentAngle;
            return false;
        }

        totalAngleMoved += angleDiff;
        lastAngle = currentAngle;
        return !switching;
    }

    // Helper method to check the difference between two angles
    private float AngleDifference(float angle1, float angle2)
    {
        float diff = Mathf.Abs(angle1 - angle2);
        return diff > 180f ? 360f - diff : diff;
    }
}
