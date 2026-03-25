using System;

class Device
{
    public string Type;
    public string Brand;
    public Device(string type, string brand)
    {
        Type = type;
        Brand = brand;
    }
    public void ShowInfo()
    {
        Console.WriteLine("Пристрої: " + Type + ", Бренди: " + Brand);
    }
}
class DeviceFactory
{
    public Device CreateIProneDevice()
    {
        return new Device("Smartphone", "IProne");
    }
    public Device CreateKiaomiDevice()
    {
        return new Device("Laptop", "Kiaomi");
    }
    public Device CreateBalaxyDevice()
    {
        return new Device("EBook", "Balaxy");
    }
}
class FabricaDevices
{
    static void Main(string[] args)
    {
        DeviceFactory factory = new DeviceFactory();
        Device iprone = factory.CreateIProneDevice();
        iprone.ShowInfo();
        Device kiaomi = factory.CreateKiaomiDevice();
        kiaomi.ShowInfo();
        Device balaxy = factory.CreateBalaxyDevice();
        balaxy.ShowInfo();
    }
}