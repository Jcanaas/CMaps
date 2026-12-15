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
        var elements = q.OrderBy(l => l.Nom).Skip((pagina - 1) * mida).Take(mida).ToList();        
        return(elements, total);
        
        
    }

    public LlocPublic Detall(int id)
    {
        LlocPublic lloc = ctx.Llocs.Find(id);
        if (lloc == null)
        {
            throw new NoTrobatException($"El lloc amb el id {id} no existeix");
        }
        
        return lloc ;
    }

    public record Mitjanes(double? Neteja, double? Olor, double? Privacitat, double? Global);

    public Mitjanes PuntuacioMitjana(int idLloc)
    {
        var ressenyes = ctx.Ressenyes.Where(r => r.LlocId == idLloc);
        
        double? neteja     = ressenyes.Average(r => (double?)r.Neteja);
        double? olor       = ressenyes.Average(r => (double?)r.Olor);
        double? privacitat = ressenyes.Average(r => (double?)r.Privacitat);
        
        double? global = (neteja + olor + privacitat) / 3;
        
        return new Mitjanes(neteja, olor,privacitat,global  );
    }
}