using System;
using System.Collections.Generic;
using Core;

namespace Data
{
    [Serializable]
    public class RotationEntry
    {
        public List<EdgeOffset> Segments = new();
    }
}