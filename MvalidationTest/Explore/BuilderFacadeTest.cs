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
using MValidation.Implementations;
using MValidation.Implementations.Builders;
using MValidation.Implementations.Validators;
using MValidation.Implementations.Visitors;
using MValidation.Interfaces.Builders;
using MValidation.Interfaces.Context;
using MValidation.Interfaces.Validators;
using MValidation.Interfaces.Visitors;
using MvalidationTest.Utility;
using System.IO;
using System.Linq.Expressions;
using System.Net.Mail;

namespace MvalidationTest.Explore
{
    public class BuilderFacadeTest
    {
        [Fact]
        public void SuccessTest() 
        {
            IBuilder<SampleProfile> builder = new PackageBuilder<SampleProfile>();
            builder.On().WithEmpty(new SampleProfile()).WithComparer(SampleProfileComparer.Default)
                .Apply(new NotNullValidationRule<SampleProfile>())
                .Apply(new NotEmptyValidationRule<SampleProfile>());
            builder.On(s => s.Name).WithEmpty(string.Empty)
                .Apply(new NotNullValidationRule<string>())
                .Apply(new NotEmptyValidationRule<string>());
            builder.On("NameLength", s => s.Name.Length).And().WithEmpty(int.MinValue)
                .Apply(
                    new MinMaxValidationRule<int>(),
                    arguments => arguments.Add(ArgumentName.MinimumValue, 10).Add(ArgumentName.MaximumValue, 25));
            builder.On("City", s => s.City).Branch(branch =>
            {
                branch.On().WithEmpty(string.Empty)
                    .Apply(new NotEmptyValidationRule<string>());
                branch.On(c => c.Length)
                    .Apply(
                        new MinMaxValidationRule<int>(),
                        arguments => arguments.Add(ArgumentName.MinimumValue, 5).Add(ArgumentName.MaximumValue, 20));
            });
            builder.On("ImageUpload", s=>new ImageUpload()).Map(i=>i.FileName, p=>p.FileName).Map(i=>i.ImageSize, p=>p.ImageSize).And()
                .WithComparer(ImageUploadComparer.Default)
                .Apply(new NotEmptyValidationRule<ImageUpload>());
            IValidationPackage<SampleProfile> validationPackage = ((IPackageBuilder<SampleProfile>)builder).Build();
            var result = validationPackage.Validate(null);
            var expected = new ValidationResult.NonCompliant();
            Assert.Equal(expected, result, Comparers.ValidationResultsAreEqual);
        }
        
    }
    interface IValidationPackage<Subject>
    {
        ValidationResult Validate(Subject subject);
        IEnumerable<string> ErrorMessages { get; }
        ValidationPackage<Subject> Extender { get; }
    }
    interface IBuilder<Subject>
    {
        ITargetBuilder<Subject> On();
        ITargetBuilder<TTarget> On<TTarget>(Expression<Func<Subject,TTarget>> expression);
        ITransformerBuilder<Subject, TTarget> On<TTarget>(string path, Expression<Func<Subject,TTarget>> expression);
        void Configure<TTarget>();
    }

    interface IPackageBuilder<Subject>
    {
        IValidationPackage<Subject> Build();
    }

    interface ITargetBuilder<TTarget>
    {
        ITargetBuilder<TTarget> WithComparer(IComparer<TTarget> comparer);
        ITargetBuilder<TTarget> WithNull(TTarget target);
        ITargetBuilder<TTarget> WithEmpty(TTarget target);
        ITargetBuilder<TTarget> Apply(IValidationRule<TTarget> rule);
        ITargetBuilder<TTarget> Apply(IValidationRule<TTarget> rule, Action<IArgumentBuilder<TTarget>> arguments);
    }

    interface ITransformerBuilder<Subject, TTarget>
    {
        ITransformerBuilder<Subject, TTarget> Map(Expression<Func<TTarget, object>> target, Expression<Func<Subject, object>> subject);
        ITargetBuilder<TTarget> And();
        void Branch(Action<IBuilder<TTarget>> configure);
        void Extend(ValidationPackage<TTarget> extender);
    }

    class PackageBuilder<Subject> : Builder<Subject>, IPackageBuilder<Subject>
    {
        readonly IValidationBuilder<Subject> _validationBuilder;
        public PackageBuilder()
        {
            _validationBuilder = ValidationBuilder<Subject>.Create();
        }
        public IValidationPackage<Subject> Build()
        {
            var result = _validationBuilder.BuildPackage();
            return new Validation<Subject>(
                result.Validator,
                result.Context,
                result.Visitor,
                result);
        }
    }
    class Builder<Subject> : IBuilder<Subject>
    {
        private readonly  IValidatorBuilder<Subject> _validatorBuilder;
        private readonly List<Action<IValidatorBuilder<Subject>>> _builderActions;
        private Action? _runBuildTarget = null;
        private object? _transformerBuilder = null;
        private object? _targetBuilder = null;
        public Builder()
        {
            _validatorBuilder = ValidatorBuilder<Subject>.Create();
            _builderActions = [];
        }

