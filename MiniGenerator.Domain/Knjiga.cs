namespace MiniGenerator.Domain
{
    [MiniGenerator.GenerateDto]
    public partial class Knjiga
    {
        public int Id { get; set; }
        public string ISBN { get; set; }
        public string Naziv { get; set; }
        public int GodinaIzdanja { get; set; }
        public int BrojStrana { get; set; }
        public decimal Cena { get; set; }
        public int AutorId { get; set; }
    }
}
