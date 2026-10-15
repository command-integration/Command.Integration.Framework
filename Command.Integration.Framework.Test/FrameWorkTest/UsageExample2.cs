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
using MValidation.Context.DTO;
using MValidation.Context.Implementation;
using MValidation.Entities;
using MValidation.Tree.Implementation;

namespace MvalidationTest.FrameWorkTest
{
    public class UsageExample2 : LoggingTest
    {
        [Fact]
        public void ContextSubsystemTest()
        {
            // create factory objects
            var contextStateFactory = new ContextStateFactory();
            var contextFactory = new ContextFactory(contextStateFactory);

            // create validation context
            var validationContext = contextFactory.CreateContext<Person>(Comparer<Person>.Default, [], [null]);

            // populate validation error templates
            var register = contextStateFactory.GetMessageTemplateRegister();
            register.Register(ValidationRuleName.NotNull, "{PropertyName} is required.");
            register.Register(ValidationRuleName.NotEmpty, "{PropertyName} shall not be empty.");
            register.Register(ValidationRuleName.MinMax, "{PropertyName} shall be greater than or equal to {MinimumValue} but " +
                    "less than {MaximumValue}. It is {PropertyValue}.");

            // acquire context builder
            var contextBuilder = contextFactory.GetContextBuilder(validationContext);

            // initial state of the context is the root, rules are applied to Person
            contextBuilder.ApplyRule(ValidationRuleName.NotNull, []);

            // context state matching to Person.Name target is created
            contextBuilder.CreateContext(new ContextDTO<Person, string>("Name", p => p.Name));

            // changing the context to Person.Name target to apply the NotEmpty validation rule on it
            contextBuilder.SetPath("Name");
            contextBuilder.ApplyRule(ValidationRuleName.NotEmpty, []);

            // changing to context back to the root to create the context Person.Age
            contextBuilder.SetPath(string.Empty);
            contextBuilder.CreateContext(new ContextDTO<Person, int>("Age", p=>p.Age));

            //changing the context to Person.Age target to apply the MinMax validation rule on it
            contextBuilder.SetPath("Age");
            contextBuilder.ApplyRule(ValidationRuleName.MinMax,
                [new ValueRuleArgument(ArgumentName.MinimumValue, 18, typeof(int)), new ValueRuleArgument(ArgumentName.MaximumValue, 65, typeof(int))]);

            //verifying the context state machine we have built switches to the appropriate state  when the path is set
            validationContext.SetPath(string.Empty);

            //since the NotNull rule applied to the root context does not have an argument, exception should be thrown
            Assert.Throws<ArgumentException>(() => validationContext.GetNamedArgument<Person>(ValidationRuleName.NotNull, ArgumentName.MinimumValue, 0));

            validationContext.SetPath("Age");

            // the Person.Age context has MinMax rule applied to it and the MinimumValue argument is 18
            var min = validationContext.GetNamedArgument<int>(ValidationRuleName.MinMax, ArgumentName.MinimumValue, 0);
            Assert.Equal(18, min);
        }
    }
}
