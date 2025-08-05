using System;
using System.Collections.Generic;
using UnityEngine;


public class KnobModel
{
    public struct Range
    {
        public float MinAngle;
        public float MaxAngle;
        public Action Action;
    }

    private float _rotationStep = 30f;
    public List<Range> Ranges = new List<Range>();

    private float _currentRotation;
    private int _currentRange = -1;

    public void Rotate(float delta)
    {
        _currentRotation += delta * _rotationStep;
        _currentRotation = Mathf.Repeat(_currentRotation, 360f);

        int newRange = GetCurrentRange();
        if (newRange != _currentRange)
        {
            _currentRange = newRange;

            if (_currentRange >= 0 && _currentRange < Ranges.Count)
                Ranges[_currentRange].Action?.Invoke();
        }
    }

    private int GetCurrentRange()
    {
        for (int i = 0; i < Ranges.Count; i++)
        {
            if (IsAngleInRange(_currentRotation, Ranges[i].MinAngle, Ranges[i].MaxAngle))
                return i;
        }
        return Ranges.Count - 1;
    }

    private bool IsAngleInRange(float angle, float min, float max)
    {
        if (min < max)
            return angle >= min && angle <= max;
        else
            return angle >= min || angle <= max;
    }


    public float CurrentRotation => _currentRotation;
}