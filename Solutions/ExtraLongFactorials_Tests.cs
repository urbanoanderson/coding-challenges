using CodingChallenges.Common;
using NUnit.Framework;

namespace CodingChallenges.Solutions.ExtraLongFactorials
{
    public class ChallengeSolution_Tests
    {
        private static readonly object[] testcases =
        {
            new object[] { 25, "15511210043330985984000000" },
            new object[] { 30, "265252859812191058636308480000000" },
            new object[] { 45, "119622220865480194561963161495657715064383733760000000000" },
        };

        [Test, TestCaseSource(nameof(testcases))]
        public void Tests(int input, string expected)
        {
            var result = ChallengeSolution.Solve(input);
            Assert.IsTrue(result == expected, TestHelper.GetTestErrorMessage(result));
        }
    }
}