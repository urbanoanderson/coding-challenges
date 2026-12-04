/*
    Source: https://www.hackerrank.com/challenges/non-divisible-subset
*/

using System;
using System.Collections.Generic;
using System.Linq;

namespace CodingChallenges.Solutions.NonDivisibleSubset
{
    public static class ChallengeSolution
    {
        public static int Solve(int[] S, int k)
        {
            if (S.Length == 0)
                throw new ArgumentException(nameof(S));

            return ComputeLargestSetSize(S.ToList(), k);
        }

        private static int ComputeLargestSetSize(List<int> S, int k)
        {
            // Count the remainders of each elem divided by k
            int[] remainders = new int[k];

            foreach (int item in S)
            {
                int remainder = item % k;
                remainders[remainder]++;
            }

            // Based on remainders compute the set size
            int largest = 0;

            for (int r = 0; r <= k/2; r++)
            {
                // Only one 1 item from the 0 remainder group can be used
                // because sum of 2 of them would always be divisible by k
                if (r == 0)
                {
                    if (remainders[r] > 0)
                        largest++;
                }

                // If k is even, when r is k/2, we must also only pick 1 from the group
                // otherwise, sum of 2 of them would always be divisible by k
                else if (k % 2 == 0 && r == k / 2)
                {
                    if (remainders[r] > 0)
                        largest++;
                }

                // For all other groups, we check the complimentary one
                // and pick the one with more elements to add
                else
                {
                    largest += Math.Max(remainders[r], remainders[k-r]);
                }
            }

            return largest;
        }
    }
}