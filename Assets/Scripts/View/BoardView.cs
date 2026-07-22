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

        private void Update()
        {
            var mousePos = Mouse.current.position.ReadValue();
            Debug.Log(WorldToCell(_camera.ScreenToWorldPoint(mousePos)));
        }

        public void Refresh(BoardModel board)
        {
            Clear();
            var size = board.HasSheep.GetLength(0);
            SpawnCellsAndSheep(board, size);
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

        public static Vector3 EdgeToWorldPosition(EdgeCoordinates edge)
        {
            return edge.IsHorizontal
                ? new Vector3(edge.Column, edge.Row - 0.5F, 0)
                : new Vector3(edge.Column - 0.5F, edge.Row, 0);
        }

        public Vector2Int WorldToCell(Vector2 worldPosition)
        {
            var localPos = transform.InverseTransformPoint(worldPosition);
            var column = Mathf.RoundToInt(localPos.x);
            var row = Mathf.RoundToInt(localPos.y);
            column = Mathf.Clamp(column, 0, 6);
            row = Mathf.Clamp(row, 0, 6);
            return new Vector2Int(column, row);
        }
    }
}