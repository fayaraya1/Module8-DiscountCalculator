
using Xunit;
using ShoppingApp;

namespace ShoppingApp.Tests
{
    public class DiscountCalculatorTests
    {
        DiscountCalculator calculator = new DiscountCalculator();

        // Test 1: Standard discount
        [Fact]
        public void CalculateFinalPrice_With10PercentDiscount_Returns900()
        {
            decimal result = calculator.CalculateFinalPrice(1000, 10);

            Assert.Equal(900, result);
        }

        // Test 2: Zero discount
        [Fact]
        public void CalculateFinalPrice_WithZeroDiscount_ReturnsOriginalPrice()
        {
            decimal result = calculator.CalculateFinalPrice(1000, 0);

            Assert.Equal(1000, result);
        }

        // Test 3: Invalid discount
        [Fact]
        public void CalculateFinalPrice_With120PercentDiscount_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                calculator.CalculateFinalPrice(1000, 120));
        }

        // Additional test: Negative price
        [Fact]
        public void CalculateFinalPrice_WithNegativePrice_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                calculator.CalculateFinalPrice(-100, 10));
        }
    }
}
