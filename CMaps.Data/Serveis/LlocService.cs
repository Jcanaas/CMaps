using CMaps.Data.Entitats;
using CMaps.Data.Excepcions;
using Microsoft.EntityFrameworkCore;

namespace CMaps.Data.Serveis;

public class LlocService(CMapsContext ctx)
{
    
    
    public (List<LlocPublic> Elements, int Total) Llistat(int? idZona, string? cerca, TipusLloc? tipus, int pagina, int mida)
    {
        if (mida > 50) mida = 50;
        if (mida < 1 || pagina < 1)
        {
            pagina = 1;
            mida = 20;
        }
        IQueryable<LlocPublic> q = ctx.Llocs;
        if (idZona != null) q = q.Where(l => l.ZonaId == idZona);
        if (tipus != null) q = q.Where(l => l.Tipus == tipus);
        if (!string.IsNullOrWhiteSpace(cerca))
        {
            q = q.Where(l => EF.Functions.Like(l.Nom, $"%{cerca}%"));
        }
        int total = q.Count();
        var elements = q.OrderBy(l => l.Nom).Skip((pagina - 1) * mida).Take(mida).Include(l => l.Ressenyes).ToList();
        
        return(elements, total);
        
        throw new NotImplementedException();
    }

    public LlocPublic Detall(int id)
    {
        LlocPublic lloc = ctx.Llocs.Find(id);
        if (lloc == null)
        {
            throw new NoTrobatException($"El llibre amb el id {id} no existeix");
        }
        
        return lloc ;
    }

}