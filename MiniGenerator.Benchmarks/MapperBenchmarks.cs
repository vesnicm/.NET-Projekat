using BenchmarkDotNet.Attributes;
using MiniGenerator.Domain;
using MiniGenerator.Domain.Dtos;
using MiniGenerator.Reflection;

namespace MiniGenerator.Benchmarks
{
    [MemoryDiagnoser]
    public class MapperBenchmarks
    {
        private const int Broj = 100_000;
        private Knjiga[] _knjige = null!;

        [GlobalSetup]
        public void Setup()
        {
            _knjige = new Knjiga[Broj];
            for (int i = 0; i < Broj; i++)
            {
                _knjige[i] = new Knjiga
                {
                    Id = i,
                    ISBN = $"978-86-{i:D7}",
                    Naslov = $"Knjiga {i}",
                    GodinaIzdanja = 1900 + i % 125,
                    BrojStrana = 100 + i % 900,
                    Cena = 500m + i % 3000,
                    AutorId = i % 1000
                };
            }
        }

        [Benchmark(Baseline = true)]
        public KnjigaDto[] Map()
        {
            var rezultat = new KnjigaDto[Broj];
            for (int i = 0; i < Broj; i++)
                rezultat[i] = ReflectionMapper.Map<Knjiga, KnjigaDto>(_knjige[i]);
            return rezultat;
        }

        [Benchmark]
        public KnjigaDto[] MapCached()
        {
            var rezultat = new KnjigaDto[Broj];
            for (int i = 0; i < Broj; i++)
                rezultat[i] = ReflectionMapper.MapCached<Knjiga, KnjigaDto>(_knjige[i]);
            return rezultat;
        }
    }
}