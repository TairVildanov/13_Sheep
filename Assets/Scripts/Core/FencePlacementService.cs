using System.Linq;
using UnityEngine;

namespace Core
{
    public static class FencePlacementService
    {
        public static bool CanPlaceFence(BoardModel board, Vector2Int anchor, EdgeOffset[] shape)
        {
            return shape.Select(offset => offset.ToAbsolute(anchor)).All(board.IsValidEdge);
        }

        public static void ApplyFence(BoardModel board, Vector2Int anchor, EdgeOffset[] shape)
        {
            foreach (var offset in shape)
            {
                var coordinates = offset.ToAbsolute(anchor);
                board.SetEdge(coordinates, EdgeState.Fence);
            }
        }
    }
}