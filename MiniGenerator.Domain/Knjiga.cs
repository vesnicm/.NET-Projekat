namespace MiniGenerator.Domain
{
    public class Knjiga
    {
        public int Id { get; set; }
        public string ISBN { get; set; }
        public string Naslov { get; set; } //Naziv u naslov
        public int GodinaIzdanja { get; set; }
        public int BrojStrana { get; set; }
        public decimal Cena { get; set; }
        public int AutorId { get; set; }
    }
}
