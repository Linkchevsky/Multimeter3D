using System;

public class TextModel
{
    public enum Mode
    {
        Neutral,
        Resistance,
        Amperage,
        DC,
        AC
    }

    public struct MultimeterOutInfo
    {
        public string ScreenText;

        public float Resistance;
        public float Amperage;
        public float DC;
        public float AC;
    }


    public MultimeterOutInfo GetMeasurement(Mode mode, DeviceModel.DeviceInfo deviceInfo)
    {
        MultimeterOutInfo multimeterInfo = new MultimeterOutInfo();

        switch (mode)
        {
            case Mode.Neutral:
                multimeterInfo.ScreenText = "0";
                break;


            case Mode.Resistance:
                multimeterInfo.Resistance = deviceInfo.Resistance;
                multimeterInfo.ScreenText = multimeterInfo.Resistance.ToString()[..4];
                break;


            case Mode.Amperage:
                multimeterInfo.Amperage = (float)Math.Round(Math.Sqrt(deviceInfo.Power / deviceInfo.Resistance), 2);
                multimeterInfo.ScreenText = multimeterInfo.Amperage.ToString()[..4];
                break;


            case Mode.DC:
                multimeterInfo.DC = (float)Math.Round(Math.Sqrt(deviceInfo.Power * deviceInfo.Resistance), 2);
                multimeterInfo.ScreenText = multimeterInfo.DC.ToString()[..4];
                break;


            case Mode.AC:
                multimeterInfo.AC = 0.01f;
                multimeterInfo.ScreenText = "0.01";
                break;
        }

        return multimeterInfo;
    }
}
