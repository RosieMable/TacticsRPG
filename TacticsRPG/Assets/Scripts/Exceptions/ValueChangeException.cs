using UnityEngine;
using System.Collections;
using System.Collections.Generic;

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
        // Stable insertion by sortOrder (List.Sort is unstable)
        int i = modifiers.Count;
        while (i > 0 && modifiers[i - 1].sortOrder > m.sortOrder)
            --i;
        modifiers.Insert(i, m);
    }

    public float GetModifiedValue()
    {
        if (modifiers == null)
            return toValue;

        float value = toValue;
        for (int i = 0; i < modifiers.Count; ++i)
            value = modifiers[i].Modify(value);
        return value;
    }
    #endregion
}