        public ITargetBuilder<Subject> On()
        {
            if(_runBuildTarget != null)
            {
                _runBuildTarget();                
            }
            _runBuildTarget = () => Configure<Subject>();
            var targetBuilder = new TargetBuilder<Subject>();
            _targetBuilder = targetBuilder;
            return targetBuilder;
        }

        public ITargetBuilder<TTarget> On<TTarget>(Expression<Func<Subject, TTarget>> expression)
        {
            if (_runBuildTarget != null)
            {
                _runBuildTarget();
            }
            _runBuildTarget = () => Configure<TTarget>();
            var targetBuilder = new TargetBuilder<TTarget>(expression);
            _targetBuilder = targetBuilder;

            return targetBuilder;
        }

        public ITransformerBuilder<Subject, TTarget> On<TTarget>(string path, Expression<Func<Subject, TTarget>> expression)
        {
            if (_runBuildTarget != null)
            {
                _runBuildTarget();
            }
            _runBuildTarget = () => Configure<TTarget>();
            var targetBuilder = new TargetBuilder<TTarget>();
            _targetBuilder = targetBuilder;
            var transformerBuilder = new TransformerBuilder<TTarget>(path, expression, targetBuilder);
            _transformerBuilder = transformerBuilder;
            return transformerBuilder;
        }

        // This method is to be run to store branch building actions to underlying validatorBuilder before
        // a new branch building actions are commences  
        public void Configure<TTarget>()
        {
            if (typeof(TTarget) == typeof(Subject)) //applies to the main branch of the validator
            {
                //directly storing to root validator
                _validatorBuilder.On(((TargetBuilder<Subject>)_targetBuilder!).Configure);

                //recording all branch building actions to be replayed by any potential nesting branch builder
                _builderActions.Add(builder => builder.On(b => ((TargetBuilder<Subject>)_targetBuilder).Configure(b)));
            }
            else //applies to target branches with required transformation to the target
            {
                if(_transformerBuilder != null) //if target is a property of the subject
                {
                    //directly storing to root validator
                    _validatorBuilder.On<TTarget>(
                        ((TransformerBuilder<TTarget>)_transformerBuilder!).Configure, 
                        ((TargetBuilder<TTarget>)_targetBuilder!).Configure);

                    //recording all branch building actions to be replayed by any potential nesting branch builder
                    _builderActions.Add(builder => builder.On<TTarget>(
                        t=> ((TransformerBuilder<TTarget>)_transformerBuilder!).Configure(t), 
                        b => ((TargetBuilder<TTarget>)_targetBuilder).Configure(b)));
                }
                else //when target requires complex transformation (property chain, projection to predefined type such as rollup type, and others)
                {
                    //directly storing to root validator
                    _validatorBuilder.On<TTarget>(
                        ((TargetBuilder<TTarget>)_targetBuilder!).Configure,
                        ((TargetBuilder<TTarget>)_targetBuilder!).Configure);

                    //recording all branch building actions to be replayed by any potential nesting branch builder
                    _builderActions.Add(builder => builder.On<TTarget>(
                        t => ((TargetBuilder<TTarget>)_targetBuilder!).Configure(t),
                        b => ((TargetBuilder<TTarget>)_targetBuilder).Configure(b)));
                }
            }

            // resetting transformer and target builders 
            _transformerBuilder = null;
            _targetBuilder = null;
        }

        //This method applies all branch building actions to nested validator builder 
        public void Configure(IValidatorBuilder<Subject> builder)
        {
            foreach (Action<IValidatorBuilder<Subject>> builderAction in _builderActions)
            {
                builderAction(builder);
            }
        }
        class TransformerBuilder<TTarget> : ITransformerBuilder<Subject, TTarget>
        {
            private readonly List<Action<ITargetTransformerBuilder<Subject,TTarget>>> _builderActions;
            private readonly string _path;
            readonly TargetBuilder<TTarget> _targetBuilder;
            private Expression<Func<Subject, TTarget>> _expression;
            
