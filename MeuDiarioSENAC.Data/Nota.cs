public class Nota
{
    public int Id { get; set; }              // opcional, usado para identificar no banco
    public string Titulo { get; set; }
    public DateTime Data { get; set; }
    public string Conteudo { get; set; }

    public Nota(string titulo, string conteudo)
    {
        Titulo = titulo;
        Conteudo = conteudo;
        Data = DateTime.Now; // sempre pega a data atual
    }
}
