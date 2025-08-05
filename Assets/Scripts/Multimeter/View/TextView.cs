using TMPro;
using UnityEngine;

public class TextView : MonoBehaviour
{
    [SerializeField] private TextMeshPro _screenText;
    [SerializeField] private TextMeshProUGUI _infoText;

    public void ChangeScreenText(string text) => _screenText.text = text;

    public void ChangeInfoText(TextModel.MultimeterOutInfo info) => _infoText.text = $"V {info.DC}\nA {info.Amperage}\n~ {info.AC}\nΩ {info.Resistance}";
}
