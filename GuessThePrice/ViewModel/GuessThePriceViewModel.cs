using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using CommunityToolkit.Mvvm.Input;
using GuessThePrice.Model;

namespace GuessThePrice.ViewModel
{
    public class GuessThePriceViewModel : ViewModelBase
    {
        private GuessThePriceModel _guessThePriceModel;

        private int _minPrice { get; set; }
        private int _maxPrice { get; set; }
        private string _actualPrice { get; set; }
        private int _opPriceGuess { get; set; }
        private int _playerPriceGuess { get; set; }
        private string _winnerText { get; set; }
        private bool _isEnabled { get; set; }

        public int MinPrice
        {
            get { return _minPrice; }
            set
            {
                if (_minPrice != value)
                {
                    _minPrice = value;
                    OnPropertyChanged(nameof(MinPrice));
                }
            }
        }

        public int MaxPrice
        {
            get { return _maxPrice; }
            set
            {
                if (_maxPrice != value)
                {
                    _maxPrice = value;
                    OnPropertyChanged(nameof(MaxPrice));
                }
            }
        }

        public string ActualPrice
        {
            get { return _actualPrice; }
            set
            {
                if (_actualPrice != value)
                {
                    _actualPrice = value;
                    OnPropertyChanged(nameof(ActualPrice));
                }
            }
        }

        public int OpPriceGuess
        {
            get { return _opPriceGuess; }
            set
            {
                if (_opPriceGuess != value)
                {
                    _opPriceGuess = value;
                    OnPropertyChanged(nameof(OpPriceGuess));
                }
            }
        }

        public int PlayerPriceGuess
        {
            get { return _playerPriceGuess; }
            set
            {
                if (_playerPriceGuess != value)
                {
                    _playerPriceGuess = value;
                    OnPropertyChanged(nameof(PlayerPriceGuess));
                }
            }
        }

        public string WinnerText
        {
            get { return _winnerText; }
            set
            {
                if (_winnerText != value)
                {
                    _winnerText = value;
                    OnPropertyChanged(nameof(WinnerText));
                }
            }
        }

        public bool IsEnabled
        {
            get { return _isEnabled; }
            set
            {
                if (_isEnabled != value)
                {
                    _isEnabled = value;
                    OnPropertyChanged(nameof(IsEnabled));
                }
            }
        }

        public RelayCommand NextRoundCommand { get; private set; }
        public RelayCommand PlayerGuessCommand { get; private set; }

        public GuessThePriceViewModel(GuessThePriceModel guessThePriceModel) 
        {
            _guessThePriceModel = guessThePriceModel;

            _guessThePriceModel.SetUpNextRound += OnNextRound;
            _guessThePriceModel.AfterGuess += OnAfterGuess;
            _guessThePriceModel.GameEnd += OnGameEnd;

            NextRoundCommand = new RelayCommand(_guessThePriceModel.NextRound);
            PlayerGuessCommand = new RelayCommand(() => _guessThePriceModel.AfterPlayerGuess(_playerPriceGuess));
        }

        private void OnNextRound(object? sender, GuessThePriceEventArgs e)
        {
            MinPrice = e.MinPrice;
            MaxPrice = e.MaxPrice;
            OpPriceGuess = e.OpPriceGuess;
            IsEnabled = false;
        }

        private void OnAfterGuess(object? sender, GuessThePriceEventArgs e)
        {
            ActualPrice = e.ActualPrice;
            IsEnabled = true;
            WinnerText = e.WinnerText;
            MinPrice = e.MinPrice;
            MaxPrice = e.MaxPrice;
            OpPriceGuess = e.OpPriceGuess;
        }

        private void OnGameEnd(object? sender, EventArgs e)
        {
            if (WinnerText == "Player Won")
            {
                MessageBox.Show("After 10 rounds you have won with " + _guessThePriceModel.PlayerPoints + " points!");
            }
            else if (WinnerText == "Opponenet Won")
            {
                MessageBox.Show("After 10 rounds your opponent has won with " + _guessThePriceModel.OpPoints + " points!");
            }
            else
            {
                MessageBox.Show("After 10 rounds both player have " + _guessThePriceModel.PlayerPoints + " points, so it is a draw!");
            }
        }
    }
}
