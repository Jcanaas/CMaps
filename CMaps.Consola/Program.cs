using CMaps.Data.Entitats;
using CMaps.Data.Excepcions;
using CMaps.Data.Serveis;
using var ctx = new CMapsContext();



ctx.Database.EnsureDeleted();
ctx.Database.EnsureCreated();

var llocs = new LlocService(ctx);
var ressenyes = new RessenyaService(ctx);
var zones = new ZonaService(ctx);



string F(double? d) => d?.ToString("0.00") ?? "null";

void PintaZona(Zona z, int nivell)
{
    Console.WriteLine(new string(' ', nivell * 2) + z.Nom);
    foreach (var filla in z.FillsZonas) PintaZona(filla, nivell + 1);
}

void Prova(string que, Action accio)
{
    try { accio(); Console.WriteLine($"{que}: no ha fallat!"); }
    catch (CMapsException e) { Console.WriteLine($"{que}: {e.GetType().Name} - {e.Message}"); }
}
Console.WriteLine("== Arbre de zones");
foreach (var arrel in zones.Arrels()) PintaZona(arrel, 0);

Console.WriteLine("\n== Llistat (cerca 'lavabo')");
var (elements, total) = llocs.Llistat(null, "lavabo", null, 1, 10);
Console.WriteLine($"Total: {total}");
foreach (var l in elements)
    Console.WriteLine($"  {l.Nom} - {l.Ressenyes.Count} ressenyes");

Console.WriteLine("\n== Detall i mitjanes");
foreach (var id in new[] { 1, 6 })
{
    var l = llocs.Detall(id);
    var m = llocs.PuntuacioMitjana(id);
    Console.WriteLine($"{l.Nom} ({l.Zona.Nom}, creat per {l.Creador.NomUsuari}): " +
                      $"neteja={F(m.Neteja)} olor={F(m.Olor)} privacitat={F(m.Privacitat)} global={F(m.Global)}");
}
Console.WriteLine("\n== Ressenya correcta");
var autor = ctx.Usuaris.Find(2)!;
int karmaAbans = autor.Karma;
var nova = ressenyes.Afegir(6, 2, new Ressenya { Neteja = 4, Olor = 4, Privacitat = 4 });
Console.WriteLine($"Ressenya {nova.IdRessenya} de {nova.Usuari.NomUsuari}. Karma: {karmaAbans} -> {autor.Karma}");


Console.WriteLine("\n== Errors d'Afegir");
Prova("Duplicada",            () => ressenyes.Afegir(1, 2, new Ressenya { Neteja = 4, Olor = 4, Privacitat = 4 }));
Prova("Lloc propi",           () => ressenyes.Afegir(1, 1, new Ressenya { Neteja = 4, Olor = 4, Privacitat = 4 }));
Prova("Criteri fora de rang", () => ressenyes.Afegir(6, 3, new Ressenya { Neteja = 7, Olor = 4, Privacitat = 4 }));
Prova("Lloc inexistent",      () => ressenyes.Afegir(999, 1, new Ressenya { Neteja = 4, Olor = 4, Privacitat = 4 }));
Prova("Lloc tancat",          () => ressenyes.Afegir(10, 1, new Ressenya { Neteja = 4, Olor = 4, Privacitat = 4 }));


Console.WriteLine("\n== Ressenyes del lloc 1 per 'millors'");
foreach (var r in ressenyes.DeLloc(1, "millors", 1, 10).Elements)
    Console.WriteLine($"  {r.Usuari.NomUsuari}: {r.Neteja + r.Olor + r.Privacitat} punts");

