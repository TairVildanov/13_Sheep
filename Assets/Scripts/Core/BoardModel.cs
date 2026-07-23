using System.Text;

namespace Core
{
    public class BoardModel
    {
        private const int SIZE = 7;
        public bool[,] HasSheep = new bool[SIZE, SIZE];
        public readonly EdgeState[,] HorizontalEdges = new EdgeState[SIZE + 1, SIZE];
        public readonly EdgeState[,] VerticalEdges = new EdgeState[SIZE, SIZE + 1];

        public bool IsValidEdge(EdgeCoordinates coordinates)
        {
            if (coordinates.IsHorizontal)
            {
                if (coordinates.Row is < 0 or > SIZE || coordinates.Column is < 0 or >= SIZE)
                    return false;
            }
            else
            {
                if (coordinates.Row is < 0 or >= SIZE || coordinates.Column is < 0 or > SIZE)
                    return false;
            }

            return GetEdge(coordinates) == EdgeState.Open;
        }

        public EdgeState GetEdge(EdgeCoordinates coordinates)
        {
            return coordinates.IsHorizontal
                ? HorizontalEdges[coordinates.Row, coordinates.Column]
                : VerticalEdges[coordinates.Row, coordinates.Column];
        }

        public void SetEdge(EdgeCoordinates coordinates, EdgeState edgeState)
        {
            if (coordinates.IsHorizontal)
            {
                HorizontalEdges[coordinates.Row, coordinates.Column] = edgeState;
            }
            else
            {
                VerticalEdges[coordinates.Row, coordinates.Column] = edgeState;
            }
        }

        public string ToAscii()
        {
            var sb = new StringBuilder();

            AppendHorizontalLine(sb, SIZE);

            for (var row = 0; row < SIZE; row++)
            {
                AppendVerticalEdge(sb, row, 0, isFirst: true);
                for (var col = 0; col < SIZE; col++)
                {
                    var cellChar = HasSheep[row, col] ? '0' : ' ';
                    sb.Append(' ').Append(cellChar).Append(' ');
                    AppendVerticalEdge(sb, row, col + 1, isFirst: false);
                }

                sb.AppendLine();

                if (row < SIZE - 1)
                {
                    var lineRow = SIZE - 1 - row;
                    AppendHorizontalLine(sb, lineRow);
                }
            }

            AppendHorizontalLine(sb, 0);

            return sb.ToString();
        }

        private void AppendHorizontalLine(StringBuilder sb, int lineRow)
        {
            sb.Append('+');
            for (var col = 0; col < SIZE; col++)
            {
                var state = HorizontalEdges[lineRow, col];
                var symbol = state == EdgeState.Bush ? '~' : '-';
                sb.Append(symbol).Append(symbol).Append(symbol).Append('+');
            }

            sb.AppendLine();
        }

        private void AppendVerticalEdge(StringBuilder sb, int cellRow, int edgeCol, bool isFirst)
        {
            var state = VerticalEdges[cellRow, edgeCol];
            var symbol = state switch
            {
                EdgeState.Bush => '~',
                EdgeState.Fence => '#',
                _ => '|'
            };

            sb.Append(symbol);
        }
    }
}