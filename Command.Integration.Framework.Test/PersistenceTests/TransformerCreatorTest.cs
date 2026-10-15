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


using MValidation.Persistence.Implementation;
using System;
using System.Linq.Expressions;

namespace MvalidationTest.PersistenceTest
{
    public class TransformerCreatorTest : LoggingTest
    {

        [Fact]
        public void CreateMemberTransformerExpression()
        {
            //Test sample
            var profile = new SampleProfile() { Name = "Yishak" };
            Expression<Func<SampleProfile, string>> expression = p => p.Name;
            var expected = expression.Compile()(profile);

            //Create object under test
            var creator = new TransformerCreator();

            //Run test
            var transformer = creator.CreateTransformer(expression);
            var rtExpression = creator.Load <SampleProfile, string>(transformer);

            //Verify
            var actual = rtExpression.Compile()(profile);
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void CreateConstantTransformerExpression()
        {
            //Test sample
            var profile = new SampleProfile() { Name = "Yishak" };
            Expression<Func<SampleProfile, string>> expression = p => "Yishak";
            var expected = expression.Compile()(profile);

            //Create object under test
            var creator = new TransformerCreator();

            //Run test
            var transformer = creator.CreateTransformer(expression);
            var rtExpression = creator.Load<SampleProfile, string>(transformer);

            //Verify
            var actual = rtExpression.Compile()(profile);
            Assert.Equivalent(expected, actual);
        }

        [Fact]
        public void CreateInitializationTransformerExpression()
        {
            //Test sample
            var profile = new SampleProfile();
            Expression<Func<SampleProfile, Address>> expression = p => new Address() { Country = "Ethiopia", City = "Addis Ababa", Street = "Churchill 70" };
            var expected = expression.Compile()(profile);

            //Create object under test
            var creator = new TransformerCreator();

            //Run test
            var transformer = creator.CreateTransformer(expression);
            var rtExpression = creator.Load<SampleProfile, Address>(transformer);

            //Verify
            var actual = rtExpression.Compile()(profile);
            Assert.Equivalent(expected, actual);
        }

        [Fact]
        public void CreateProjectionTransformerExpression()
        {
            //Test sample
            var sampleProfile = new SampleProfile() { Name = "Name", City = "City", Street = string.Empty };
            Expression<Func<SampleProfile, Address>> expression = p => new Address() { City = p.City, Country = p.Country, PostalCode = p.PostalCode, Street = p.Street };
            var expected = expression.Compile()(sampleProfile);

            //Create object under test
            var creator = new TransformerCreator();

            //Run test
            var transformer = creator.CreateTransformer(expression);
            var rtExpression = creator.Load<SampleProfile, Address>(transformer);

            //Verify
            var actual = rtExpression.Compile()(sampleProfile);
            Assert.Equivalent(expected, actual);
        }

        [Fact]
        public void CreateFunctionCallTransformerExpression()
        {
            //Test sample
            var sampleProfile = new SampleProfile() { Name = "Name", City = "City", Street = string.Empty };
            Expression<Func<SampleProfile, string>> expression = p => p.Name.ToUpper();
            var expected = expression.Compile()(sampleProfile);

            //Create object under test
            var creator = new TransformerCreator();

            //Run test
            var transformer = creator.CreateTransformer(expression);
            var rtExpression = creator.Load<SampleProfile, string>(transformer);

            //Verify
            var actual = rtExpression.Compile()(sampleProfile);
            Assert.Equivalent(expected, actual);
        }

        [Fact(Skip = "No more supported.")]
        public void CreateCustomFunctionCallTransformerExpression()
        {
            //Test sample
            int expectedAge = 35;
            var sampleProfile = new SampleProfile() { DateOfBirth = DateTime.Now.AddYears(-expectedAge) };
            Expression<Func<DateTime, int>> expression = d => ComputeAge(d);
            var expected = expression.Compile()(sampleProfile.DateOfBirth);

            //Create object under test
            var creator = new TransformerCreator();

            //Run test
            var transformer = creator.CreateTransformer(expression);
            var rtExpression = creator.Load<DateTime, int>(transformer);
            var actual = rtExpression.Compile()(sampleProfile.DateOfBirth);

            //Verify
            Assert.Equal(expected, actual);
            Assert.Equal(expectedAge, actual);
        }

        [Fact]
        public void CreateCustomStaticFunctionCallTransformerExpression()
        {
            //Test sample
            var sampleAddress = new Address() { Country = "Ethiopia", City = "Addis Ababa", Street = "Churchill 70" };
            Expression<Func<Address, string>> expression = d => ComputeAddressLine(d);
            var expected = expression.Compile()(sampleAddress);

            //Create object under test
            var creator = new TransformerCreator();

            //Run test
            var transformer = creator.CreateTransformer(expression);
            var rtExpression = creator.Load<Address, string>(transformer);
            var actual = rtExpression.Compile()(sampleAddress);

            //Verify
            Assert.Equal(expected, actual);
        }

        [Fact]
        public void CreateBinaryTransformerExpression()
        {
            //Test sample
            double expectedDays = 75.6;
            var sampleDays = DateTime.Now.AddDays(expectedDays);
            Expression<Func<DateTime, double>> expression = d => (DateTime.Now - d).TotalDays;
            var expected = expression.Compile()(sampleDays);

            //Create object under test
            var creator = new TransformerCreator();

            //Run test
            var transformer = creator.CreateTransformer(expression);
            var rtExpression = creator.Load<DateTime, double>(transformer);

            //Verify
            var actual = rtExpression.Compile()(sampleDays);
            Assert.Equal(Math.Round(expected, 1), Math.Round((double)actual, 1));
        }

        public int ComputeAge(DateTime dateOfBirth)
        {
            return DateTime.Now.Year - dateOfBirth.Year;
        }

        public static string ComputeAddressLine(Address address)
        {
            return $"{address.Street} {address.City}, {address.Country} [{address.PostalCode}]";
        }
    }
}
