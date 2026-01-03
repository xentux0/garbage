using System;

namespace WebfishingUtils
{
    public static class Permutations
    {
        public const string Charset = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        public const int CodeLength = 6;

        public static ulong NumChars = (ulong)Charset.Length;
        public static ulong TotalCombos = (ulong)Math.Pow(NumChars, CodeLength);
        public static string GetPermutation(ulong index)
        {
            string permutation = "";

            for (int i = 0; i < CodeLength; i++)
            {
                int charIndex = (int)(index % NumChars);
                permutation = Charset[charIndex] + permutation;
                index /= NumChars;
            }

            return permutation;
        }
    }
}
