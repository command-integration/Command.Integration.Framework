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

using MValidation.Context.DTO;
using MValidation.Context.Implementation;
using MValidation.Entities;
using MValidation;
using MValidation.Tree.Implementation;
using Moq;
using Xunit.Sdk;

namespace MvalidationTest.FrameWorkTest
{
    public class UsageExample3 : LoggingTest
    {
        [Fact]
        public void ValidationTreeSubsystemTest()
        {
            // create factory objects
            var contextStateFactory = new ContextStateFactory();
            var contextFactory = new ContextFactory(contextStateFactory);
            var validationTargetFactory = new ValidationTargetFactory(contextFactory);
            var validationTreeFactory = new ValidationTreeFactory(validationTargetFactory);
            var validationRuleFactory = new ValidationRuleFactory(contextFactory, validationTreeFactory);

            // create validation builder
            var validationTreeBuilder = validationTreeFactory.BuildValidationTree<Person>();

            // acquire validation tree
            var validationTree = validationTreeFactory.GetValidationTree(validationTreeBuilder);

            // initial target of the validation tree is the root, rules are applied to Person
            var personNotNullRule = validationRuleFactory.Create<Person>(ValidationRuleName.NotNull);
            validationTreeBuilder.ApplyRule(personNotNullRule);

            // creating the Person.Name target
            validationTreeBuilder.CreateTarget<Person, string>("Name");

            // setting the current target to Person.Name to apply the NotEmpty validation rule on it
            validationTree.SetPath("Name");
            var nameNotEmptyRule = validationRuleFactory.Create<string>(ValidationRuleName.NotEmpty);
            validationTreeBuilder.ApplyRule(nameNotEmptyRule);

            // changing to current target back to the root to create the Person.Age target
            validationTree.SetPath(string.Empty);
            validationTreeBuilder.CreateTarget<Person, int>("Age");

            //changing the current target to Person.Age to apply the MinMax validation rule on it
            validationTree.SetPath("Age");
            var ageInRangeRule = validationRuleFactory.Create<int>(ValidationRuleName.MinMax);
            validationTreeBuilder.ApplyRule(ageInRangeRule);

            //verifying the root contains the default (on which rules targeting Person are attached) and two regular
            //target branches: ([string.Empty, "Name", "Age"])
            var branches = ((CompositeValidationTarget<Person>)validationTree.Root) //using implementation class is not recommended 
                .Targets.Select(t => t.Name).ToHashSet();
            Assert.Equal([string.Empty, "Name","Age"], branches);
        }
    }
}
