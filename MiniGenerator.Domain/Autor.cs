namespace MiniGenerator.Domain
{
    [MiniGenerator.GenerateDto]
    public partial class Autor
    {
        public int Id { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public DateTime DatumRodjenja { get; set; }
        public string Drzava { get; set; }
        public bool Aktivan { get; set; }

    }
}
