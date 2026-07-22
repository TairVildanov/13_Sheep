using System.Collections.Generic;
using Core;
using UnityEngine;

namespace Data
{
    [CreateAssetMenu(menuName = "13Sheep/FenceShape")]
    public class FenceShapeData : ScriptableObject
    {
        public DieFace Face;
        public List<RotationEntry> Rotations = new();
    }
}