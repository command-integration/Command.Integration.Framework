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


using MValidation.Context.Implementation;
using MValidation.Implementations;
using MValidation.Interfaces;
using System.Linq.Expressions;

namespace MvalidationTest.ValidationTests
{
    public class LambdaExpressionAndPathConversionTest
    {
        [Fact]
        public void SingleNodeToPathConversionTest()
        {
            Expression<Func<SampleProfile, string>> expression = s => s.Name;
            string expected = "Name";
            var actual = expression.Transform();
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void TwoNodeToPathConversionTest()
        {
            Expression<Func<SampleProfile, int>> expression = s => s.Name.Length;
            string expected = "Name.Length";
            var actual = expression.Transform();
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void SingleNodeToExpressionTest()
        {
            string path = nameof(SampleProfile.DateOfBirth);
            var actual = path.Transform<SampleProfile, DateTime>();
        }

        [Fact]
        public void TwoNodeToExpressionTest()
        {
            string path = "DateOfBirth.Year";
            var actual = path.Transform<SampleProfile, int>();
        }

        [Fact]
        public void SingleNodeRoundTripTransformTest()
        {
            string path = "Name.Length";
            var actual = path.Transform<SampleProfile, int>().Transform();
            Assert.Equal(path, actual);
        }

        [Fact]
        public void TwoNodeRoundTripTransformTest()
        {
            string path = "DateOfBirth.Year";
            var actual = path.Transform<SampleProfile, int>().Transform();
            Assert.Equal(path, actual);
        }

        [Fact]
        public void SingleNodeToITargetTransformer()
        {
            SampleProfile profile = new SampleProfile() { Name = "Name" };
            string path = nameof(SampleProfile.Name);
            var expectedType = typeof(TargetTransformer<SampleProfile, string>);
            var expectedTransformResult = profile.Name;
            var transform = path.Transform(typeof(SampleProfile), typeof(string));
            var actualType = transform.GetType();
            Assert.Equal(expectedType, actualType);
            var actualTransformResult = ((TargetTransformer<SampleProfile, string>)transform).GetTarget(profile);
            Assert.Equal(expectedTransformResult, actualTransformResult);
        }

        [Fact]
        public void TwoNodeToITargetTransformer()
        {
            SampleProfile profile = new SampleProfile() { Name = "Name" };
            string path = $"{nameof(SampleProfile.Name)}.{nameof(string.Length)}";
            var expectedType = typeof(TargetTransformer<SampleProfile, int>);
            var expectedTransformResult = profile.Name.Length;
            var transform = path.Transform(typeof(SampleProfile), typeof(int));
            var actualType = transform.GetType();
            Assert.Equal(expectedType, actualType);
            var actualTransformResult = ((TargetTransformer<SampleProfile, int>)transform).GetTarget(profile);
            Assert.Equal(expectedTransformResult, actualTransformResult);
        }

        [Fact]
        public void IdentityToITargetTransformer()
        {
            SampleProfile profile = new SampleProfile() { Name = "Name" };
            string path = string.Empty;
            var expectedType = typeof(TargetTransformer<SampleProfile, SampleProfile>);
            var expectedTransformResult = profile;
            var transform = path.Transform(typeof (SampleProfile), typeof(SampleProfile));
            var actualType = transform.GetType();
            Assert.Equal(expectedType, actualType);
            var actualTransformResult = ((TargetTransformer<SampleProfile,SampleProfile>)transform).GetTarget(profile);
            Assert.Equal(expectedTransformResult, actualTransformResult, (a, b) => SampleProfileComparer.Default.Compare(a, b) == 0);
        }
    }
}
