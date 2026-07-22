using Core;
using UnityEngine;

namespace View
{
    public class DevTestRunner : MonoBehaviour
    {
        private BoardModel _boardModel;

        private void Start()
        {
            _boardModel = BoardGenerator.GenerateBoard(123456789, 13, 8);

            // var anchor = new Vector2Int(3, 3);
            // var shape = new[]
            // {
            //     new EdgeOffset { IsHorizontal = false, Row = 0, Column = 0 },
            //     new EdgeOffset { IsHorizontal = false, Row = 1, Column = 0 }
            // };
            // Debug.Log($"3.4 CanPlaceFence: {FencePlacementService.CanPlaceFence(_boardModel, anchor, shape)}");
            //
            // var first = FencePlacementService.CanPlaceFence(_boardModel, anchor, shape);
            // var second = FencePlacementService.CanPlaceFence(_boardModel, anchor, shape);
            // Debug.Log($"3.5 First: {first}, Second: {second}");
            //
            // var edgeToBlock = shape[0].ToAbsolute(anchor);
            // _boardModel.SetEdge(edgeToBlock, EdgeState.Bush);
            // Debug.Log($"3.5 After block: {FencePlacementService.CanPlaceFence(_boardModel, anchor, shape)}");
            //
            // _boardModel.SetEdge(edgeToBlock, EdgeState.Open);
            //
            // Debug.Log($"3.6 Before apply:\n{_boardModel.ToAscii()}");
            // FencePlacementService.ApplyFence(_boardModel, anchor, shape);
            // foreach (var offset in shape)
            // {
            //     var coords = offset.ToAbsolute(anchor);
            //     Debug.Log(
            //         $"3.6 Edge ({coords.Row},{coords.Column} H={coords.IsHorizontal}): {_boardModel.GetEdge(coords)}");
            // }
            //
            // Debug.Log($"3.6 After apply:\n{_boardModel.ToAscii()}");
        }
    }
}