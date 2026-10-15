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

using System.Linq.Expressions;

namespace MvalidationTest.PersistenceTests
{
    public class BlockExpressionTest : LoggingTest
    {
        Expression FindParameter(IEnumerable<Expression> expressions, string name)
        {
            return expressions.First(p => ((ParameterExpression)p).Name == "t");
        }
        [Fact]
        public void CreateBlockExpressionTest()
        {
            var i = new ImageUpload() { FileName=string.Empty, ImageFormat=string.Empty, ImageSize=0 };
            var lambdaParameter = Expression.Parameter(typeof(SampleProfile), "p");
            var localParameter = Expression.Parameter(typeof(ImageUpload), "t");
            IEnumerable<ParameterExpression> lambdaParameters = [lambdaParameter];
            IEnumerable<ParameterExpression> localParameters = [localParameter];
            var jointParameters = lambdaParameters.Concat(localParameters);
            var blockExpression = Expression.Block(localParameters, new Expression[]
            {
                Expression.Assign(FindParameter(jointParameters,"t"), Expression.New(typeof(ImageUpload))),
                Expression.Assign(
                    Expression.MakeMemberAccess(FindParameter(jointParameters,"t"),typeof(ImageUpload).GetProperty(nameof(ImageUpload.FileName))!),
                    Expression.MakeMemberAccess(lambdaParameter,typeof(SampleProfile).GetProperty(nameof(SampleProfile.FileName))!)),
                Expression.Assign(
                    Expression.MakeMemberAccess(FindParameter(jointParameters,"t"),typeof(ImageUpload).GetProperty(nameof(ImageUpload.ImageFormat))!),
                    Expression.MakeMemberAccess(lambdaParameter,typeof(SampleProfile).GetProperty(nameof(SampleProfile.ImageFormat))!)),
                Expression.Assign(
                    Expression.MakeMemberAccess(FindParameter(jointParameters, "t"),typeof(ImageUpload).GetProperty(nameof(ImageUpload.ImageSize))!),
                    Expression.MakeMemberAccess(lambdaParameter,typeof(SampleProfile).GetProperty(nameof(SampleProfile.ImageSize))!)),
                localParameter
            });
            var lambda = Expression.Lambda<Func<SampleProfile, ImageUpload>>(blockExpression, lambdaParameter);
            var func = lambda.Compile();
            var map = func(new SampleProfile() { FileName = "Filename", ImageFormat = "ImageFormat", ImageSize = 100000 });
            Assert.Equivalent(new ImageUpload() { FileName = "Filename", ImageFormat = "ImageFormat", ImageSize = 100000 }, map);
        }
    }
}
