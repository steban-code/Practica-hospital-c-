class Medico : PersonalHospital{

    public string especialidad {get; protected set;}
    public string AñosServicios {get; protected set;}

    public override void PedirDatosPersonales()
    {
        base.PedirDatosPersonales();
        Console.WriteLine("Escribe tu especialidad");
        especialidad = Console.ReadLine();
        Console.WriteLine("Cuantos años de servicio tienes");
        AñosServicios = Console.ReadLine();

    }

    public override void MostrarDatosPersonales()
    {
        base.MostrarDatosPersonales();
        Console.WriteLine("Tu especialida es " + especialidad);
        Console.WriteLine("Años de servicio " + AñosServicios);

    }
    public void ServicioMedico()
    {
        
        Console.WriteLine("El medico esta en servicio");
    }

    //asociacion medico paciente 
    public void AtenderPaciente(Paciente paciente)
    {
        Console.WriteLine("El medico " + Nombre + " Esta atenciendo al " + paciente.Nombre);
    }
}