public class Prontuario : IProntuario
{
    private readonly string _paciente;

    public Prontuario(string paciente)
    {
        _paciente = paciente;
    }

    public void Visualizar()
    {
        Console.WriteLine($"Prontuário do paciente {_paciente}");
        Console.WriteLine("Diagnóstico: Gripe");
        Console.WriteLine("Prescrição: Repouso e hidratação");
    }
}