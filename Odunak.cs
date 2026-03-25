using System;

class Authenticator
{
    private static Authenticator? instance;
    private static readonly object lockObject = new object();
    private Authenticator()
    {
        Console.WriteLine("Authenticator створено");
    }
    public static Authenticator I()
    {
        if (instance == null)
        {
            lock (lockObject)
            {
                if (instance == null)
                {
                    instance = new Authenticator();
                }
            }
        }
        return instance;
    }
    public void Authenticate()
    {
        Console.WriteLine("јутентифiкацi€ успiшна");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Authenticator auth1 = Authenticator.I();
        auth1.Authenticate();

        Authenticator auth2 = Authenticator.I();
        auth2.Authenticate();

        Console.WriteLine("auth1 i auth2 посилаютьс€ на один i той самий екземпл€р: " + (auth1 == auth2));
    }
}