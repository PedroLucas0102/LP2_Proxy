public class ProntuarioProxy : IProntuario
{
    private readonly Usuario _usuario;
    private readonly Prontuario _prontuario;

    public ProntuarioProxy(Usuario usuario, string paciente)
    {
        _usuario = usuario;
        _prontuario = new Prontuario(paciente);
    }

    public void Visualizar()
    {
        if (_usuario.Perfil == "Medico" ||
            _usuario.Perfil == "Enfermeiro")
        {
            Console.WriteLine(
                $"Acesso autorizado para {_usuario.Nome}"
            );

            _prontuario.Visualizar();
        }
        else
        {
            Console.WriteLine(
                $"Acesso negado para {_usuario.Nome}"
            );
        }
    }
}