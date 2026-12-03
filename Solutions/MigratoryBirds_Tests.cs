using CodingChallenges.Common;
using NUnit.Framework;

namespace CodingChallenges.Solutions.MigratoryBirds
{
    public class ChallengeSolution_Tests
    {
        private static readonly object[] testcases =
        {
            new object[]
            {
                new int[] { 1, 1, 2, 2, 3 },
                1
            },
            new object[]
            {
                new int[] { 1, 4, 4, 4, 5, 3 },
                4
            },
            new object[]
            {
                new int[] { 1, 2, 3, 4, 5, 4, 3, 2, 1, 3, 4 },
                3
            },
        };

        [Test, TestCaseSource(nameof(testcases))]
        public void Tests(int[] input, int expected)
        {
            var result = ChallengeSolution.Solve(input);
            Assert.IsTrue(result == expected, TestHelper.GetTestErrorMessage(result));
        }
    }
}