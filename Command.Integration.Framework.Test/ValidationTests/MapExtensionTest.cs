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


using MValidation.Implementations;
using System.Linq.Expressions;

namespace MvalidationTest.ValidationTests
{
    public class MapExtensionTest
    {
        [Fact]
        public void MappingImageUploadTest()
        {
            SampleProfile profile = new SampleProfile()
            {
                FileName = "FileName",
                ImageFormat = "JPEG",
                ImageSize = 32000
            };
            string expected = $"[{nameof(SampleProfile.FileName)}, {nameof(SampleProfile.ImageFormat)}, {nameof(SampleProfile.ImageSize)}]";
            //Building test object
            Expression<Func<SampleProfile, ImageUpload>> expression = s => new ImageUpload();
            expression = expression
                .Map(i => i.FileName, s => s.FileName)
                .Map(i => i.ImageFormat, s => s.ImageFormat)
                .Map(i => i.ImageSize, s => s.ImageSize);

            var actual = expression.MapToPath();
            Assert.Equal(expected, actual);
        }
    }
}
