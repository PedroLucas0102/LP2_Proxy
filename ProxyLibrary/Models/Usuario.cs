public class Usuario
{
    public string Nome { get; set; }
    public string Perfil { get; set; }

    public Usuario(string nome, string perfil)
    {
        Nome = nome;
        Perfil = perfil;
    }
}