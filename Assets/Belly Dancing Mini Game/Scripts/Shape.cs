using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Shape
{
    public abstract void CreateShape(float time);

    public abstract void ClearShape(float time);

    public abstract float DistanceToPoint(Vector3 point, bool switching);

    public abstract bool WrongDirection();

    public abstract float PercentCompleted();
}
