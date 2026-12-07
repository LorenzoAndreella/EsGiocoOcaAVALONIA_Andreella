namespace EsGiocoOcaAVALONIA;

public class CGiocatore
{
    public string Nome { get; set; }
    public int Posizione { get; set; }
    public int Fermo { get; set; }
    public bool Prigione { get; set; } 
    
    public CGiocatore(string nome)
    
    {
        Nome = nome;
        Posizione = 0;
        Fermo = 0;
        Prigione = false;
    }
}
