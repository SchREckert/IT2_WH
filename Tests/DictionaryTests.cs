using System;
using System.Linq;
using System.Collections.Generic;
using Xunit;
using DictionaryNamespace;

namespace Tests
{
    public class DictionaryTests
    {
        [Fact]
        public void CreateSampleDictionary_HasAtLeastThreeEntries()
        {
            var dict = DictionaryTasks.CreateSampleDictionary();
            Assert.True(dict.Count >= 3);
        }

        [Fact]
        public void GetPrice_ReturnsCorrectValueOrMinusOne()
        {
            var dict = new Dictionary<string, double> { { "Apple", 1.0 }, { "Banana", 2.0 } };
            Assert.Equal(1.0, DictionaryTasks.GetPrice(dict, "Apple"));
            Assert.Equal(-1.0, DictionaryTasks.GetPrice(dict, "Orange"));
        }

        [Fact]
        public void AddOrUpdateProduct_AddsOrUpdatesEntry()
        {
            var dict = new Dictionary<string, double>();
            DictionaryTasks.AddOrUpdateProduct(dict, "Test", 3.0);
            Assert.Equal(3.0, dict["Test"]);
            // Update
            DictionaryTasks.AddOrUpdateProduct(dict, "Test", 5.0);
            Assert.Equal(5.0, dict["Test"]);
        }

        [Fact]
        public void TotalCost_ReturnsSumOfValues()
        {
            var dict = new Dictionary<string, double> { { "A", 1.5 }, { "B", 2.5 } };
            Assert.Equal(4.0, DictionaryTasks.TotalCost(dict));
        }

        [Fact]
        public void DictionaryIntegration_WorksWithSampleDictionary()
        {
            var dict = DictionaryTasks.CreateSampleDictionary();
            // Add new entry and verify
            DictionaryTasks.AddOrUpdateProduct(dict, "Neu", 4.2);
            Assert.Equal(4.2, DictionaryTasks.GetPrice(dict, "Neu"));
            // Compute total cost using our method and manual sum
            double expectedTotal = dict.Sum(kvp => kvp.Value);
            Assert.Equal(expectedTotal, DictionaryTasks.TotalCost(dict));
        }
    }
}