using UnityEngine;
using View;
using Random = System.Random;

namespace Core
{
    public class GameController : MonoBehaviour
    {
        [SerializeField]
        private BoardView _boardView;

        public BoardModel Board { get; private set; }
        private Random _random;

        private void Awake()
        {
            _random = new Random();
        }

        private void Start()
        {
            Board = BoardGenerator.GenerateBoard(123456789, 13, 8);
            _boardView.Refresh(Board);
        }

        public DieFace RollDie()
        {
            return DiceRoller.Roll(_random);
        }
    }
}