using UnityEngine;

public class KnobView : MonoBehaviour
{
    [SerializeField] private Transform _knobTransform;
    [SerializeField] private BacklightEffect _backlightEffect;

    public void Rotate(float angle) => _knobTransform.localEulerAngles = new Vector3(-4.635f, 0, angle);

    public bool IsHighlighted => _backlightEffect.IsHighlighted;
}