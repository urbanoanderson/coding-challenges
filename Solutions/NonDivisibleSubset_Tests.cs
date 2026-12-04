using CodingChallenges.Common;
using NUnit.Framework;

namespace CodingChallenges.Solutions.NonDivisibleSubset
{
    public class ChallengeSolution_Tests
    {
        private static readonly object[] testcases =
        {
            new object[] { new int[] { 1, 7, 2, 4 }, 3, 3 },
            new object[] { new int[] { 19, 10, 12, 10, 24, 25, 22 }, 4, 3 },
            new object[] { new int[] { 278, 576, 496, 727, 410, 124, 338, 149, 209, 702, 282, 718, 771, 575, 436 }, 7, 11 },
        };

        [Test, TestCaseSource(nameof(testcases))]
        public void Tests(int[] S, int k, int expected)
        {
            var result = ChallengeSolution.Solve(S, k);
            Assert.IsTrue(result == expected, TestHelper.GetTestErrorMessage(result));
        }
    }
}