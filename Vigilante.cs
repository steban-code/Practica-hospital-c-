class Vigilante : PersonalHospital
{
    public string Cargo {get; protected set;}

    public override void MostrarDatosPersonales()
    {
        base.MostrarDatosPersonales();
        Console.WriteLine("Escribe tu Cargo");
        Cargo = Console.ReadLine();
        Console.WriteLine("Tu especialida es " + Cargo);
    }
    public void ServicioVigilante()
    {
        
        Console.WriteLine("Este vigilando la puerta ");
    }
    
}