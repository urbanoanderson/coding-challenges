/*
    Source: https://www.hackerrank.com/challenges/migratory-birds
*/

using System;
using System.Collections;
using System.Collections.Generic;

namespace CodingChallenges.Solutions.MigratoryBirds
{
    public static class ChallengeSolution
    {
        public static int Solve(int[] input)
        {
            if (input == null || input.Length == 0)
                throw new ArgumentException(nameof(input));

            IDictionary<int, int> birdCounts = new Dictionary<int, int>();
            int largestCount = 0;
            int largestCountMinId = input[0];

            foreach (int id in input)
            {
                // Update counts
                if (!birdCounts.ContainsKey(id))
                {
                    birdCounts.Add(id, 1);
                }
                else
                {
                    birdCounts[id]++;
                }

                //Check if new winner is found
                int newIdCount = birdCounts[id];

                if (newIdCount > largestCount)
                {
                    largestCount = newIdCount;
                    largestCountMinId = id;
                }
                else if (newIdCount == largestCount && id < largestCountMinId)
                {
                    largestCount = newIdCount;
                    largestCountMinId = id;
                }

                // Extra: if count surpassed half the array size, counting can end
                if (largestCount > (input.Length / 2) + 1)
                {
                    break;
                }
            }

            return largestCountMinId;
        }
    }
}