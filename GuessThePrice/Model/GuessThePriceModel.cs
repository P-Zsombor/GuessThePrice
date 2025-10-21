using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace GuessThePrice.Model
{
    public class GuessThePriceModel
    {
        private int _minPrice { get; set; }
        private int _maxPrice { get; set; }
        private string _actualPrice { get; set; }
        private int _opPriceGuess { get; set; }
        private int _opPoints {  get; set; }
        private int _playerPoints {  get; set; }
        private int _numOfRounds {  get; set; }

        public int OpPoints { get { return _opPoints; } }
        public int PlayerPoints { get { return _playerPoints; } }

        private Random _random;

        public event EventHandler<GuessThePriceEventArgs> SetUpNextRound;
        public event EventHandler<GuessThePriceEventArgs> AfterGuess;
        public event EventHandler<EventArgs> GameEnd;

        public GuessThePriceModel()
        {
            _random = new Random();

            _opPoints = 0;
            _playerPoints = 0;
            _numOfRounds = 1;
        }

        public void AfterPlayerGuess(int playerGuess)
        {
            if (_opPriceGuess > int.Parse(_actualPrice) && playerGuess > int.Parse(_actualPrice))
            {
                //nobody wins
                AfterGuess.Invoke(this, new GuessThePriceEventArgs(_minPrice, _maxPrice, _actualPrice, _opPriceGuess, "Nobody Won"));
            }
            else
            {
                if (_opPriceGuess < playerGuess)
                {
                    //player wins
                    AfterGuess.Invoke(this, new GuessThePriceEventArgs(_minPrice, _maxPrice, _actualPrice, _opPriceGuess, "Player Won"));
                    _playerPoints++;
                }
                else
                {
                    //opponent wins
                    AfterGuess.Invoke(this, new GuessThePriceEventArgs(_minPrice, _maxPrice, _actualPrice, _opPriceGuess, "Opponent Won"));
                    _opPoints++;
                }
            }

            if (_numOfRounds >= 10)
            {
                GameEnd.Invoke(this, new EventArgs());
            }
        }

        public void NextRound()
        {
            _minPrice = _random.Next(1, 201);
            _maxPrice = _random.Next(900, 1201);
            _actualPrice = _random.Next(_minPrice, _maxPrice + 1).ToString();

            _opPriceGuess = _random.Next(_minPrice, _maxPrice + 1);

            AfterGuess.Invoke(this, new GuessThePriceEventArgs(_minPrice, _maxPrice, "????", _opPriceGuess, ""));

            _numOfRounds++;
        }
    }
}
