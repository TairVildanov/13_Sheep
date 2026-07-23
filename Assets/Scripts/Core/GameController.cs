using Data;
using UnityEngine;
using View;
using Random = System.Random;

namespace Core
{
    public class GameController : MonoBehaviour
    {
        [SerializeField]
        private BoardView _boardView;

        [SerializeField]
        private FenceShapeData[] _shapeAssets;

        public BoardModel Board { get; private set; }
        public FenceShapeData CurrentShape { get; private set; }
        public int CurrentRotation { get; private set; }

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
            var face = DiceRoller.Roll(_random);
            CurrentShape = _shapeAssets[(int)face - 1];
            CurrentRotation = 0;
            return face;
        }

        public void RotateCurrentShape()
        {
            if (CurrentShape == null)
            {
                return;
            }

            CurrentRotation = (CurrentRotation + 1) % 4;
        }

        public bool TryPlaceFence(Vector2Int anchor, EdgeOffset[] shape)
        {
            if (!FencePlacementService.CanPlaceFence(Board, anchor, shape))
            {
                return false;
            }

            FencePlacementService.ApplyFence(Board, anchor, shape);
            _boardView.Refresh(Board);
            CurrentShape = null;
            return true;
        }
    }
}