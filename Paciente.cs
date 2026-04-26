class Paciente : PersonalHospital
{
    public string Consulta {get; protected set;}

    //Compocicion 
    private HistorialClinico historialClinico;
    public Paciente()
    {
        historialClinico = new HistorialClinico();
    }

    public override void PedirDatosPersonales()
    {
        base.PedirDatosPersonales();
        Console.WriteLine("¿ Cual es la razon de su consulta ?");
        Consulta = Console.ReadLine();

        //datos de la hisrotia clinica
        Console.WriteLine("Escribe el diagnostico");
        historialClinico.Diagnostico = Console.ReadLine();
        Console.WriteLine("Escribe el tratamiento");
        historialClinico.Tratamiento = Console.ReadLine();

    }
    public override void MostrarDatosPersonales()
    {
        base.MostrarDatosPersonales();
        Console.WriteLine("Razon de consulta: " + Consulta );
        
    }
    public void ConsultaEspera()
    {
        
        Console.WriteLine("El paciente este en espera ");
        Console.WriteLine(Consulta);
    }
    
}