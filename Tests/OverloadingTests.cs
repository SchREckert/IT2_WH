using System;
using Xunit;
using Methods;

namespace Tests
{
    public class OverloadingTests
    {
        [Fact]
        public void AddMethods_ReturnCorrectSum()
        {
            Assert.Equal(5, OverloadingTasks.Add(2, 3));
            Assert.Equal(6, OverloadingTasks.Add(1, 2, 3));
            Assert.Equal(3.5, OverloadingTasks.Add(1.2, 2.3), 3);
        }

        [Fact]
        public void CalculateArea_SquareRectangleCircle()
        {
            Assert.Equal(9.0, OverloadingTasks.CalculateArea(3.0));
            Assert.Equal(6.0, OverloadingTasks.CalculateArea(2.0, 3.0));
            double expectedCircle = Math.PI * 4.0; // radius=2
            Assert.Equal(expectedCircle, OverloadingTasks.CalculateArea(2.0, true), 3);
        }

        [Fact]
        public void CalculateArea_ThrowsWhenNotCircle()
        {
            Assert.Throws<ArgumentException>(() => OverloadingTasks.CalculateArea(2.0, false));
        }
    }
}