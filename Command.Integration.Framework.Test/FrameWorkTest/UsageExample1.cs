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

using MValidation;
using MValidation.Entities;
using MValidation.Extensions;
using MValidation.Implementation;
using System.Reflection;
using System.Xml.Linq;

namespace MvalidationTest.FrameWorkTest
{
    // defining the subject
    public record Person(string Name, string? Gender, int Age);

    //
    // client defined PersonValidation class
    public class PersonValidator : ValidatorBase<Person>
    {
        public PersonValidator() 
        {
            //the required person validation rule 
            On().WithNull(null).NotNull().Apply();

            //the required name validation rule
            On(p=>p.Name).WithEmpty(string.Empty).NotEmpty().Apply();

            //the minmax age validation rule with minimum value of 18 and less than 65 years
            On(p => p.Age).Between(18,65).Apply();
            Build();
        }
    }


    public class UsageExample1 : LoggingTest
    {
        [Fact]
        public void Example1()
        {
            // an instance of a person to validation
            var mrBond = new Person("Bond", null, 45);

            // an instance of PersonValidator
            var validator = new PersonValidator();
            var errors = validator.Validate(mrBond);
            Assert.Empty(errors);
        }
    }
}
