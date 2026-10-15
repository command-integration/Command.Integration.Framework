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


using MValidation.Entities;
using MValidation.Persistence.Implementation;
using System.Linq.Expressions;

namespace MvalidationTest.PersistenceTest
{
    public class ProviderTest : LoggingTest
    {
        [Fact]
        public void TestClassComparer()
        {
            var ct = typeof(IComparer<SampleProfile>);
            TransformationType comparerTransformationType = new TransformationType(ct.AssemblyQualifiedName!);
            IProviderCreator transformerCreator = new ProviderCreator();
            var comparer = SampleProfileComparer.Default;
            var comparerType = comparer.GetType();
            var expression = Expression.Constant(comparer);
            //Assert.Equivalent(expected, actual);
        }
    }
}
