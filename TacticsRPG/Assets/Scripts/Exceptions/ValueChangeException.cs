using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class ValueChangeException : BaseException
{
    #region Fields / Properties
    public readonly float fromValue;
    public readonly float toValue;
    public float delta { get { return toValue - fromValue; } }
    List<ValueModifier> modifiers;
    #endregion

    #region Constructor
    public ValueChangeException(float fromValue, float toValue) : base(true)
    {
        this.fromValue = fromValue;
        this.toValue = toValue;
    }
    #endregion

    #region Public
    public void AddModifier(ValueModifier m)
    {
        if (modifiers == null)
            modifiers = new List<ValueModifier>();
        modifiers.Add(m);
    }

    public float GetModifiedValue()
    {
        if (modifiers == null)
            return toValue;

        float value = toValue;
        var sortedModifiers = modifiers.OrderBy(x => x.sortOrder);
        foreach (ValueModifier modifier in sortedModifiers)
            value = modifier.Modify(value);
        return value;
    }
    #endregion
}