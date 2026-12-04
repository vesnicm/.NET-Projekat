using MiniGenerator.Domain;
using MiniGenerator.Domain.Dtos;
using MiniGenerator.Reflection;

namespace MiniGenerator.Tests
{
    public class ReflectionMapperTests
    {
        //KNJIGA

        [Fact]
        public void Map_Knjiga_KopiraSvaSvojstva()
        {
            var knjiga = NapraviKnjigu();                               //Pravii objekat sa popupunjenim poljima
            var dto = ReflectionMapper.Map<Knjiga, KnjigaDto>(knjiga);  //Poziv mappera
            ProveriKnjigu(knjiga, dto);                                 //Proredi polja
        }

        [Fact]
        public void MapCached_Knjiga_KopiraSvaSvojstva()
        {
            var knjiga = NapraviKnjigu();
            var dto = ReflectionMapper.MapCached<Knjiga, KnjigaDto>(knjiga);
            ProveriKnjigu(knjiga, dto);
        }

        //AUTOR

        [Fact]
        public void Map_Autor_KopiraSvaSvojstva()
        {
            var autor = NapraviAutora();
            var dto = ReflectionMapper.Map<Autor, AutorDto>(autor);
            ProveriAutora(autor, dto);
        }

        [Fact]
        public void MapCached_Autor_KopiraSvaSvojstva()
        {
            var autor = NapraviAutora();
            var dto = ReflectionMapper.MapCached<Autor, AutorDto>(autor);
            ProveriAutora(autor, dto);
        }

        //Helper metode

        private static Knjiga NapraviKnjigu() => new Knjiga
        {
            Id = 1,
            ISBN = "978-86-521-2838-4",
            Naslov = "Na Drini ćuprija",
            GodinaIzdanja = 1945,
            BrojStrana = 380,
            Cena = 1299.99m,
            AutorId = 7
        };

        private static Autor NapraviAutora() => new Autor
        {
            Id = 7,
            Ime = "Ivo",
            Prezime = "Andrić",
            DatumRodjenja = new DateTime(1892, 10, 9),
            Drzava = "Jugoslavija",
            Aktivan = true
        };

        private static void ProveriKnjigu(Knjiga knjiga, KnjigaDto dto)
        {
            Assert.Equal(knjiga.Id, dto.Id);
            Assert.Equal(knjiga.ISBN, dto.ISBN);
            Assert.Equal(knjiga.Naslov, dto.Naziv);
            Assert.Equal(knjiga.GodinaIzdanja, dto.GodinaIzdanja);
            Assert.Equal(knjiga.BrojStrana, dto.BrojStrana);
            Assert.Equal(knjiga.Cena, dto.Cena);
            Assert.Equal(knjiga.AutorId, dto.AutorId);
        }

        private static void ProveriAutora(Autor autor, AutorDto dto)
        {
            Assert.Equal(autor.Id, dto.Id);
            Assert.Equal(autor.Ime, dto.Ime);
            Assert.Equal(autor.Prezime, dto.Prezime);
            Assert.Equal(autor.DatumRodjenja, dto.DatumRodjenja);
            Assert.Equal(autor.Drzava, dto.Drzava);
            Assert.Equal(autor.Aktivan, dto.Aktivan);
        }
    }
}
