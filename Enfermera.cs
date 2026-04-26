class Enfermera : PersonalHospital
{
    
    public string Area {get; protected set;}

    public override void MostrarDatosPersonales()
    {
        base.MostrarDatosPersonales();
        Console.WriteLine("Escribe tu Area");
        Area = Console.ReadLine();
        Console.WriteLine("Tu especialida es " + Area);
    }
    public void ServicioEnfermera()
    {
        Console.WriteLine("Esta tomando signos vitales");
    }
}