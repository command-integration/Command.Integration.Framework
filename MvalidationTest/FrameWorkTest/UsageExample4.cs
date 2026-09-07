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
using MValidation.Builder.Implementation;
using MValidation.Caching.Memory;
using MValidation.Context.Implementation;
using MValidation.Entities;
using MValidation.Extensions;
using MValidation.Persistence.Implementation;
using MValidation.Persistence;
using MValidation.Tree.Implementation;

namespace MvalidationTest.FrameWorkTest
{
    public class UsageExample4 : LoggingTest
    {

        [Fact]
        public void BuilderSubsystem()
        {
            //Creating the required factories to build complete validation function
            var contextStateFactory = new ContextStateFactory();
            var contextFactory = new ContextFactory(contextStateFactory);
            var validationTargetFactory = new ValidationTargetFactory(contextFactory);
            var validationTreeFactory = new ValidationTreeFactory(validationTargetFactory);
            var ruleFactory = new ValidationRuleFactory(contextFactory, validationTreeFactory);
            IPersistentStateFactory persistentStateFactory = new PersistentStateFactory(contextFactory);
            var cacheFactory = new MemoryCacheFactory();
            IPersistanceFactory persistanceFactory = new PersistanceFactory(persistentStateFactory, cacheFactory);
            var builderFactory = new BuilderFactory(contextFactory, validationTreeFactory, ruleFactory, persistanceFactory);

            // building a validation function
            var builder = builderFactory.CreateBuilder<Person>();
            builder.On()
                .WithNull(null)
                .NotNull()
                .Apply();
            builder.On(p=>p.Name)
                .WithNull(null)
                .WithEmpty(string.Empty)
                .NotEmpty()
                .Apply();
            builder.On(p=>p.Age)
                .Between(18,65)
                .Apply();

            //build result to use for execution with a visitor object
            var build = builder.Build();

            //creating the visitor
            var visitor = builderFactory.CreateVisitor(build);

            //validating a Person instance complying with the NotNull and MinMax rules, however non-compliant with NotEmpty applied to its Name property 
            var errors = visitor.Validate(build.ValidationTree.Root, new Person(string.Empty, null, 35));

            //expecting a single error message on non compliant Name
            Assert.Equal(["Name shall not be empty."], errors);
        }
    }
}
