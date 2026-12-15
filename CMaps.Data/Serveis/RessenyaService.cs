using CMaps.Data.Entitats;
using CMaps.Data.Excepcions;

namespace CMaps.Data.Serveis;

public class RessenyaService(CMapsContext ctx)
{
    public Ressenya Afegir(int idLloc, int idUsuari, Ressenya r)
    {
        var lloc = ctx.Llocs.Find(idLloc) ?? throw new NoTrobatException($"El lloc {idLloc} no existeix");
        var usuari = ctx.Usuaris.Find(idUsuari) ?? throw new NoTrobatException($"L'usuari {idUsuari} no existeix");

        if (lloc.Estat == Estat.TANCAT)
        {
            throw new ConflicteException("Aquest lloc esta tancat");
        }

        if (lloc.IdCreador == idUsuari)
        {
            throw new ProhibitException("No pots ressenyar un lloc creat per tu");
        }
        if (ctx.Ressenyes.Any(x => x.LlocId == idLloc && x.IdUsuari == idUsuari))
        {
            throw new ConflicteException("Ja has ressenyat aquest lloc"); }

        if (r.Neteja is < 1 or > 5 || r.Olor is < 1 or > 5 || r.Privacitat is < 1 or > 5)
        {
            throw new DadesInvalidesException("Els criteris han de estar entre 1 i 5");
        }

        r.LlocId = idLloc;
        r.IdUsuari = idUsuari;
        r.Usuari = usuari;
        r.Data = DateTime.UtcNow;
        usuari.Karma += 2;
        ctx.Ressenyes.Add(r);
        ctx.SaveChanges();

        return r;
    }
    
    public (List<Ressenya> Elements, int Total) DeLloc(int idLloc, string? ordre, int pagina, int mida)
    {
        if (!ctx.Llocs.Any(l => l.LlocID == idLloc)) {
            throw new NoTrobatException($"El lloc {idLloc} no existeix");
        }

        if (mida > 50) mida = 50;
        if (mida < 1 || pagina < 1)
        {
            pagina = 1;
            mida = 20;
        }

        IQueryable<Ressenya> q = ctx.Ressenyes
            .Where(r => r.LlocId == idLloc)
            .OrderByDescending(r => r.Neteja + r.Olor + r.Privacitat);

        int total = q.Count();
        var elements = q.Skip((pagina - 1) * mida).Take(mida).ToList();

        return (elements, total);
    }
}