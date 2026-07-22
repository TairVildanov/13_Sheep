using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Core
{
    [Serializable]
    public struct EdgeOffset
    {
        public bool IsHorizontal;
        public int Row;
        public int Column;

        public EdgeCoordinates ToAbsolute(Vector2Int anchor)
        {
            var coordinates = new EdgeCoordinates
            {
                IsHorizontal = IsHorizontal,
                Row = Row + anchor.y,
                Column = Column + anchor.x
            };
            return coordinates;
        }
    }
    
    
}