using CMaps.Data.Entitats;

namespace CMaps.Data.Serveis;

public class ZonaService(CMapsContext ctx)
{
    public List<Zona> Arrels()
    {
        return ctx.Zones.Where(z => z.IdZonaPare == null).ToList();
    }
}