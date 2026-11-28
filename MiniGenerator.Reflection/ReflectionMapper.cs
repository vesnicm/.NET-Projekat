using System.Reflection;

namespace MiniGenerator.Reflection
{
    public static class ReflectionMapper
    {
        private const BindingFlags Flags = BindingFlags.Public | BindingFlags.Instance; //Ovim trazimo samo public svojstva i koja nisu static

        //TSource je parametar koji se kopira (Knjiga)
        //TDest je parametar koji se vraca iz ove staticke metode (KnjgaDto)
        public static TDest Map<TSource, TDest>(TSource source) where TDest : new() //Znaci samo tipovi sa praznim konstruktorima
        {
            ArgumentNullException.ThrowIfNull(source); //Ako je source null

            var dest = new TDest(); //npr. prazan KnjigaDto
            var destType = typeof(TDest);

            foreach (var sP in typeof(TSource).GetProperties(Flags)) //Niz sa metapodacima
            {
                if (!sP.CanRead || sP.GetIndexParameters().Length > 0) //Ima li get ili provera da li je svojstvo indekser
                    continue;
                var dP = destType.GetProperty(sP.Name, Flags);
                if (dP is null || !dP.CanWrite) //Ima li set ili da li je null
                    continue;
                if (!dP.PropertyType.IsAssignableFrom(sP.PropertyType)) // da li moze sP.PropertyType da se upise u !dP.PropertyType
                    continue;
                dP.SetValue(dest, sP.GetValue(source)); //pakovanje novog objekta na heap-u
            }

            return dest; //vraca Dto
        }
    }
}
