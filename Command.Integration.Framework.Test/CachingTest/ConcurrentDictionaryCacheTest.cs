// Copyright (c) Yishak T. Lemmi. 
//
// Licensed under the Apache License, Version 2.0 (the "License")
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
// http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.
//

using MValidation.Benchmarks;
using MValidation.Caching;
using MValidation.Caching.Memory;
using MValidation.Utility.Implementation;
using System;
using System.Linq.Expressions;

namespace MvalidationTest.Caching
{
    public class ConcurrentDictionaryCacheTest : LoggingTest
    {
        record IntCacheKey(int Key) : CacheKey();
        [Fact]
        public void ClearTest()
        {
            CacheOptions options = new CacheOptions(TimeSpan.FromSeconds(10), 15);
            var cache = new ConcurrentDictionaryCache<IntCacheKey>(options);
            cache.Set(new IntCacheKey(1), "Some string");
            Assert.Equal(1, cache.Count);
            cache.Clear();
            Assert.Equal(0, cache.Count);
        }

        [Fact]
        public void SetTest()
        {
            CacheOptions options = new CacheOptions(TimeSpan.FromMilliseconds(12), 12);
            var cache = new ConcurrentDictionaryCache<IntCacheKey>(options);
            for (int i = 0; i < 25; i++)
            {
                cache.Set(new IntCacheKey(i), "Some string");
                Console.WriteLine($"Size: {cache.Count}");
            }
        }

        [Fact]
        public void GetTest()
        {
            CacheOptions options = new CacheOptions(TimeSpan.FromMilliseconds(12), 12);
            var cache = new ConcurrentDictionaryCache<IntCacheKey>(options);
            var rnd = new Random();
            int count = 0;
            int hit = 0;
            for(int i = 0; i < 1000; i++)
            {
                count++;
                var item = rnd.Next(25);
                var key = new IntCacheKey(item);
                string entry = null;
                string? value = null;
                if (cache.TryGetEntry(key, out value))
                {
                    hit++;
                    Console.WriteLine($"Size: {cache.Count}, Access: {count}, Hit: {hit}, SuccessRate: {1.0*hit / count}");
                } else
                {
                    cache.Set(key, $"string {item}");
                }
            }
        }

        [Fact]
        public void ExpressionTreeHashAlgorithmTest()
        {
            Expression<Func<SampleProfile, string>> pName = p => p.Name;
            Expression<Func<BenchmarkInput, string>> iName = i => i.Name; 
            var pHashCode = new ExpressionTreeHashAlgorithm().Compute(pName);
            var iHashCode = new ExpressionTreeHashAlgorithm().Compute(iName);
            Assert.NotEqual(pHashCode, iHashCode);
        }

        [Fact]
        public void ExpressionTreeHashAlgorithmOnPersonTest()
        {
            Expression<Func<Person, string>> pName = p => p.Name;
            Expression<Func<Person, int>> pAge = p => p.Age;
            var pHashCode = new ExpressionTreeHashAlgorithm().Compute(pName);
            var iHashCode = new ExpressionTreeHashAlgorithm().Compute(pAge);
            Assert.NotEqual(pHashCode, iHashCode);
        }

        [Fact]
        public void ExpressionTreeHashAlgorithmOnAddressTest()
        {
            Expression<Func<Address, string>> aStreet = a => a.Street;
            Expression<Func<Address, string>> aCity = a => a.City;
            var sHashCode = new ExpressionTreeHashAlgorithm().Compute(aStreet);
            var cHashCode = new ExpressionTreeHashAlgorithm().Compute(aCity);
            Assert.NotEqual(sHashCode, cHashCode);
        }
    }
}
