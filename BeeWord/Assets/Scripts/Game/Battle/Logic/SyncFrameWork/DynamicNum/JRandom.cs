using System;

namespace BGame.Battle
{
    public class JRandom
    {
        private static Random _random = new Random();

        private JRandom()
        {

        }

        public static int RandomNum(int max = 1024)
        {
            return _random.Next(0, max < 0 ? 1024 : max);
        }
        
    }
}