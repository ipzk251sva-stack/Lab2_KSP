using System;
using System.Collections.Generic;

class Personazh
{
    public string Name;
    public string Role;
    public List<string> Osoblyvosti = new List<string>();

    public void PokazatyInformaciyu()
    {
        Console.WriteLine("Iм'я: " + Name);
        Console.WriteLine("Роль: " + Role);
        Console.WriteLine("Особливостi: " + string.Join(", ", Osoblyvosti));
    }
}

class BudivelnykPersonazha
{
    private Personazh _personazh = new Personazh();
    public BudivelnykPersonazha VstanovytyImya(string imya)
    {
        _personazh.Name = imya;
        return this;
    }
    public BudivelnykPersonazha VstanovytyRol(string rol)
    {
        _personazh.Role = rol;
        return this;
    }
    public BudivelnykPersonazha DodatyOsoblyvist(string osoblyvist)
    {
        _personazh.Osoblyvosti.Add(osoblyvist);
        return this;
    }
    public Personazh Zibraty()
    {
        return _personazh;
    }
}
class Program
{
    static void Main(string[] args)
    {
        //створення героя
        BudivelnykPersonazha budivelnykHeroja = new BudivelnykPersonazha();
        Personazh heroj = budivelnykHeroja
            .VstanovytyImya("Герой")
            .VstanovytyRol("Воїн")
            .DodatyOsoblyvist("Меч")
            .DodatyOsoblyvist("Щит")
            .Zibraty();
        Console.WriteLine("Герой:");
        heroj.PokazatyInformaciyu();
        //створення ворога
        BudivelnykPersonazha budivelnykVoroga = new BudivelnykPersonazha();
        Personazh vorog = budivelnykVoroga
            .VstanovytyImya("Ворог")
            .VstanovytyRol("Темний маг")
            .DodatyOsoblyvist("Посох")
            .DodatyOsoblyvist("Темна магiя")
            .Zibraty();
        Console.WriteLine("\nВорог:");
        vorog.PokazatyInformaciyu();
    }
}