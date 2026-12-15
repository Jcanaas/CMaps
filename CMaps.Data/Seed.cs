using CMaps.Data.Entitats;
using Microsoft.EntityFrameworkCore;

namespace CMaps.Data;

public class Seed
{

    private static DateTime D(int dia, int hora = 10) => new(2026, 10, dia, hora, 0, 0, DateTimeKind.Utc);

    public static void Aplicar(ModelBuilder mb)
    {

        mb.Entity<Zona>().HasData(
            new Zona { IdZona = 1, Nom = "Catalunya", Tipus = TipusZona.PAIS },
            new Zona { IdZona = 2, Nom = "Vallès Occidental", Tipus = TipusZona.COMARCA, IdZonaPare = 1 },
            new Zona { IdZona = 3, Nom = "Sabadell", Tipus = TipusZona.MUNICIPI, IdZonaPare = 2 },
            new Zona { IdZona = 4, Nom = "Terrassa", Tipus = TipusZona.MUNICIPI, IdZonaPare = 2 },
            new Zona { IdZona = 5, Nom = "Centre (Sabadell)", Tipus = TipusZona.BARRI, IdZonaPare = 3 },
            new Zona { IdZona = 6, Nom = "Can Deu", Tipus = TipusZona.BARRI, IdZonaPare = 3 },
            new Zona { IdZona = 7, Nom = "La Creu Alta", Tipus = TipusZona.BARRI, IdZonaPare = 3 },
            new Zona { IdZona = 8, Nom = "Centre (Terrassa)", Tipus = TipusZona.BARRI, IdZonaPare = 4 },
            new Zona { IdZona = 9, Nom = "Ca n'Aurell", Tipus = TipusZona.BARRI, IdZonaPare = 4 },
            new Zona { IdZona = 10, Nom = "Vallparadís", Tipus = TipusZona.BARRI, IdZonaPare = 4 }
        );

 
        mb.Entity<Usuari>().HasData(
            new Usuari { UsuariID = 1, NomUsuari = "marta_sbd", Email = "marta@example.com", DataRegistre = D(1), Karma = 8 },
            new Usuari { UsuariID = 2, NomUsuari = "pau_ruta", Email = "pau@example.com", DataRegistre = D(1), Karma = 6 },
            new Usuari { UsuariID = 3, NomUsuari = "laia_viatja", Email = "laia@example.com", DataRegistre = D(2), Karma = 6 },
            new Usuari { UsuariID = 4, NomUsuari = "joan_trs", Email = "joan@example.com", DataRegistre = D(2), Karma = 4 },
            new Usuari { UsuariID = 5, NomUsuari = "nuria_mapa", Email = "nuria@example.com", DataRegistre = D(3), Karma = 6 }
        );

        mb.Entity<LlocPublic>().HasData(
            new LlocPublic { LlocID = 1, Nom = "Lavabo Plaça Sant Roc", Adreca = "Plaça de Sant Roc, Sabadell", Tipus = TipusLloc.LAVABO, EsGratuit = true, Accessible = true, TeCanviador = true, Unisex = true, Horari = "24h", Latitud = 41.5463, Longitud = 2.1086, ZonaId = 5, IdCreador = 1, DataAlta = D(4) },
            new LlocPublic { LlocID = 2, Nom = "Estació FGC Sabadell Centre", Adreca = "Plaça de la Estació, Sabadell", Tipus = TipusLloc.ESTACIO, EsGratuit = true, Accessible = true, TeCanviador = false, Unisex = true, Horari = "05:00-24:00", Latitud = 41.5488, Longitud = 2.1076, ZonaId = 5, IdCreador = 2, DataAlta = D(4) },
            new LlocPublic { LlocID = 3, Nom = "Parc Catalunya", Adreca = "Carrer de Sant Quirze, Sabadell", Tipus = TipusLloc.PRAT, EsGratuit = true, Accessible = true, TeCanviador = false, Unisex = true, Horari = "24h", Latitud = 41.5396, Longitud = 2.1013, ZonaId = 7, IdCreador = 3, DataAlta = D(5) },
            new LlocPublic { LlocID = 4, Nom = "Gasolinera Ronda Zamenhof", Adreca = "Ronda de Zamenhof, Sabadell", Tipus = TipusLloc.GASOLINERA, EsGratuit = true, Accessible = true, TeCanviador = false, Unisex = true, Horari = "06:00-23:00", Latitud = 41.5530, Longitud = 2.1130, ZonaId = 5, IdCreador = 4, DataAlta = D(5) },
            new LlocPublic { LlocID = 5, Nom = "Lavabo de pagament Mercat", Adreca = "Carrer del Mercat, Sabadell", Tipus = TipusLloc.LAVABO, EsGratuit = false, Preu = 0.50m, Accessible = false, TeCanviador = false, Unisex = false, Horari = "09:00-20:00", Latitud = 41.5480, Longitud = 2.1050, ZonaId = 5, IdCreador = 5, DataAlta = D(6) },
            new LlocPublic { LlocID = 6, Nom = "Bosc de Can Deu", Adreca = "Camí de Can Deu, Sabadell", Tipus = TipusLloc.BOSC, EsGratuit = true, Accessible = false, TeCanviador = false, Unisex = true, Latitud = 41.5590, Longitud = 2.0870, ZonaId = 6, IdCreador = 1, DataAlta = D(6) },
            new LlocPublic { LlocID = 7, Nom = "Estació FGC Terrassa Rambla", Adreca = "Rambla d'Ègara, Terrassa", Tipus = TipusLloc.ESTACIO, EsGratuit = true, Accessible = true, TeCanviador = true, Unisex = true, Horari = "05:00-24:00", Latitud = 41.5633, Longitud = 2.0089, ZonaId = 8, IdCreador = 2, DataAlta = D(7) },
            new LlocPublic { LlocID = 8, Nom = "Prat del Parc de Vallparadís", Adreca = "Parc de Vallparadís, Terrassa", Tipus = TipusLloc.PRAT, EsGratuit = true, Accessible = true, TeCanviador = false, Unisex = true, Latitud = 41.5600, Longitud = 2.0110, ZonaId = 10, IdCreador = 3, Estat = Estat.PENDENT_REVISIO, DataAlta = D(7) },
            new LlocPublic { LlocID = 9, Nom = "Vestidors Piscina Municipal", Adreca = "Carrer de Sant Pere, Terrassa", Tipus = TipusLloc.VESTIDOR, EsGratuit = false, Preu = 2.50m, Accessible = true, TeCanviador = true, Unisex = false, Horari = "07:00-22:00", Latitud = 41.5700, Longitud = 2.0130, ZonaId = 9, IdCreador = 4, DataAlta = D(8) },
            new LlocPublic { LlocID = 10, Nom = "Gasolinera Terrassa Nord", Adreca = "Avinguda de Béjar, Terrassa", Tipus = TipusLloc.GASOLINERA, EsGratuit = true, Accessible = false, TeCanviador = false, Unisex = true, Latitud = 41.5580, Longitud = 2.0000, ZonaId = 8, IdCreador = 5, Estat = Estat.TANCAT, DataAlta = D(8) }
        );

        mb.Entity<Ressenya>().HasData(
            new Ressenya { IdRessenya = 1, LlocId = 1, IdUsuari = 2, Neteja = 5, Olor = 4, Privacitat = 4, Comentari = "Molt net i ben cuidat.", Data = D(10) },
            new Ressenya { IdRessenya = 2, LlocId = 1, IdUsuari = 3, Neteja = 4, Olor = 4, Privacitat = 5, Comentari = "Va bé per anar de pas.", Data = D(11) },
            new Ressenya { IdRessenya = 3, LlocId = 1, IdUsuari = 4, Neteja = 3, Olor = 3, Privacitat = 4, Comentari = null, Data = D(12) },
            new Ressenya { IdRessenya = 4, LlocId = 1, IdUsuari = 5, Neteja = 5, Olor = 5, Privacitat = 4, Comentari = "El millor de la zona.", Data = D(13) },
            new Ressenya { IdRessenya = 5, LlocId = 2, IdUsuari = 1, Neteja = 3, Olor = 2, Privacitat = 3, Comentari = "Podria estar més net.", Data = D(10) },
            new Ressenya { IdRessenya = 6, LlocId = 2, IdUsuari = 3, Neteja = 4, Olor = 3, Privacitat = 4, Comentari = null, Data = D(11) },
            new Ressenya { IdRessenya = 7, LlocId = 3, IdUsuari = 1, Neteja = 4, Olor = 5, Privacitat = 3, Comentari = "Molt agradable per passejar.", Data = D(12) },
            new Ressenya { IdRessenya = 8, LlocId = 3, IdUsuari = 2, Neteja = 5, Olor = 5, Privacitat = 4, Comentari = null, Data = D(13) },
            new Ressenya { IdRessenya = 9, LlocId = 4, IdUsuari = 1, Neteja = 2, Olor = 2, Privacitat = 3, Comentari = "Millorable.", Data = D(14) },
            new Ressenya { IdRessenya = 10, LlocId = 4, IdUsuari = 3, Neteja = 3, Olor = 3, Privacitat = 3, Comentari = null, Data = D(14) },
            new Ressenya { IdRessenya = 11, LlocId = 5, IdUsuari = 2, Neteja = 4, Olor = 4, Privacitat = 5, Comentari = "Val els 50 cèntims.", Data = D(15) },
            new Ressenya { IdRessenya = 12, LlocId = 7, IdUsuari = 1, Neteja = 4, Olor = 3, Privacitat = 4, Comentari = null, Data = D(15) },
            new Ressenya { IdRessenya = 13, LlocId = 7, IdUsuari = 4, Neteja = 5, Olor = 4, Privacitat = 4, Comentari = "Adaptat i espaiós.", Data = D(16) },
            new Ressenya { IdRessenya = 14, LlocId = 7, IdUsuari = 5, Neteja = 3, Olor = 3, Privacitat = 2, Comentari = null, Data = D(16) },
            new Ressenya { IdRessenya = 15, LlocId = 9, IdUsuari = 5, Neteja = 5, Olor = 5, Privacitat = 5, Comentari = "Impecable.", Data = D(17) }
        );
    }
}
