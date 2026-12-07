using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;

namespace EsGiocoOcaAVALONIA;

public partial class MainWindow : Window
{
    public CTabellone tabellone = new CTabellone();
    private TextBlock[] pedine = new TextBlock[64];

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
        Grid grigliaTabellone = new Grid();
        for (int i = 0; i < 8; i++)
        {
            grigliaTabellone.RowDefinitions.Add(new RowDefinition(GridLength.Star));
            grigliaTabellone.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        }

        for (int i = 0; i < 64; i++)
        {
            TextBlock testo = new TextBlock
            {
                Text = i.ToString() + " " + Etichetta(tabellone.Caselle[i].TipoCasella),
                FontSize = 11,
                TextWrapping = TextWrapping.Wrap,
                HorizontalAlignment = HorizontalAlignment.Center,
            };
            TextBlock nomi = new TextBlock()
            {
                FontSize = 12,
                FontWeight = FontWeight.Bold,
                Foreground = Brushes.CornflowerBlue,
                TextWrapping = TextWrapping.Wrap,
                HorizontalAlignment = HorizontalAlignment.Center,
            };
            pedine[i] = nomi;

            StackPanel casella = new StackPanel();
            casella.Children.Add(testo);
            casella.Children.Add(nomi);

            Border bordo = new Border()
            {
                BorderThickness = new Thickness(1),
                BorderBrush = Brushes.Black,
                Background = Colore(tabellone.Caselle[i].TipoCasella),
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
        }

        foreach (CGiocatore giocatore in tabellone.Giocatori)
        {
            pedine[giocatore.Posizione].Text += giocatore.Nome + "\n";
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
}