using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HighCardDuelStarter.Models;
using HighCardDuelStarter.Repositories;
using HighCardDuelStarter.Services;

namespace HighCardDuelStarter.ViewModels;

public partial class MainViewModel : ObservableObject
{
    // NOTE: For the exam, this is "manual DI".
    // You can refactor to constructor injection later.
    private readonly IGameSessionRepository _repo = new InMemoryGameSessionRepository();
    private readonly ICardDealer _dealer = new RandomCardDealer();

    private GameSession Session => _repo.Get();

    public MainViewModel()
    {
        // Load session values into VM properties
        Player1Name = Session.Player1Name;
        Player2Name = Session.Player2Name;

        Player1CurrentCard = Session.Player1CurrentCard;
        Player2CurrentCard = Session.Player2CurrentCard;

        Player1Score = Session.Player1Score;
        Player2Score = Session.Player2Score;

        TurnNumber = Session.TurnNumber;
        LastTurnSummary = Session.LastTurnSummary;

        History = Session.History;
    }

    // ===== Bindable properties =====
    [ObservableProperty] private string player1Name = "Player 1";
    [ObservableProperty] private string player2Name = "Player 2";

    [ObservableProperty] private string player1CurrentCard = "-";
    [ObservableProperty] private string player2CurrentCard = "-";

    [ObservableProperty] private int player1Score;
    [ObservableProperty] private int player2Score;

    [ObservableProperty] private int turnNumber;

    [ObservableProperty] private string lastTurnSummary = "Press Draw Turn to start.";

    public ObservableCollection<TurnResult> History { get; private set; } = new();

    public string ScoreText => $"{Player1Score} : {Player2Score}";

    public string LeaderText
    {
        get
        {
            if (Player1Score > Player2Score) return $"Va ganando: {Player1Name}";
            if (Player2Score > Player1Score) return $"Va ganando: {Player2Name}";
            return "Va ganando: Empate";
        }
    }

    public string TurnText => $"Turno: {TurnNumber}";

    // ===== Property change hooks =====
    partial void OnPlayer1NameChanged(string value)
    {
        Session.Player1Name = value;
        OnPropertyChanged(nameof(LeaderText));
    }

    partial void OnPlayer2NameChanged(string value)
    {
        Session.Player2Name = value;
        OnPropertyChanged(nameof(LeaderText));
    }

    partial void OnPlayer1ScoreChanged(int value)
    {
        Session.Player1Score = value;
        OnPropertyChanged(nameof(ScoreText));
        OnPropertyChanged(nameof(LeaderText));
    }

    partial void OnPlayer2ScoreChanged(int value)
    {
        Session.Player2Score = value;
        OnPropertyChanged(nameof(ScoreText));
        OnPropertyChanged(nameof(LeaderText));
    }

    partial void OnTurnNumberChanged(int value)
    {
        Session.TurnNumber = value;
        OnPropertyChanged(nameof(TurnText));
    }

    partial void OnPlayer1CurrentCardChanged(string value) => Session.Player1CurrentCard = value;
    partial void OnPlayer2CurrentCardChanged(string value) => Session.Player2CurrentCard = value;
    partial void OnLastTurnSummaryChanged(string value) => Session.LastTurnSummary = value;

    // ===== Commands =====
    [RelayCommand(CanExecute = nameof(CanDrawTurn))]
    private void DrawTurn()
    {
        // TODO (Exam): implement the game turn rules
        // Steps:
        // 1) TurnNumber++
        // 2) Draw 2 cards
        // 3) Compare values
        // 4) Update scores
        // 5) Add TurnResult to History
        // 6) Update LastTurnSummary and notify computed props

        TurnNumber++;

        var c1 = _dealer.DrawCard();
        var c2 = _dealer.DrawCard();

        Player1CurrentCard = c1.Display;
        Player2CurrentCard = c2.Display;

        string winner;
        if (c1.Value > c2.Value)
        {
            Player1Score++;
            winner = Player1Name;
        }
        else if (c2.Value > c1.Value)
        {
            Player2Score++;
            winner = Player2Name;
        }
        else
        {
            winner = "Tie";
        }

        var summary = $"Turno {TurnNumber}: {Player1Name} ({c1.Display}) vs {Player2Name} ({c2.Display}) → " +
                      (winner == "Tie" ? "Empate" : $"gana {winner}");

        LastTurnSummary = summary;

        History.Add(new TurnResult
        {
            TurnNumber = TurnNumber,
            Player1Card = c1.Display,
            Player2Card = c2.Display,
            Winner = winner,
            Summary = summary
        });

        _repo.Save(Session);

        OnPropertyChanged(nameof(LeaderText));
        OnPropertyChanged(nameof(ScoreText));
        DrawTurnCommand.NotifyCanExecuteChanged();
    }

    private bool CanDrawTurn()
        => !string.IsNullOrWhiteSpace(Player1Name)
           && !string.IsNullOrWhiteSpace(Player2Name);

    [RelayCommand]
    private void Reset()
    {
        _repo.Reset();

        // Re-bind to the new session instance
        var s = _repo.Get();

        Player1Name = s.Player1Name;
        Player2Name = s.Player2Name;

        Player1Score = s.Player1Score;
        Player2Score = s.Player2Score;

        TurnNumber = s.TurnNumber;

        Player1CurrentCard = s.Player1CurrentCard;
        Player2CurrentCard = s.Player2CurrentCard;

        LastTurnSummary = s.LastTurnSummary;

        History = s.History;
        OnPropertyChanged(nameof(History));

        OnPropertyChanged(nameof(LeaderText));
        OnPropertyChanged(nameof(ScoreText));
        OnPropertyChanged(nameof(TurnText));

        DrawTurnCommand.NotifyCanExecuteChanged();
    }
}
