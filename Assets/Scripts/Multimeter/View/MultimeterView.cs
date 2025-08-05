using UnityEngine;

public class MultimeterView : MonoBehaviour
{
    [SerializeField] private BacklightEffect[] _interactableParts;

    public BacklightEffect[] InteractableParts => _interactableParts;

    public void Initialize()
    {
        foreach (var part in _interactableParts)
            part.SetHighlight(false);
    }
}