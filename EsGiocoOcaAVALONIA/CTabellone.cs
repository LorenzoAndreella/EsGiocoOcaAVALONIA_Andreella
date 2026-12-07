using System;
using System.Collections.Generic;

namespace EsGiocoOcaAVALONIA;

public class CTabellone
{
    public List<CCasella> Caselle { get; set; }
    public List<CGiocatore> Giocatori { get; set; }
    private const int celleTotali = 63;
    private readonly Random rnd = new Random();

    private int turnoCorrente;
    private int spostamento;
    private int posizionePrima;
    public event EventHandler<string>? Messaggio;

    public CGiocatore GiocatoreCorrente
    {
        get { return Giocatori[turnoCorrente % Giocatori.Count]; }
    }
    
    public bool Finita { get; set; }
    
    public CTabellone()
    {
        Caselle = new List<CCasella>();
        Giocatori = new List<CGiocatore>();
        Finita = false;
        CreaCaselle();
    }

    public void CreaCaselle()
    {
        int[] oca = {5,9,18,27,36,45,54};
        int ponte = 6;
        int casa = 19;
        int prigione = 31;
        int labirinto = 42;
        int scheletro = 58;
        
        for (int i=0 ;i <= celleTotali; i++)
        {
            ETipoCasella tipo = ETipoCasella.Normale;
            
            if (oca.Contains(i))
                tipo = ETipoCasella.Oca;
            else if (i == ponte)
                tipo = ETipoCasella.Ponte;
            else if (i == casa)
                tipo = ETipoCasella.Casa;
            else if (i == prigione)
                tipo = ETipoCasella.Prigione;
            else if (i == labirinto)
                tipo = ETipoCasella.Labirinto;
            else if (i == scheletro)
                tipo = ETipoCasella.Scheletro;

            CCasella casella = new CCasella(i, tipo);
            AggiungiCasella(casella);
        }
    }

    public void Turno()
    {
        if (Finita)
        {
            return;
        }

        if (GiocatoreCorrente.Prigione)
        {
            Messaggia($"{GiocatoreCorrente.Nome} è in prigione e salta il turno");
            turnoCorrente++;
            return;
        }
        if (GiocatoreCorrente.Fermo > 0)
        {
            GiocatoreCorrente.Fermo--;
            Messaggia($"{GiocatoreCorrente.Nome} è fermo, turni rimasti: {GiocatoreCorrente.Fermo}");
            turnoCorrente++;
            return;
        }
        
        posizionePrima = GiocatoreCorrente.Posizione;
        int dado1 = rnd.Next(1, 7);
        int dado2 = rnd.Next(1, 7);
        spostamento = dado1 + dado2;
        Messaggia($"{GiocatoreCorrente.Nome} lancia i dadi: {dado1} e {dado2}, si sposta di {spostamento} caselle");
        
        GiocatoreCorrente.Posizione = Rimbalza(GiocatoreCorrente.Posizione + spostamento);
        Messaggia($"{GiocatoreCorrente.Nome} arriva alla casella {GiocatoreCorrente.Posizione}");
        
        Caselle[GiocatoreCorrente.Posizione].SopraCasella(); //poi ogni handler la richiama
        
        if (GiocatoreCorrente.Posizione == celleTotali)
        {
            Messaggia($"HA VINTO {GiocatoreCorrente.Nome}!");
            Finita = true;
            return;
        }

        if (Caselle[GiocatoreCorrente.Posizione].TipoCasella != ETipoCasella.Prigione)
        {
            foreach (CGiocatore altro in Giocatori)
            {
                if (altro != GiocatoreCorrente && altro.Posizione == GiocatoreCorrente.Posizione)
                {
                    altro.Posizione = posizionePrima;
                    Messaggia($"{altro.Nome} è stato mandato indietro alla casella {posizionePrima} da {GiocatoreCorrente.Nome}");
                    altro.Fermo = 0;
                }
            }
        }
        
        turnoCorrente++;
    }
    
    private int Rimbalza(int pos)
    {
        if (pos > celleTotali)
            return celleTotali - (pos - celleTotali);
        return pos;
    }
    
    public void Messaggia(string testo)
    {
        Messaggio?.Invoke(this, testo);
    }
    
    public void AggiungiCasella(CCasella casella)
    {
        Caselle.Add(casella);
        switch (casella.TipoCasella)
        {
            case ETipoCasella.Oca:
                casella.Evento += OnEventoOca;
                break;
            case ETipoCasella.Ponte:
                casella.Evento += OnEventoPonte;
                break;
            case ETipoCasella.Casa:
                casella.Evento += OnEventoCasa;
                break;
            case ETipoCasella.Prigione:
                casella.Evento+= OnEventoPrigione;
                break;
            case ETipoCasella.Labirinto:
                casella.Evento += OnEventoLabirinto;
                break;
            case ETipoCasella.Scheletro:
                casella.Evento+= OnEventoScheletro;
                break;
        }
    }
    
    public void OnEventoOca(object? sender, EventArgs e)
    {
        GiocatoreCorrente.Posizione = Rimbalza(GiocatoreCorrente.Posizione + spostamento);
        Messaggia($"{GiocatoreCorrente.Nome} ha preso l'oca e arriva alla casella {GiocatoreCorrente.Posizione}");
        Caselle[GiocatoreCorrente.Posizione].SopraCasella();
    }
    
    public void OnEventoPonte(object? sender, EventArgs e)
    {
        GiocatoreCorrente.Posizione = Rimbalza(GiocatoreCorrente.Posizione + spostamento);
        Messaggia($"{GiocatoreCorrente.Nome} ha preso il ponte e arriva alla casella {GiocatoreCorrente.Posizione}");
        Caselle[GiocatoreCorrente.Posizione].SopraCasella();
    }

    public void OnEventoCasa(object? sender, EventArgs e)
    {
        GiocatoreCorrente.Fermo = 3;
        Messaggia($"{GiocatoreCorrente.Nome} fermo per 3 turni");
    }
    
    public void OnEventoPrigione(object? sender, EventArgs e)
    {
        GiocatoreCorrente.Prigione = true;
        foreach (var giocatore in Giocatori)
        {
           if (giocatore != GiocatoreCorrente && giocatore.Prigione)
           {
               giocatore.Prigione = false;
           }
        }
        Messaggia($"{GiocatoreCorrente.Nome} è in prigione, deve aspettare che qualcuno prenda il suo posto");
    }
    
    public void OnEventoLabirinto(object? sender, EventArgs e)
    {
        GiocatoreCorrente.Posizione = 39; 
        Messaggia($"{GiocatoreCorrente.Nome} è finito nel labirinto, torna alla casella 39");
    }
    
    public void OnEventoScheletro(object? sender, EventArgs e)
    {
        GiocatoreCorrente.Posizione = 1;
        Messaggia($"{GiocatoreCorrente.Nome} è stato colpito dallo scheletro, torna alla casella 1");
    }
    
}