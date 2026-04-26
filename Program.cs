Medico medico1 = new Medico();
Enfermera enfermera1 = new Enfermera();
Vigilante vigilante1 = new Vigilante();
Paciente paciente1 = new Paciente();
int opcion;
do{
Console.WriteLine("**********************************************");
Console.WriteLine("Este es el menu del sistema del hospital");
Console.WriteLine("**********************************************");
Console.WriteLine("1 medico , 2 enfermera, 3 vigilante  4 Paciente , 5 salir del menu");
opcion = int.Parse(Console.ReadLine());
switch (opcion)
{
    case 1:
    medico1.PedirDatosPersonales();
    medico1.MostrarDatosPersonales();
    medico1.ServicioMedico();
    break;
    case 2:
    enfermera1.MostrarDatosPersonales();
    enfermera1.ServicioEnfermera();
    break;
    case 3:
    vigilante1.MostrarDatosPersonales();
    vigilante1.ServicioVigilante();
    break;
    case 4:
    paciente1.PedirDatosPersonales();
    paciente1.MostrarDatosPersonales();
    medico1.AtenderPaciente(paciente1);
    break;
     case 5:
    Console.WriteLine("Salir ");
    break;
    default:
    Console.WriteLine("Error");
    break;
}
}while(opcion != 5);