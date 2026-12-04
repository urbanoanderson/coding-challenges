/*
    Source: https://www.hackerrank.com/challenges/extra-long-factorials
*/

using System;
using System.Numerics;

namespace CodingChallenges.Solutions.ExtraLongFactorials
{
    public static class ChallengeSolution
    {
        public static string Solve(int input)
        {
            if (input < 1 || input > 100)
                throw new ArgumentException(nameof(input));

            string resultStr = string.Empty;
            BigInteger result = new BigInteger(1);

            for (int i = input; i > 1; i--)
            {
                result *= i;
            }

            resultStr = result.ToString();

            return resultStr;
        }
    }
}