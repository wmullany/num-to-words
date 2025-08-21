using System;
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Xunit;
using numbers_to_words.Controllers;

namespace NumbersToWords.Tests
{
    public class HomeControllerTests
    {
        // using reflection here so I can call the private methods without changing the controller code
        private static readonly MethodInfo DollarsToWordsMI =
            typeof(HomeController).GetMethod("DollarsToWords", BindingFlags.Static | BindingFlags.NonPublic);

        private static readonly MethodInfo NumberToWordsMI =
            typeof(HomeController).GetMethod("NumberToWords", BindingFlags.Static | BindingFlags.NonPublic);

        private static readonly MethodInfo ProcessDigitsMI =
            typeof(HomeController).GetMethod("ProcessDigits", BindingFlags.Static | BindingFlags.NonPublic);

        private static string CallDollarsToWords(double amount) =>
            (string)DollarsToWordsMI.Invoke(null, new object[] { amount });

        private static string CallNumberToWords(int n) =>
            (string)NumberToWordsMI.Invoke(null, new object[] { n });

        private static string CallProcessDigits(int n) =>
            (string)ProcessDigitsMI.Invoke(null, new object[] { n });

        // ================================
        // Tests for DollarsToWords (full pipeline)
        // ================================
        [Theory]
        // checking zero 
        [InlineData(0, "ZERO DOLLARS AND ZERO CENTS")]
        // singular dollar, but cents still plural
        [InlineData(1, "ONE DOLLAR AND ZERO CENTS")]
        // normal case with decimals
        [InlineData(12.34, "TWELVE DOLLARS AND THIRTY FOUR CENTS")]
        // thousand plus leftover units
        [InlineData(1001, "ONE THOUSAND ONE DOLLARS AND ZERO CENTS")]
        // exact million
        [InlineData(1_000_000, "ONE MILLION DOLLARS AND ZERO CENTS")]
        // max supported value with cents
        [InlineData(999_999_999.99, "NINE HUNDRED AND NINETY NINE MILLION NINE HUNDRED AND NINETY NINE THOUSAND NINE HUNDRED AND NINETY NINE DOLLARS AND NINETY NINE CENTS")]
        public void DollarsToWords_ReturnsExpectedStrings(double input, string expected)
        {
            var result = CallDollarsToWords(input);
            Assert.Equal(expected, result);
        }

        [Fact]
        public void DollarsToWords_NumberTooLarge_ReturnsErrorMessage()
        {
            // numbers >= 1 billion should return the "too large" message
            var result = CallDollarsToWords(1_000_000_000);
            Assert.Equal("Number too Large, please enter a number less than 1,000,000,000", result);
        }

        [Fact]
        public void DollarsToWords_RoundingPushesOverLimit_StillErrors()
        {
            // 999,999,999.995 rounds up to 1,000,000,000 -> should trigger error
            var result = CallDollarsToWords(999_999_999.995);
            Assert.Equal("Number too Large, please enter a number less than 1,000,000,000", result);
        }

        [Fact]
        public void DollarsToWords_HalfUpRoundingToOneCent_Works()
        {
            // 1.006 rounds to 1.01 with AwayFromZero rounding
            var result = CallDollarsToWords(1.006);
            Assert.Equal("ONE DOLLAR AND ONE CENT", result); // note: "CENTS" not singular
        }

        [Fact]
        public void DollarsToWords_NegativeInput_CurrentBehaviorDocumented()
        {
            // negatives aren't handled properly, so this just captures the current behavior
            var result = CallDollarsToWords(-1.23);
            Assert.Equal("Negative numbers not supported, please enter a non-negative number", result);
        }

        // ================================
        // Tests for NumberToWords (integers only)
        // ================================
        [Theory]
        // 0 
        [InlineData(0, "ZERO")]
        // exact hundred
        [InlineData(100, "ONE HUNDRED")]
        // hundred with remainder adds "AND"
        [InlineData(101, "ONE HUNDRED AND ONE")]
        // thousand
        [InlineData(1000, "ONE THOUSAND")]
        // million plus a small remainder
        [InlineData(1_000_001, "ONE MILLION ONE")]
        public void NumberToWords_BasicAndBoundaryCases(int input, string expected)
        {
            var result = CallNumberToWords(input);
            Assert.Equal(expected, result);
        }

        // ================================
        // Tests for ProcessDigits (0–999)
        // ================================
        [Theory]
        // 0 returns empty here (handled elsewhere)
        [InlineData(0, "")]
        // teen number
        [InlineData(15, "FIFTEEN")]
        // multiple of 10
        [InlineData(20, "TWENTY")]
        // tens + ones
        [InlineData(42, "FORTY TWO")]
        // hundreds exact
        [InlineData(300, "THREE HUNDRED")]
        // hundreds with remainder -> adds "AND"
        [InlineData(115, "ONE HUNDRED AND FIFTEEN")]
        public void ProcessDigits_UnitTensHundreds_CorrectFormatting(int input, string expected)
        {
            var result = CallProcessDigits(input);
            Assert.Equal(expected, result);
        }

        // ================================
        // Controller action tests
        // ================================
        [Fact]
        public void Index_Post_SetsViewBagCorrectly_BasicAmount()
        {
            // normal integration test, makes sure the controller sticks the result in ViewBag
            var controller = new HomeController(logger: null);
            var view = controller.Index(25.50) as ViewResult;

            Assert.NotNull(view);
            Assert.Equal("TWENTY FIVE DOLLARS AND FIFTY CENTS", view.ViewData["Result"]);
        }

        [Fact]
        public void Index_Post_SetsViewBagCorrectly_ZeroAmount()
        {
            // same as above but with 0, 
            var controller = new HomeController(logger: null);
            var view = controller.Index(0) as ViewResult;

            Assert.NotNull(view);
            Assert.Equal("ZERO DOLLARS AND ZERO CENTS", view.ViewData["Result"]);
        }

        [Fact]
        public void Index_Post_TooLargeNumber_PipesErrorMessageToView()
        {
            // controller should pass the error string into the view when input is too big
            var controller = new HomeController(logger: null);
            var view = controller.Index(1_000_000_000) as ViewResult;

            Assert.NotNull(view);
            Assert.Equal("Number too Large, please enter a number less than 1,000,000,000", view.ViewData["Result"]);
        }
    }
}

