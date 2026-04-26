class HistorialClinico
{
    public string Diagnostico {get;  set;}
    public string Tratamiento {get;  set;}


    public void MostrarHistorial()
    {
        Console.WriteLine("Diagnostico " + Diagnostico);
        Console.WriteLine("Tratamiento " + Tratamiento);

    }
    
}