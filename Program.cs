using System;
using System.Collections.Generic;

abstract class Podpiska
{
    public abstract double Plata();
    public abstract int MinPeriod();
    public abstract List<string> Channels();
}
class DomesticPodpiska : Podpiska
{
    public override double Plata() { 
        return 10.99; 
    }
    public override int MinPeriod() { 
        return 1; 
    }
    public override List<string> Channels() { 
        return new List<string> { "Mega", "1+1", "2+2" }; 
    }
}
class EducationalPodpiska : Podpiska
{
    public override double Plata() { 
        return 5.99; 
    }
    public override int MinPeriod() {
        return 6; 
    }
    public override List<string> Channels() { 
        return new List<string> { "CTB", "Discovery", "NTN" }; 
    }
}
class PremiumPodpiska : Podpiska
{
    public override double Plata() { 
        return 19.99; 
    }
    public override int MinPeriod() { 
        return 12; 
    }
    public override List<string> Channels() { 
        return new List<string> { "Всi канали", "Ексклюзiв", "Без реклами" }; 
    }
}
abstract class PodpiskaCreator
{
    public abstract Podpiska CreatePodpiska();
}
class WebSite : PodpiskaCreator
{
    public override Podpiska CreatePodpiska() { 
        return new DomesticPodpiska(); 
    }
}
class MobileApp : PodpiskaCreator
{
    public override Podpiska CreatePodpiska() { 
        return new EducationalPodpiska(); 
    }
}
class ManagerCall : PodpiskaCreator
{
    public override Podpiska CreatePodpiska() { 
        return new PremiumPodpiska(); 
    }
}
class Program
{
    static void Main(string[] args)
    {
        PodpiskaCreator websiteCreator = new WebSite();
        Podpiska domestic = websiteCreator.CreatePodpiska();
        Console.WriteLine("Domestic Пiдписка:");
        Console.WriteLine("Щомiсячна плата: " + domestic.Plata() + " USD");
        Console.WriteLine("Мiнiмальний перiод: " + domestic.MinPeriod() + " мiсяць");
        Console.WriteLine("Канали: " + string.Join(", ", domestic.Channels()));

        PodpiskaCreator mobileAppCreator = new MobileApp();
        Podpiska educational = mobileAppCreator.CreatePodpiska();
        Console.WriteLine("Educational Пiдписка:");
        Console.WriteLine("Щомiсячна плата: " + educational.Plata() + " USD");
        Console.WriteLine("Мiнiмальний перiод: " + educational.MinPeriod() + " мiсяць");
        Console.WriteLine("Канали: " + string.Join(", ", educational.Channels()));

        PodpiskaCreator managerCallCreator = new ManagerCall();
        Podpiska premium = managerCallCreator.CreatePodpiska();
        Console.WriteLine("Premium Пiдписка:");
        Console.WriteLine("Щомiсячна плата: " + premium.Plata() + " USD");
        Console.WriteLine("Miнiмальний перiод: " + premium.MinPeriod() + " мiсяць");
        Console.WriteLine("Канали: " + string.Join(", ", premium.Channels()));
    }
}