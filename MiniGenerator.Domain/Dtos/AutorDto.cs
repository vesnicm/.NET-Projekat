namespace MiniGenerator.Domain.Dtos
{
    public class AutorDto
    {
        public int Id { get; set; }
        public string Ime { get; set; } = string.Empty;
        public string Prezime { get; set; } = string.Empty;
        public DateTime DatumRodjenja { get; set; }
        public string Drzava { get; set; } = string.Empty;
        public bool Aktivan { get; set; }
    }
}