            public TransformerBuilder(string path, Expression<Func<Subject, TTarget>> expression, TargetBuilder<TTarget> targetBuilder)
            {
                _expression = expression;
                _builderActions = [];
                _path = path;
                _targetBuilder = targetBuilder;
            }


            public ITargetBuilder<TTarget> And()
            {
                _builderActions.Add(builder => builder.WithPathAndTransformerLambda(_path, _expression));
                return _targetBuilder;
            }
            public ITransformerBuilder<Subject, TTarget> Map(Expression<Func<TTarget, object>> target, Expression<Func<Subject, object>> subject)
            {
                _expression = _expression.Map(target,subject);
                return this;
            }

            public void Configure(ITargetTransformerBuilder<Subject, TTarget> builder)
            {
                if(_builderActions.Count > 0)
                {
                    _builderActions[0](builder);
                }
            }

            public void Branch(Action<IBuilder<TTarget>> configure)
            {
                _builderActions.Add(builder => builder.WithPathAndTransformerLambda(_path, _expression));
                _targetBuilder.Branch(configure);
            }

            public void Extend(ValidationPackage<TTarget> extender)
            {
                _targetBuilder.Extend(extender);
            }
        }
        class TargetBuilder<TTarget> : ITargetBuilder<TTarget>
        {
            readonly List<Action<IValidationTargetBuilder<TTarget>>> _builderActions;
            readonly Action<ITargetTransformerBuilder<Subject, TTarget>>? _transformerBuilderAction = null;
            private Builder<TTarget>? _branchBuilder = null;
            public TargetBuilder()
            {
                _builderActions = [];
            }
            public TargetBuilder(Expression<Func<Subject, TTarget>> expression)
                :this()
            {
                _transformerBuilderAction = (t => t.WithTransformerLambda(expression));
            }

            public ITargetBuilder<TTarget> Apply(IValidationRule<TTarget> rule)
            {
                _builderActions.Add(builder=>builder.Apply(rule));
                return this;
            }

            public ITargetBuilder<TTarget> Apply(IValidationRule<TTarget> rule, Action<IArgumentBuilder<TTarget>> arguments)
            {
                _builderActions.Add(builder => builder.Apply(rule, arguments));
                return this;
            }

            public ITargetBuilder<TTarget> WithComparer(IComparer<TTarget> comparer)
            {
                _builderActions.Add(builder => builder.AddComparer(comparer));
                return this;
            }

            public ITargetBuilder<TTarget> WithEmpty(TTarget target)
            {
                _builderActions.Add(builder => builder.AddFactory(()=>target));
                return this;
            }

            public ITargetBuilder<TTarget> WithNull(TTarget target)
            {
                return this;
            }
            public void Configure(IValidationTargetBuilder<TTarget> builder)
            {
                foreach(Action<IValidationTargetBuilder<TTarget>> action in _builderActions)
                {
                    action(builder);
                }
                if (_branchBuilder != null)
                {
                    builder.AddValidator(_branchBuilder.Configure);
                }
            }

            public void Configure(ITargetTransformerBuilder<Subject, TTarget> builder)
            {
                if(_transformerBuilderAction != null)
                {
                    _transformerBuilderAction(builder);
                }
            }

            public void Branch(Action<Builder<TTarget>> configure)
            {
                _branchBuilder = new Builder<TTarget>();
                configure(_branchBuilder);
            }

            public void Extend(ValidationPackage<TTarget> extender)
            {
                _builderActions.Add(builder => builder.AddValidator(extender));
            }
        }
    }
    class Validation<Subject> : IValidationPackage<Subject>
    {
        readonly IValidator<Subject> _validator;
        readonly IValidationContext _validationContext;
        readonly ValidationVisitor<Subject> _visitor;
        readonly ValidationPackage<Subject> _extender;
        private bool _validated = false;

        public Validation(IValidator<Subject> validator,
            IValidationContext validationContext,
            ValidationVisitor<Subject> visitor,
            ValidationPackage<Subject> extender)
        {
            _validator = validator;
            _validationContext = validationContext;
            _visitor = visitor;
            _extender = extender;
        }
        public IEnumerable<string> ErrorMessages 
        { 
            get {
                if (!_validated) {
                    throw new InvalidOperationException("Not validated. Try Validate first");
                }
                return _visitor.Errors;
            }
        }

        public ValidationPackage<Subject> Extender => _extender;

        public ValidationResult Validate(Subject subject)
        {
            _validationContext.Subject = subject;
            _validator.Accept(_visitor);
            _validated = true;
            return _visitor.Result.All(r => r is ValidationResult.Compliant)
                ? new ValidationResult.Compliant()
                : new ValidationResult.NonCompliant();
        }
    }
}
