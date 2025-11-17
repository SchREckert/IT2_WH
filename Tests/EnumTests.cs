using System;
using Xunit;
using Enums;

namespace Tests
{
    public class EnumTests
    {
        [Fact]
        public void CoffeePrice_ReturnsCorrectValues()
        {
            Assert.Equal(1.5, EnumTasks.GetCoffeePrice(CoffeeSize.Small));
            Assert.Equal(2.0, EnumTasks.GetCoffeePrice(CoffeeSize.Medium));
            Assert.Equal(2.5, EnumTasks.GetCoffeePrice(CoffeeSize.Large));
        }

        [Fact]
        public void CoffeePrice_ThrowsOnUnknownValue()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => EnumTasks.GetCoffeePrice((CoffeeSize)0));
        }

        [Fact]
        public void CombineDays_CombinesFlagsCorrectly()
        {
            var result = EnumTasks.CombineDays(Day.Monday, Day.Wednesday);
            Assert.True(result.HasFlag(Day.Monday));
            Assert.True(result.HasFlag(Day.Wednesday));
            Assert.False(result.HasFlag(Day.Tuesday));
        }

        [Fact]
        public void IsWeekend_ReturnsTrueForWeekend()
        {
            Assert.True(EnumTasks.IsWeekend(Day.Weekend));
            var weekdays = EnumTasks.CombineDays(Day.Monday, Day.Tuesday);
            Assert.False(EnumTasks.IsWeekend(weekdays));
        }
    }
}