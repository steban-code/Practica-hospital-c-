abstract class PersonalHospital
{
    public  string Nombre {get; protected set;}
    public string  Apellido {get; protected set;}
    public int Edad {get; protected set;}
    
    public virtual void PedirDatosPersonales()
    {
    
        Console.WriteLine("Dame el nombre");
        Nombre = Console.ReadLine();
        Console.WriteLine("Dame el Apellido");
        Apellido = Console.ReadLine();
        Console.WriteLine("Dame el edad");
        Edad = int.Parse(Console.ReadLine());
    }
    public virtual void MostrarDatosPersonales()
    {
        Console.WriteLine("Nombre " + Nombre + " Apellido " + Apellido + " edad " + Edad);
    }
}