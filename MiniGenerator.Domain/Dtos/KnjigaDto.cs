namespace MiniGenerator.Domain.Dtos
{
    public class KnjigaDto
    {
        public int Id { get; set; }
        public string ISBN { get; set; } = string.Empty;
        public string Naziv { get; set; } = string.Empty;
        public int GodinaIzdanja { get; set; }
        public int BrojStrana { get; set; }
        public decimal Cena { get; set; }
        public int AutorId { get; set; }
    }
}
