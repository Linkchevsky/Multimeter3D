public class MultimeterModel
{
    private BacklightEffect _currentlyBacklightedPart;

    public void BacklightPart(BacklightEffect part)
    {
        if (_currentlyBacklightedPart != null)
            _currentlyBacklightedPart.SetHighlight(false);

        if (part != null)
            part.SetHighlight(true);

        _currentlyBacklightedPart = part;
    }
}