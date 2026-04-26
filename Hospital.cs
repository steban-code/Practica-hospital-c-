class Hospital
{
    
    private List<Paciente> pacientes;
    private List<Medico> medicos;

    public Hospital(){
        pacientes = new List<Paciente>();
        medicos = new List<Medico>();
    }
    public void AgregarPaciente(Paciente p)
    {
        pacientes.Add(p);

    }
    public void AgregarMedico(Medico m)
    {
        medicos.Add(m);
    }
    public void MostrarPacientes()
    {
        
        foreach(var p in pacientes)
        {
            p.MostrarDatosPersonales();
            Console.WriteLine("*************");
        }
    }
    public void MostrarMedicos()
    {
        
        foreach(var m in medicos)
        {
         m.MostrarDatosPersonales();
         Console.WriteLine("*****************");
        }
    }
}