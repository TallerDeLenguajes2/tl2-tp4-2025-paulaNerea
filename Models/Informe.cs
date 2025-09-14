public class Informe
{
    public string titulo {get; set; }
    public List<string> detalles {get; set; }

    public Informe(string titulo, List<string> detalles)
    {
        this.titulo = titulo;
        this.detalles = detalles;
    }
}