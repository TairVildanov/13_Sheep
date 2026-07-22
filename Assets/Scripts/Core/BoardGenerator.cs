using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

namespace Core
{
    public static class BoardGenerator
    {
        public static void Shuffle<T>(List<T> list, Random random)
        {
            for (var i = list.Count - 1; i > 0; i--)
            {
                var j = random.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        public static List<Vector2Int> GetAllCells()
        {
            var cells = new List<Vector2Int>();
            for (var row = 0; row < 7; row++)
            {
                for (var column = 0; column < 7; column++)
                {
                    cells.Add(new Vector2Int(row, column));
                }
            }

            return cells;
        }

        public static void PlaceSheep(BoardModel boardModel, int count, Random random)
        {
            var cells = GetAllCells();
            Shuffle(cells, random);
            var max = count > cells.Count ? cells.Count : count;
            for (int i = 0; i < max; i++)
            {
                var cell = cells[i];
                boardModel.HasSheep[cell.x, cell.y] = true;
            }
        }

        public static List<EdgeCoordinates> GetAllEdges()
        {
            var edges = new List<EdgeCoordinates>();
            for (var row = 0; row < 8; row++)
            {
                for (var column = 0; column < 7; column++)
                {
                    var edge = new EdgeCoordinates
                    {
                        Row = row,
                        Column = column,
                        IsHorizontal = true
                    };
                    edges.Add(edge);
                }
            }

            for (var row = 0; row < 7; row++)
            {
                for (var column = 0; column < 8; column++)
                {
                    var edge = new EdgeCoordinates
                    {
                        Row = row,
                        Column = column,
                        IsHorizontal = false
                    };
                    edges.Add(edge);
                }
            }

            return edges;
        }

        public static void PlaceBushes(BoardModel board, int count, Random random)
        {
            var edges = GetAllEdges();
            Shuffle(edges, random);
            var max = count > edges.Count ? edges.Count : count;
            for (int i = 0; i < max; i++)
            {
                var edge = edges[i];
                board.SetEdge(edge, EdgeState.Bush);
            }
        }

        public static BoardModel GenerateBoard(int seed, int sheepCount, int bushCount)
        {
            var board = new BoardModel();
            var random = new Random(seed);
            PlaceSheep(board, sheepCount, random);
            PlaceBushes(board, bushCount, random);
            return board;
        }
    }
}