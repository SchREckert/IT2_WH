using System;
using System.Collections.Generic;
using Xunit;
using Tuples;

namespace Tests
{
    public class TupleTests
    {
        [Fact]
        public void MinMax_ReturnsCorrectValues()
        {
            var arr = new int[] { 4, 1, 7 };
            var result = TupleTasks.MinMax(arr);
            Assert.Equal(1, result.min);
            Assert.Equal(7, result.max);
        }

        [Fact]
        public void MinMax_ThrowsOnEmptyOrNull()
        {
            Assert.Throws<ArgumentException>(() => TupleTasks.MinMax(new int[0]));
            Assert.Throws<ArgumentException>(() => TupleTasks.MinMax(null));
        }

        [Fact]
        public void SumAndAverage_ReturnsCorrectValues()
        {
            var list = new List<int> { 1, 2, 3 };
            var result = TupleTasks.SumAndAverage(list);
            Assert.Equal(6, result.sum);
            Assert.Equal(2.0, result.average);

            // null oder leer
            var emptyResult = TupleTasks.SumAndAverage(null);
            Assert.Equal(0, emptyResult.sum);
            Assert.Equal(0.0, emptyResult.average);
        }
    }
}