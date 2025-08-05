public class DeviceModel
{
    public struct DeviceInfo
    {
        public float Resistance;
        public float Power;
    }


    // В тз не дана задача обеспечить возможность менять подключаемое устройство, но я добавил задел на это
    public DeviceInfo Device => new DeviceInfo() { Resistance = 1000, Power = 400 };
}
