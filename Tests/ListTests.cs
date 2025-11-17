using System.Collections.Generic;
using Xunit;
using Lists;

namespace Tests
{
    public class ListTests
    {
        [Fact]
        public void CreateNumberList_ReturnsSequentialList()
        {
            var list = ListTasks.CreateNumberList(5);
            Assert.Equal(5, list.Count);
            Assert.Equal(new List<int> { 1, 2, 3, 4, 5 }, list);
        }

        [Fact]
        public void Average_ReturnsCorrectAverage()
        {
            var list = new List<int> { 2, 4, 6 };
            Assert.Equal(4.0, ListTasks.Average(list));

            // Leere Liste
            Assert.Equal(0.0, ListTasks.Average(new List<int>()));
        }

        [Fact]
        public void RemoveOdd_ReturnsOnlyEvenNumbers()
        {
            var original = new List<int> { 1, 2, 3, 4, 5 };
            var evens = ListTasks.RemoveOdd(original);
            Assert.Equal(new List<int> { 2, 4 }, evens);
            // Sicherstellen, dass original unverändert bleibt
            Assert.Equal(new List<int> { 1, 2, 3, 4, 5 }, original);
        }
    }
}