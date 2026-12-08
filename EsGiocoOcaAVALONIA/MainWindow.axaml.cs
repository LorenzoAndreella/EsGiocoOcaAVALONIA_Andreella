using System;
using System.Collections.Generic;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Imaging;

namespace EsGiocoOcaAVALONIA;

public partial class MainWindow : Window
{
    private CTabellone tabellone = new CTabellone();
    private TextBlock[] pedine = new TextBlock[64];
    private Dictionary<ETipoCasella, Bitmap> immagini = new Dictionary<ETipoCasella, Bitmap>();
    private Bitmap? immagineVittoria;
    public MainWindow()
    {
        InitializeComponent();
        tabellone.Messaggio += OnMessaggio;
        txtGiocatori.Text = "Giocatori: ";
        btnTurno.IsEnabled = false;
    }

    private void OnMessaggio(object? sender, string testo)
    {
        txtMessaggio.Text += testo + "\n";
    }

    private void BtnTurno_OnClick(object? sender, RoutedEventArgs e)
    {
        txtMessaggio.Text = "";
        tabellone.Turno();
        AggiornaPedine();

        if (tabellone.Finita)
        {
            btnTurno.IsEnabled = false;
        }
    }


    private void BtnAggiungiGiocatore_OnClick(object? sender, RoutedEventArgs e)
    {
        if (txtNome.Text != null && !string.IsNullOrWhiteSpace(txtNome.Text) && tabellone.Giocatori.Count < 4)
        {
            foreach (var giocatore in tabellone.Giocatori)
            {
                if (giocatore.Nome.Equals(txtNome.Text, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
            }
            tabellone.Giocatori.Add(new CGiocatore(txtNome.Text));
            txtGiocatori.Text += $"{txtNome.Text} | ";
            txtNome.Text = "";
        }
    }

    private void BtnIniziaPartita_OnClick(object? sender, RoutedEventArgs e)
    {
        if (tabellone.Giocatori.Count < 2)
        {
            return;
        }

        stcInserimento.IsVisible = false;

        InizializzaTabellone();
        AggiornaPedine();
        btnTurno.IsEnabled = true;
    }

    private void InizializzaTabellone()
    {
        CaricaImmagini();
        Grid grigliaTabellone = new Grid();
        for (int i = 0; i < 8; i++)
        {
            grigliaTabellone.RowDefinitions.Add(new RowDefinition(GridLength.Star));
            grigliaTabellone.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        }

        for (int i = 0; i < 64; i++)
        {
            ETipoCasella tipo = tabellone.Caselle[i].TipoCasella;
            Image immagine = new Image
            {
                Stretch = Stretch.UniformToFill,
            };
            if (i == 0)
            {
                
            } else if (i == 63)
            {
                immagine.Source = immagineVittoria;
            } else if (immagini.ContainsKey(tipo))
            {
                immagine.Source = immagini[tipo];
            }
            
            TextBlock testo = new TextBlock
            {
                Text = i == 0 ? "0 Partenza" : i == 63 ? "63 Vittoria" : i + " " + Etichetta(tipo),
                FontSize = 11,
                FontWeight = FontWeight.Bold,
                Foreground = Brushes.White,
                Background = new SolidColorBrush(Colors.Black,0.6),
                Padding = new Thickness(3,1),
                TextWrapping = TextWrapping.Wrap,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top
            };
            TextBlock nomi = new TextBlock()
            {
                FontSize = 12,
                FontWeight = FontWeight.Bold,
                Background = new SolidColorBrush(Colors.Black,0.6),
                Foreground = Brushes.White,
                Padding = new Thickness(4,1),
                Margin = new Thickness(0,0,0,3),
                TextWrapping = TextWrapping.Wrap,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Bottom,
            };
            pedine[i] = nomi;

            Grid casella = new Grid();
            casella.Children.Add(immagine);
            casella.Children.Add(testo);
            casella.Children.Add(nomi);

            Border bordo = new Border()
            {
                BorderThickness = new Thickness(1),
                BorderBrush = Brushes.Black,
                Background = Colore(tipo),
                Child = casella
            };
            
            Grid.SetRow(bordo, i / 8);
            Grid.SetColumn(bordo, i % 8);
            grigliaTabellone.Children.Add(bordo);
        }
        
        brdTabellone.Child = grigliaTabellone;
    }
    
    
    private void AggiornaPedine()
    {
        for (int i = 0; i < 64; i++)
        {
            pedine[i].Text = "";
            pedine[i].IsVisible = false;
        }

        foreach (CGiocatore giocatore in tabellone.Giocatori)
        {
            TextBlock blocco = pedine[giocatore.Posizione];
            if (blocco.Text != "")
            {
                blocco.Text += "\n";
            }
            blocco.Text += giocatore.Nome;
            blocco.IsVisible = true;
        }
    }
    
    private static IBrush Colore(ETipoCasella tipo)
    {
        switch (tipo)
        {
            case ETipoCasella.Normale: return Brushes.White;
            case ETipoCasella.Oca: return Brushes.LightBlue;
            case ETipoCasella.Ponte: return Brushes.LightGreen;
            case ETipoCasella.Casa: return Brushes.LightYellow;
            case ETipoCasella.Prigione: return Brushes.LightCoral;
            case ETipoCasella.Labirinto: return Brushes.LightGray;
            case ETipoCasella.Scheletro: return Brushes.LightPink;
            default: return Brushes.White;
        }
    }
    
    private static string Etichetta(ETipoCasella tipo)
    {
        switch (tipo)
        {
            case ETipoCasella.Normale: return "Normale";
            case ETipoCasella.Oca: return "Oca";
            case ETipoCasella.Ponte: return "Ponte";
            case ETipoCasella.Casa: return "Casa";
            case ETipoCasella.Prigione: return "Prigione";
            case ETipoCasella.Labirinto: return "Labirinto";
            case ETipoCasella.Scheletro: return "Scheletro";
            default: return "";
        }
    }

    private void CaricaImmagini()
    {
        foreach (var tipo in Enum.GetValues<ETipoCasella>())
        {
            string percorso = System.IO.Path.Combine(AppContext.BaseDirectory, tipo.ToString().ToLower() + ".jpeg");
            if (File.Exists(percorso))
            {
                try
                {
                    immagini[tipo] = new Bitmap(percorso);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Errore con {percorso}: {ex.Message}");
                }
            }
        }
        string percorsoVittoria = System.IO.Path.Combine(AppContext.BaseDirectory, "vittoria.jpeg");
        if (File.Exists(percorsoVittoria))
        {
            immagineVittoria = new Bitmap(percorsoVittoria);
        }
    }
}