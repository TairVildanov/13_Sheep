using System;

namespace Core
{
    public static class DiceRoller
    {
        public static DieFace Roll(Random random)
        {
            return (DieFace)random.Next(1, 7);
        }
    }
}