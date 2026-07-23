using System.Linq;
using Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace View
{
    public class BoardView : MonoBehaviour
    {
        [SerializeField]
        private Camera _camera;

        [SerializeField]
        private GameObject _cellPrefab;

        [SerializeField]
        private GameObject _sheepPrefab;

        [SerializeField]
        private GameObject _bushPrefab;

        private int _gridSize;

        private void Update()
        {
            var mousePosition = Mouse.current.position.ReadValue();
            var cell = WorldToCell(_camera.ScreenToWorldPoint(mousePosition));
            Debug.Log(cell.HasValue ? cell.Value.ToString() : "null");
        }

        public void Refresh(BoardModel board)
        {
            Clear();
            _gridSize = board.HasSheep.GetLength(0);
            SpawnCellsAndSheep(board, _gridSize);
            SpawnBushes(board);
        }

        private void Clear()
        {
            foreach (Transform child in transform)
            {
                Destroy(child.gameObject);
            }
        }

        private void SpawnCellsAndSheep(BoardModel board, int size)
        {
            for (var row = 0; row < size; row++)
            {
                for (var col = 0; col < size; col++)
                {
                    var cell = Instantiate(_cellPrefab, transform);
                    cell.transform.localPosition = new Vector3(col, row, 0);

                    if (board.HasSheep[row, col])
                    {
                        var sheep = Instantiate(_sheepPrefab, transform);
                        sheep.transform.localPosition = new Vector3(col, row, 0);
                    }
                }
            }
        }

        private void SpawnBushes(BoardModel board)
        {
            var edges = BoardGenerator.GetAllEdges();
            foreach (var edge in edges.Where(edge => board.GetEdge(edge) == EdgeState.Bush))
            {
                var bush = Instantiate(_bushPrefab, transform);
                bush.transform.localPosition = EdgeToWorldPosition(edge);
            }
        }

        public Vector3 EdgeToWorldPosition(EdgeCoordinates edge)
        {
            return edge.IsHorizontal
                ? new Vector3(edge.Column, edge.Row - 0.5F, 0)
                : new Vector3(edge.Column - 0.5F, edge.Row, 0);
        }

        public Vector2Int? WorldToCell(Vector2 worldPosition)
        {
            var localPos = transform.InverseTransformPoint(worldPosition);
            var column = Mathf.RoundToInt(localPos.x);
            var row = Mathf.RoundToInt(localPos.y);

            if (column < 0 || column >= _gridSize || row < 0 || row >= _gridSize)
            {
                return null;
            }

            if (Mathf.Abs(localPos.x - column) > 0.5f || Mathf.Abs(localPos.y - row) > 0.5f)
            {
                return null;
            }

            return new Vector2Int(column, row);
        }
    }
}