using UnityEngine;
using System.Collections;

public class ClampValueModifier : ValueModifier
{
    public readonly int max;
    public readonly int min;
    public readonly int current;

    public ClampValueModifier(int sortOrder, int current, int max, int min = 0) : base(sortOrder)
    {
        this.current = current;
        this.max = max;
        this.min = min;
    }

    public override float Modify(float value)
    {
        return Mathf.Clamp(value, min, max);
    }
}