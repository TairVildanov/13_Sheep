using Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace View
{
    public class FenceGhostView : MonoBehaviour
    {
        [SerializeField]
        private Camera _camera;

        [SerializeField]
        private GameController _gameController;

        [SerializeField]
        private BoardView _boardView;

        private const int SEGMENT_COUNT = 3;
        private const float LINE_WIDTH = 0.1F;
        private const float GRID_BORDER = 0.5F;
        private const float MAX_DISTANCE_FROM_GRID = 1F;

        private readonly Color _validColor = new(0.3F, 0.85F, 0.3F, 1.0F);
        private readonly Color _invalidColor = new(0.9F, 0.3F, 0.3F, 1.0F);

        private readonly LineRenderer[] _segments = new LineRenderer[SEGMENT_COUNT];

        private void Awake()
        {
            for (var index = 0; index < SEGMENT_COUNT; index++)
            {
                _segments[index] = CreateLineRenderer(index);
            }
        }

        private void Update()
        {
            if (_gameController.CurrentShape == null)
            {
                HideAllSegments();
                return;
            }

            var worldPoint = GetMouseWorldPoint();
            var gridSize = _gameController.Board.HasSheep.GetLength(0);

            var anchorNullable = CalculateAnchor(worldPoint, gridSize);
            if (anchorNullable == null)
            {
                HideAllSegments();
                return;
            }

            var anchor = anchorNullable.Value;

            HandleRotation();

            var shape = GetCurrentShape();
            var canPlace = FencePlacementService.CanPlaceFence(_gameController.Board, anchor, shape);
            var color = canPlace ? _validColor : _invalidColor;

            RenderSegments(shape, anchor, color);

            TryPlaceOnClick(canPlace, anchor, shape);
        }

        private Vector3 GetMouseWorldPoint()
        {
            var mousePos = Mouse.current.position.ReadValue();
            var worldPoint = _camera.ScreenToWorldPoint(mousePos);
            worldPoint.z = 0.0F;
            return worldPoint;
        }

        private Vector2Int? CalculateAnchor(Vector3 worldPoint, int gridSize)
        {
            var cell = _boardView.WorldToCell(worldPoint);
            if (cell != null)
            {
                return cell;
            }

            var localPosition = _boardView.transform.InverseTransformPoint(worldPoint);

            if (!IsNearGrid(localPosition, gridSize))
            {
                return null;
            }

            return ClampToGridWithBorder(localPosition, gridSize);
        }

        private static bool IsNearGrid(Vector2 localPos, int gridSize)
        {
            var gridMax = gridSize - GRID_BORDER;
            var clamped = new Vector2(
                Mathf.Clamp(localPos.x, -GRID_BORDER, gridMax),
                Mathf.Clamp(localPos.y, -GRID_BORDER, gridMax));
            return Vector2.Distance(localPos, clamped) <= MAX_DISTANCE_FROM_GRID;
        }

        private static Vector2Int ClampToGridWithBorder(Vector2 localPos, int gridSize)
        {
            var lastCell = gridSize - 1;
            var column = Mathf.RoundToInt(localPos.x);
            var row = Mathf.RoundToInt(localPos.y);

            column = Mathf.Clamp(column, -1, lastCell);
            row = Mathf.Clamp(row, -1, lastCell);

            return new Vector2Int(column, row);
        }

        private void HandleRotation()
        {
            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                _gameController.RotateCurrentShape();
            }
        }

        private EdgeOffset[] GetCurrentShape()
        {
            return _gameController.CurrentShape
                .Rotations[_gameController.CurrentRotation]
                .Segments
                .ToArray();
        }

        private void RenderSegments(EdgeOffset[] shape, Vector2Int anchor, Color color)
        {
            for (var index = 0; index < SEGMENT_COUNT; index++)
            {
                if (index < shape.Length)
                {
                    RenderSegment(index, shape[index], anchor, color);
                }
                else
                {
                    _segments[index].gameObject.SetActive(false);
                }
            }
        }

        private void RenderSegment(int index, EdgeOffset offset, Vector2Int anchor, Color color)
        {
            var edge = offset.ToAbsolute(anchor);
            var (start, end) = GetEdgeWorldPositions(edge);

            var segment = _segments[index];
            segment.gameObject.SetActive(true);
            segment.SetPosition(0, start);
            segment.SetPosition(1, end);
            segment.startColor = segment.endColor = color;
        }

        private void TryPlaceOnClick(bool canPlace, Vector2Int anchor, EdgeOffset[] shape)
        {
            if (canPlace && Mouse.current.leftButton.wasPressedThisFrame)
            {
                _gameController.TryPlaceFence(anchor, shape);
            }
        }

        private void HideAllSegments()
        {
            foreach (var segment in _segments)
            {
                segment.gameObject.SetActive(false);
            }
        }

        private static LineRenderer CreateLineRenderer(int index)
        {
            var ghostSegment = new GameObject($"GhostSegment{index}");
            var lineRenderer = ghostSegment.AddComponent<LineRenderer>();
            lineRenderer.positionCount = 2;
            lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
            lineRenderer.startWidth = lineRenderer.endWidth = LINE_WIDTH;
            return lineRenderer;
        }

        private (Vector3 start, Vector3 end) GetEdgeWorldPositions(EdgeCoordinates edge)
        {
            var boardTransform = _boardView.transform;

            if (edge.IsHorizontal)
            {
                var start = boardTransform.TransformPoint(
                    new Vector3(edge.Column - GRID_BORDER, edge.Row - GRID_BORDER, 0.0F));
                var end = boardTransform.TransformPoint(
                    new Vector3(edge.Column + GRID_BORDER, edge.Row - GRID_BORDER, 0.0F));
                return (start, end);
            }

            var vStart = boardTransform.TransformPoint(
                new Vector3(edge.Column - GRID_BORDER, edge.Row - GRID_BORDER, 0.0F));
            var vEnd = boardTransform.TransformPoint(
                new Vector3(edge.Column - GRID_BORDER, edge.Row + GRID_BORDER, 0.0F));
            return (vStart, vEnd);
        }
    }
}