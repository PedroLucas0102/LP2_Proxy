class Program
{
    static void Main()
    {
        Usuario medico =
            new Usuario("Dr. João", "Medico");

        Usuario paciente =
            new Usuario("Carlos", "Paciente");

        IProntuario prontuario1 =
            new ProntuarioProxy(medico, "Maria");

        IProntuario prontuario2 =
            new ProntuarioProxy(paciente, "Maria");
            
        Console.WriteLine("=== Médico ===");
        prontuario1.Visualizar();

        Console.WriteLine();

        Console.WriteLine("=== Paciente ===");
        prontuario2.Visualizar();

    }
}