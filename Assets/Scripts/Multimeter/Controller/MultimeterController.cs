using UnityEngine;
using static TextModel;

public class MultimeterController : MonoBehaviour
{
    [SerializeField] private MultimeterView _multimeterView;
    [SerializeField] private KnobView _knobView;
    [SerializeField] private TextView _textView;

    private MultimeterModel _multimeterModel = new MultimeterModel();
    private KnobModel _knobModel = new KnobModel();
    private TextModel _textModel = new TextModel();
    private DeviceModel _deviceModel = new DeviceModel();



    private Camera _mainCamera;
    private BacklightEffect _lastHitPart;

    private void Awake()
    {
        _mainCamera = Camera.main;
        _multimeterView.Initialize();

        InitializeKnobRanges();
    }

    private void InitializeKnobRanges()
    {
        _knobModel.Ranges.Add(new KnobModel.Range
        {
            MinAngle = 40f,
            MaxAngle = 50f,
            Action = AmperageAction
        });
        _knobModel.Ranges.Add(new KnobModel.Range
        {
            MinAngle = 130f,
            MaxAngle = 140f,
            Action = ResistanceAction
        });
        _knobModel.Ranges.Add(new KnobModel.Range
        {
            MinAngle = 230f,
            MaxAngle = 240f,
            Action = DCAction
        });
        _knobModel.Ranges.Add(new KnobModel.Range
        {
            MinAngle = 310f,
            MaxAngle = 320f,
            Action = ACAction
        });
        _knobModel.Ranges.Add(new KnobModel.Range
        {
            Action = NeutralAction
        });
    }

    private void Update()
    {
        HandleHighlight();
        HandleKnobRotation();
    }

    private void HandleHighlight()
    {
        Ray ray = _mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        BacklightEffect hitPart = null;

        if (Physics.Raycast(ray, out hit))
            hitPart = hit.collider.GetComponent<BacklightEffect>();

        if (hitPart != _lastHitPart)
        {
            _multimeterModel.BacklightPart(hitPart);
            _lastHitPart = hitPart;
        }
    }

    private void HandleKnobRotation()
    {
        if (_knobView.IsHighlighted)
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll != 0)
            {
                _knobModel.Rotate(scroll);
                _knobView.Rotate(_knobModel.CurrentRotation);
            }
        }
    }


    private void HandleModeAction(Mode mode)
    {
        MultimeterOutInfo multimeterOutInfo = _textModel.GetMeasurement(mode, _deviceModel.Device);
        _textView.ChangeInfoText(multimeterOutInfo);
        _textView.ChangeScreenText(multimeterOutInfo.ScreenText);
    }

    private void NeutralAction() => HandleModeAction(Mode.Neutral);
    private void ResistanceAction() => HandleModeAction(Mode.Resistance);
    private void AmperageAction() => HandleModeAction(Mode.Amperage);
    private void DCAction() => HandleModeAction(Mode.DC);
    private void ACAction() => HandleModeAction(Mode.AC);
}