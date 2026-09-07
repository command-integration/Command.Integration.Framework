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
using System.Linq.Expressions;
using Moq;
using MValidation.Implementations;
using MValidation.Implementations.Context;
using MValidation.Implementations.Validators;
using MValidation.Context.Implementation;
using MValidation;

namespace MvalidationTest.ValidationTests
{
    public class ContextFacadeTest
    {
        [Fact]
        public void TestNewContext()
        {
            IErrorMessageHandler handler = new Mock<IErrorMessageHandler>().Object;
            IContext context = new Context<SampleProfile>(handler);
            Assert.Equal(string.Empty, context.Current().Name);
        }

        [Fact]
        public void TestCreateContextOnCompositeContextState()
        {
            IErrorMessageHandler handler = new Mock<IErrorMessageHandler>().Object;
            IContext context = new Context<SampleProfile>(handler);
            IContextBuilder builderContext = (IContextBuilder)context;
            builderContext.CreateContext(new Context<SampleProfile, string>("Name", s => s.Name));
            context.SetPath("Name");
            Assert.Equal("Name", context.Current().Name);
        }

        [Fact]
        public void TestCreateContextOnContextState()
        {
            IErrorMessageHandler handler = new Mock<IErrorMessageHandler>().Object;
            IContext context = new Context<SampleProfile>(handler);
            IContextBuilder builderContext = (IContextBuilder)context;
            builderContext.CreateContext(new Context<SampleProfile, string>("Name", s => s.Name));
            context.SetPath("Name");
            builderContext.CreateContext(new Context<string, int>("Length", s=>s.Length));
            context.SetPath(".Length");
            Assert.Equal("Length", context.Current().Name);
        }

        [Fact]
        public void TestNewContextRecognizesNullSubject()
        {
            IErrorMessageHandler handler = new Mock<IErrorMessageHandler>().Object;
            IContext context = new Context<SampleProfile?>(handler);
            var provider = context.GetProvider<SampleProfile>();
            Assert.True(provider!.IsNull(null));
        }

        [Fact]
        public void TestContextWithNullValues()
        {
            IErrorMessageHandler handler = new Mock<IErrorMessageHandler>().Object;
            IContext context = new Context<SampleProfile>(handler);
            ((IContextBuilder)context).CreateContext(new EmptinessAndNullityContext<SampleProfile, int>("NameLength", s => s.Name.Length, [], [int.MinValue, int.MaxValue]));
            context.SetPath("NameLength");
            var provider = context.GetProvider<int>();
            Assert.True(provider!.IsNull(int.MinValue));
        }

        [Fact]
        public void TestContextWithEmptyValues()
        {
            IErrorMessageHandler handler = new Mock<IErrorMessageHandler>().Object;
            IContext context = new Context<SampleProfile>(handler);
            ((IContextBuilder)context).CreateContext(new EmptinessContext<SampleProfile, int>("NameLength", s => s.Name.Length, [int.MinValue, int.MaxValue]));
            context.SetPath("NameLength");
            var provider = context.GetProvider<int>();
            Assert.True(provider!.IsEmpty(int.MinValue));
        }

        [Fact]
        public void TestContextWithComparer()
        {
            IErrorMessageHandler handler = new Mock<IErrorMessageHandler>().Object;
            IContext context = new Context<SampleProfile>(handler, [new SampleProfile()], SampleProfileComparer.Default);
            var current = (IContextState<SampleProfile>)context.Current();
            var provider = current.GetProvider();
            Assert.True(provider!.Comparer.Compare(new SampleProfile() { City = "London" }, new SampleProfile() { City = "NewYork" }) == -1);
        }

        [Fact]
        public void TestApplyRuleOnCompositeContextState()
        {
            var mockHandler = new Mock<IErrorMessageHandler>();
            mockHandler.Setup(e=>e.ExtractTemplateParametersParameters(It.IsAny<ValidationRuleName>(), It.IsAny<string>()))
                .Returns([]);
            IContext context = new Context<SampleProfile>(mockHandler.Object, [new SampleProfile()], SampleProfileComparer.Default);
            var sampleArgument = new SampleProfile() { City = "London" };
            var argument = new ValueRuleArgument<SampleProfile>(ArgumentName.MinimumValue, sampleArgument);
            ((IContextBuilder)context).ApplyRule(ValidationRuleName.None, string.Empty, [argument]);
            var current = (IContextState<SampleProfile>)context.Current();
            var actual = current.GetNamedArgument(ValidationRuleName.None, ArgumentName.MinimumValue, 0);
            Assert.Equal<SampleProfile>(sampleArgument, actual, (s,a)=>s.City == a.City);
        }

        [Fact]
        public void TestApplyRuleOnContextState()
        {
            var sampleArgument = new SampleProfile() { City = "London" };
            var argument = new ValueRuleArgument<string>(ArgumentName.MinimumValue, sampleArgument.City);

            var mockHandler = new Mock<IErrorMessageHandler>();
            mockHandler.Setup(e => e.ExtractTemplateParametersParameters(It.IsAny<ValidationRuleName>(), It.IsAny<string>()))
                .Returns([new PathTemplateParameter("PropertyName", ".")]);
            IContext context = new Context<SampleProfile>(mockHandler.Object, [new SampleProfile()], SampleProfileComparer.Default);
            var contextBuilder = ((IContextBuilder)context);
            contextBuilder.CreateContext(new Context<SampleProfile, string>("Name", s => s.Name));
            context.SetPath(".Name");
            contextBuilder.ApplyRule(ValidationRuleName.None, string.Empty, [argument]);
            var actual = ((IContextState<string>)context.Current()).GetNamedArgument(ValidationRuleName.None, ArgumentName.MinimumValue, 0);
            var actualParameter = ((IContextState<string>)context.Current()).GetTemplateParameter("PropertyName");
            Assert.Equal(sampleArgument.City, actual);
            Assert.Equal("Name", actualParameter);
        }

    }

    public abstract record RuleArgument(ArgumentName Name);
    public record ValueRuleArgument<TTarget>(ArgumentName Name, TTarget Value) : RuleArgument(Name);
    public record PathRuleArgument(ArgumentName Name, string Path) : RuleArgument(Name);
    public record Context<Subject, TTarget>(string Name, Expression<Func<Subject, TTarget>> Transformer);
    public record EmptinessContext<Subject, TTarget>(string Name, Expression<Func<Subject, TTarget>> Transformer, IEnumerable<TTarget> EmptyValues)
        : Context<Subject, TTarget>(Name, Transformer);
    public record EmptinessAndNullityContext<Subject, TTarget>(string Name, Expression<Func<Subject, TTarget>> Transformer,
        IEnumerable<TTarget> EmptyValues, IEnumerable<TTarget> NullValues) : Context<Subject, TTarget>(Name, Transformer);

    public abstract record TemplateParameter(string Name);
    public record ValueTemplateParameter(string Name, object Value) : TemplateParameter(Name);
    public record TargetTemplateParameter(string Name, string Path) : TemplateParameter(Name);
    public record PathTemplateParameter(string Name, string Path) : TemplateParameter(Name);
    public record NameTargetParameter(string Name, string Path) : TemplateParameter(Name);

    public interface IContextStateBuilder<Subject>
    {
        void ApplyRule(ValidationRuleName ruleName, string messageTemplate, IEnumerable<RuleArgument> arguments, int Id = 0);

        void CreateContext<TTarget>(Context<Subject, TTarget> context);
        void CreateContext<TTarget>(Context<Subject, TTarget> context, IContext extender);
        void CreateContext<TTarget>(Context<Subject, TTarget> context, IComparer<TTarget> comparer);

    }

    public interface IContextBuilder
    {
        void ApplyRule(ValidationRuleName ruleName, string messageTemplate, IEnumerable<RuleArgument> arguments, int Id = 0);

        void CreateContext<TParent,TChild>(Context<TParent, TChild> context);
        void CreateContext<TParent,TChild>(Context<TParent, TChild> context, IContext extender);
        void CreateContext<TParent, TChild>(Context<TParent, TChild> context, IComparer<TChild> comparer);
    }
    public interface IContext
    {
        void SetPath(string path);
        IContextComponent Current();
        ITargetProvider<TTarget> GetProvider<TTarget>();
        TTarget? GetNamedArgument<TTarget>(ValidationRuleName ruleName, ArgumentName argumentName, int Id);
        object? GetTemplateParameter(string parameterName);
        TTarget? GetTarget<TTarget>();
    }

    public interface IErrorMessageHandler
    {
        IEnumerable<TemplateParameter> ExtractTemplateParametersParameters(ValidationRuleName ruleName, string template);
        string ParseErrorMessage(ValidationRuleName ruleName);
    }
    public interface IContextComponent
    {
        string Name { get; }
        string Path { get; }
        void SetTarget(object target);
        IContextComponent? Parent { get; }
        void ApplyRule(ValidationRuleName ruleName, string messageTemplate, IEnumerable<RuleArgument> arguments, int Id = 0);
        IContextComponent Find(string path);
        object? GetTemplateParameter(string parameterName);

        Func<string, IContextComponent?> FindFunction();
        Action<ITargetTransformer, object?> SetTargetAction();
        Func<TState?> GetTargetFunction<TState>();
        Func<object?> GetTargetFunction();
    }
    interface IContextState<TTarget> : IContextComponent, IContextStateBuilder<TTarget>
    {
        ITargetProvider<TTarget>? GetProvider();
        TTarget? GetNamedArgument(ValidationRuleName ruleName, ArgumentName argumentName, int Id);
        TTarget? GetTarget();

    }

    abstract class ContextComponentBase : IContextComponent
    {
        private string? _path = null;
        private string _name = string.Empty;
        private IContextComponent? _parent = null;
        private object? _target = null;
        private readonly IErrorMessageHandler _errorMessageHandler;

        public ContextComponentBase(IErrorMessageHandler errorMessageHandler, string name)
        {
            _errorMessageHandler = errorMessageHandler;
            Name = name;
        }
        public string Name
        {
            get => _name;
            protected set => _name = value;
        }
        public string Path
        {
            get
            {
                if (_path == null)
                {
                    var parentPath = (Parent == null) ? string.Empty : Parent.Path;
                    _path = (parentPath == string.Empty) ? Name : $"{Parent.Path}.{Name}";
                }
                return _path;
            }
            protected set { _path = value; }
        }

        public IContextComponent? Parent
        {
            get => _parent;
            protected set => _parent = value;
        }

        public virtual void SetTarget(object? target)
        {
            _target = target;
        }

        protected object? Target => _target;
        
        protected IErrorMessageHandler ErrorMessageHandler => _errorMessageHandler;
        
        public virtual Func<string, IContextComponent?> FindFunction() => (path) => null;
        
        public virtual Action<ITargetTransformer, object?> SetTargetAction() => (ITargetTransformer transformer, object? target) => { };
        
        public virtual Func<TState?> GetTargetFunction<TState>() => () => default;

        public abstract void ApplyRule(ValidationRuleName ruleName, string messageTemplate, IEnumerable<RuleArgument> arguments, int Id = 0);

        public abstract IContextComponent Find(string path);
        public abstract Func<object?> GetTargetFunction();
        public abstract object? GetTemplateParameter(string parameterName);

    }

    class Context<Subject> : IContext, IContextBuilder
    {
        readonly CompositeContextState<Subject> _root;
        private IContextComponent _currentContext;
        private IErrorMessageHandler _errorMessageHandler;

        #region Constructors

        public Context(IErrorMessageHandler errorMessageHandler )
        {
            _errorMessageHandler = errorMessageHandler;
            _root = new CompositeContextState<Subject>(null, _errorMessageHandler, string.Empty);
            _currentContext = _root.Find(string.Empty);
        }

        public Context(IErrorMessageHandler errorMessageHandler, IEnumerable<Subject> emptyValues )
        {
            _errorMessageHandler = errorMessageHandler;
            _root = new CompositeContextState<Subject>(null, _errorMessageHandler, string.Empty, emptyValues);
            _currentContext = _root.Find(string.Empty);
        }

        public Context(IErrorMessageHandler errorMessageHandler, IEnumerable<Subject> emptyValues, IComparer<Subject> comparer )
        {
            _errorMessageHandler = errorMessageHandler;
            _root = new CompositeContextState<Subject>(null, _errorMessageHandler, string.Empty, comparer, emptyValues, []);
            _currentContext = _root.Find(string.Empty);
        }

        public Context(IErrorMessageHandler errorMessageHandler, IEnumerable<Subject> emptyValues, IEnumerable<Subject> nullValues)
        {
            _errorMessageHandler = errorMessageHandler;
            _root = new CompositeContextState<Subject>(null, _errorMessageHandler, string.Empty, emptyValues, nullValues);
            _currentContext = _root.Find(string.Empty);
        }

        public Context(IErrorMessageHandler errorMessageHandler, IComparer<Subject> comparer )
        {
            _errorMessageHandler = errorMessageHandler;
            _root = new CompositeContextState<Subject>(null, _errorMessageHandler, string.Empty, comparer);
            _currentContext = _root.Find(string.Empty);
        }

        public Context(IErrorMessageHandler errorMessageHandler, IEnumerable<Subject> emptyValues, IEnumerable<Subject> nullValues, IComparer<Subject> comparer)
        {
            _errorMessageHandler = errorMessageHandler;
            _root = new CompositeContextState<Subject>(null, _errorMessageHandler, string.Empty, comparer, emptyValues, nullValues);
            _currentContext = _root.Find(string.Empty);
        }

        #endregion

        #region IContext implementation

        public void SetPath(string path)
        {
            _currentContext = _currentContext.Find(path);
        }

        public IContextComponent Current()
        {
            return _currentContext;
        }

        #endregion

        #region IContextBuilder implementation

        public void ApplyRule(ValidationRuleName ruleName, string messageTemplate, IEnumerable<RuleArgument> arguments, int Id = 0)
        {
            _currentContext.ApplyRule(ruleName, messageTemplate, arguments,Id);
        }

        public void CreateContext<TParent, TChild>(Context<TParent, TChild> context)
        {
            if (_currentContext is IContextStateBuilder<TParent>)
            {
                (_currentContext as IContextStateBuilder<TParent>)!.CreateContext(context);
                if(!_currentContext.GetType().IsMVAssignableTo(typeof(CompositeContextState<>)))
                {
                    _currentContext = _currentContext.Parent!;
                }
            }
            else
            {
                throw new ArgumentException($"The type {typeof(TParent).Name} is not the same as the current context state's type.");
            }
        }

        public void CreateContext<TParent, TChild>(Context<TParent, TChild> context, IComparer<TChild> comparer)
        {
            if (_currentContext is IContextStateBuilder<TParent>)
            {
                (_currentContext as IContextStateBuilder<TParent>)!.CreateContext(context, comparer);
                if (_currentContext is IContextState<TParent>)
                {
                    _currentContext = _currentContext.Parent!;
                }
            }
            else
            {
                throw new ArgumentException($"The type {typeof(TParent).Name} is not the same as the current context state's type.");
            }
        }

        public void CreateContext<TParent, TChild>(Context<TParent, TChild> context, IContext extender)
        {
            if (_currentContext is IContextStateBuilder<TParent>)
            {
                (_currentContext as IContextStateBuilder<TParent>)!.CreateContext(context, extender);
                if (_currentContext is IContextState<TParent>)
                {
                    _currentContext = _currentContext.Parent!;
                }
            }
            else
            {
                throw new ArgumentException($"The type {typeof(TParent).Name} is not the same as the current context state's type.");
            }
        }

        public ITargetProvider<TTarget> GetProvider<TTarget>()
        {
            return ((IContextState<TTarget>)_currentContext).GetProvider()!;
        }

        public TTarget? GetNamedArgument<TTarget>(ValidationRuleName ruleName, ArgumentName argumentName, int Id)
        {
            return ((IContextState<TTarget>)_currentContext).GetNamedArgument(ruleName, argumentName, Id);
        }

        public object? GetTemplateParameter(string parameterName)
        {
            return _currentContext.GetTemplateParameter(parameterName);
        }

        public TTarget? GetTarget<TTarget>()
        {
            return ((IContextState<TTarget>)_currentContext).GetTarget();
        }

        #endregion
    }
    class CompositeContextState<Subject> : ContextComponentBase, IContextState<Subject> 
    {
        #region Private Members

        private readonly Dictionary<string, IContextComponent> _children = [];
        private readonly Dictionary<string, ITargetTransformer> _transformers = [];
        private IContextState<Subject> _contextState;
        private Subject? _subject = default;


        private IContextComponent FindInBranches(string path)
        {
            if(path == Path)
            {
                return this;
            }
            var subTreePath = (path.Contains(".") ? path[(Path.Length+1)..path.Length] : path[Path.Length..path.Length]).Split(".");
            if (!_children.ContainsKey(subTreePath[0]))
            {
                throw new ArgumentException($"The context at ('{path}') doesn't exist.");
            }
            var child = _children[subTreePath[0]];
            if (child.GetType().IsMVAssignableTo(typeof(ContextState<>)))
            {
                if (subTreePath.Length > 1)
                {
                    throw new ArgumentException($"The context at ('{path}') doesn't exist.");
                }
                return child;
            }
            return FindFunction()(path)!;
        }
        #endregion

        #region Constructor

        public CompositeContextState(IContextComponent? parent, IErrorMessageHandler errorMessageHandler, string name, IComparer<Subject> comparer, IEnumerable<Subject> emptyValues, IEnumerable<Subject> nullValues)
            :base(errorMessageHandler, name)
        {
            Name = name;
            Parent = parent;
            _contextState = new ContextState<Subject>(this, errorMessageHandler, string.Empty, comparer, emptyValues,
                (!typeof(Subject).IsValueType && nullValues.Count() == 0) ? [default] : nullValues);
        }

        public CompositeContextState(IContextComponent? parent, IErrorMessageHandler errorMessageHandler, string name)
            : this(parent, errorMessageHandler, name, Comparer<Subject>.Default, [], [])
        {

        }

        public CompositeContextState(IContextComponent? parent, IErrorMessageHandler errorMessageHandler, string name, IComparer<Subject> comparer)
            : this(parent, errorMessageHandler, name, comparer, [], [])
        {

        }

        public CompositeContextState(IContextComponent? parent, IErrorMessageHandler errorMessageHandler, string name, IEnumerable<Subject> emptyValues)
            : this(parent, errorMessageHandler, name, Comparer<Subject>.Default, emptyValues, [])
        {

        }

        public CompositeContextState(IContextComponent? parent, IErrorMessageHandler errorMessageHandler, string name, IEnumerable<Subject> emptyValues, IEnumerable<Subject> nullValues)
            : this(parent, errorMessageHandler, name, Comparer<Subject>.Default, emptyValues, nullValues)
        {

        }

        #endregion

        #region IContextBuilder<Subject> implementations

        public void CreateContext<TTarget>(Context<Subject, TTarget> context)
        {
            CreateContext(context, Comparer<TTarget>.Default);
        }

        public void CreateContext<TTarget>(Context<Subject, TTarget> context, IContext extender)
        {
            if (_children.ContainsKey(context.Name))
            {
                throw new ArgumentException($"A context already exists at {_children[context.Name].Path}");
            }
            ITargetTransformer transformer = new TargetTransformer<Subject, TTarget>(context.Transformer);
            extender.SetPath(string.Empty);
            CompositeContextState<TTarget> extenderRoot = (CompositeContextState<TTarget>)extender.Current();
            extenderRoot.Name = context.Name;
            extenderRoot.Parent = this;
            _transformers[context.Name] = transformer;
            _children[context.Name] = extenderRoot;
        }

        public void CreateContext<TTarget>(Context<Subject, TTarget> context, IComparer<TTarget> comparer)
        {
            if (_children.ContainsKey(context.Name))
            {
                throw new ArgumentException($"A context already exists at {_children[context.Name].Path}");
            }
            ITargetTransformer transformer = new TargetTransformer<Subject, TTarget>(context.Transformer);
            ContextState<TTarget> child = ContextState<TTarget>.CreateContextState(this, ErrorMessageHandler, context, comparer);
            _transformers[context.Name] = transformer;
            _children[context.Name] = child;
        }

        #endregion

        #region ContextComponentbase Overides

        public override void ApplyRule(ValidationRuleName ruleName, string messageTemplate, IEnumerable<RuleArgument> arguments, int Id = 0)
        {
            ((IContextStateBuilder<Subject>)_contextState).ApplyRule(ruleName, messageTemplate, arguments, Id);
        }

        public override Func<string, IContextComponent?> FindFunction()
        {
            return Find;
        }

        public override void SetTarget(object? target)
        {
            base.SetTarget(target);
            foreach (string name in _transformers.Keys)
            {
                var transformer = _transformers[name];
                _children[name].SetTargetAction()(transformer, _subject);
            }
        }

        public override IContextComponent Find(string path)
        {
            var parentSubTree = string.Empty == path || path.StartsWith("..") || !path.StartsWith(".");
            if (parentSubTree && Parent != null)
            {
                throw new ArgumentException("Requested location is on containing subtree but this is main tree (Parent is null).");
            }
            if(path.StartsWith(Path))
            {
                return FindInBranches(path);
            }
            if (path == string.Empty || !path.StartsWith(".") || path.StartsWith(".."))
            {
                return Parent!.FindFunction()(path.StartsWith(".") ? path[1..path.Length] : path)!;
            }
            throw new ArgumentException("There is nothing at the requested location");
        }

        public override Func<object?> GetTargetFunction()
        {
            return ()=>GetTarget();
        }

        public override object? GetTemplateParameter(string parameterName)
        {
            return _contextState.GetTemplateParameter(parameterName);
        }

        #endregion

        #region IContextState implementation
        public ITargetProvider<Subject>? GetProvider()
        {
            return _contextState.GetProvider();
        }

        public Subject? GetNamedArgument(ValidationRuleName ruleName, ArgumentName argumentName, int Id)
        {
            return _contextState.GetNamedArgument(ruleName, argumentName, Id);
        }

        public Subject? GetTarget()
        {
            return (Subject?)Target;
        }


        #endregion

        class ContextState<TTarget> : ContextComponentBase, IContextState<TTarget>
        {
            record ArgumentKey(ValidationRuleName RuleName, int Id, ArgumentName ArgumentName);

            #region Members
            readonly Dictionary <ArgumentKey, RuleArgument> _arguments;
            readonly Dictionary<string, TemplateParameter> _parameters;
            readonly ITargetProvider<TTarget> _targetProvider;

            public static ContextState<TTarget> CreateContextState(CompositeContextState<Subject> parent, IErrorMessageHandler errorMessageHandler, Context<Subject, TTarget> context, IComparer<TTarget> comparer)
            {
                if (context is EmptinessAndNullityContext<Subject, TTarget>)
                {
                    var emptinessAndNullityContext = (EmptinessAndNullityContext<Subject, TTarget>)context;
                    return new ContextState<TTarget>(parent, errorMessageHandler, emptinessAndNullityContext.Name, comparer,
                        emptinessAndNullityContext.EmptyValues, emptinessAndNullityContext.NullValues);
                }
                if (context is EmptinessContext<Subject, TTarget>)
                {
                    var emptinessContext = (EmptinessContext<Subject, TTarget>)context;
                    return new ContextState<TTarget>(parent, errorMessageHandler, emptinessContext.Name, comparer, emptinessContext.EmptyValues, []);
                }
                else
                {
                    return new ContextState<TTarget>(parent, errorMessageHandler, context.Name, comparer, [], []);
                }
            }
            #endregion

            #region Constructors
            public ContextState(
                CompositeContextState<Subject> parent,
                IErrorMessageHandler errorMessageHandler, string name, IComparer<TTarget> comparer, 
                IEnumerable<TTarget> emptyValues, IEnumerable<TTarget> nullValues)
                : base(errorMessageHandler, name)
            {
                _arguments = [];
                _parameters = [];
                _targetProvider = new TargetProvider<TTarget>(comparer, emptyValues, nullValues);
                Parent = parent;
            }

            #endregion

            #region IContextState<Subject> implementation

            public TTarget? GetNamedArgument(ValidationRuleName ruleName, ArgumentName argumentName, int Id)
            {
                var key =_arguments.Keys.FirstOrDefault(key => key==new ArgumentKey(ruleName,Id,argumentName));
                if(key == null)
                {
                    throw new ArgumentException($"The requested argument ({ruleName},{argumentName},{Id}) doesn't exist.");
                }
                var argument = _arguments[key];
                if (argument is ValueRuleArgument<TTarget>) 
                {
                    return ((ValueRuleArgument<TTarget>)argument).Value;
                }
                if(argument is PathRuleArgument)
                {
                    var path = ((PathRuleArgument)argument).Path;
                    var componentAtPath = Parent!.FindFunction()(path);
                    return componentAtPath!.GetTargetFunction<TTarget>()();
                }
                return default(TTarget);
            }

            public ITargetProvider<TTarget>? GetProvider()
            {
                return _targetProvider;
            }

            public TTarget? GetTarget()
            {
                return (TTarget?)Target;
            }

            #endregion

            #region IContextBuilder implementation

            public void CreateContext<TSibling>(Context<TTarget, TSibling> context)
            {
                CreateContext(context, Comparer<TSibling>.Default);
            }
            public void CreateContext<TSibling>(Context<TTarget, TSibling> context, IContext extender)
            {
                if ((typeof(Subject) != typeof(TTarget)) || (context.Name == string.Empty))
                {
                    var composite = TransformToComposite();
                    composite.CreateContext(context, extender);
                }
            }

            public void CreateContext<TSibling>(Context<TTarget, TSibling> context, IComparer<TSibling> comparer)
            {
                if ((typeof(Subject) != typeof(TTarget)) || (context.Name == string.Empty))
                {
                    var composite = TransformToComposite();
                    composite.CreateContext(context, comparer);
                }
            }

            private CompositeContextState<TTarget> TransformToComposite()
            {
                var newComposite = new CompositeContextState<TTarget>(Parent, ErrorMessageHandler, Name);
                Name = string.Empty;
                Path = null;
                Parent = newComposite;
                newComposite._contextState = this;
                return newComposite;
            }

            #endregion

            #region IContextComponent overrides
            public override void ApplyRule(ValidationRuleName ruleName, string messageTemplate, IEnumerable<RuleArgument> arguments, int Id = 0)
            {
                foreach (var argument in arguments)
                {
                    var key = new ArgumentKey(ruleName, Id, argument.Name);
                    if (_arguments.ContainsKey(key))
                    {
                        throw new ArgumentException($"The argument of the same key ({ruleName},{Id}, {argument.Name}) has already been applied");
                    }
                    _arguments[key] = argument;
                }
                var defaultMessageParameters = ErrorMessageHandler.ExtractTemplateParametersParameters(ruleName, messageTemplate);
                var union = _parameters.Values.UnionBy(defaultMessageParameters, p => p.Name);
                var newParameters = union.Except(_parameters.Values);
                foreach (var parameter in newParameters)
                {
                    _parameters.Add(parameter.Name, parameter);
                }
            }

            public override Action<ITargetTransformer, object?> SetTargetAction()
            {
                return (transformer, subject) =>
                {
                    var target = ((ITargetTransformer<Subject, TTarget>)transformer).GetTarget((Subject?)subject);
                    SetTarget(target);
                };
            }

            public override Func<TState?> GetTargetFunction<TState>() where TState : default
            {
                if(typeof(TState) != typeof(TTarget))
                {
                    throw new InvalidOperationException($"Expected the argument type ({typeof(TState).Name}) at the path configured for rule applied to the target of type {typeof(TTarget).Name} should be the same.");
                }
                return () => (TState?)(object?)GetTarget();
            }

            public override Func<object?> GetTargetFunction()
            {
                return () => GetTarget();
            }

            public override IContextComponent Find(string path)
            {
                if (path == ".")
                {
                    return this;
                }
                if(path.StartsWith(".."))
                {
                    return Parent!.Find(path[1..path.Length]);
                }
                if (!path.StartsWith("."))
                {
                    return Parent!.Find(path);
                }
                throw new ArgumentException($"Current context path is {Path}, there is no context at {path}.");
            }

            public override object? GetTemplateParameter(string parameterName)
            {
                if (!_parameters.ContainsKey(parameterName))
                {
                    throw new ArgumentException($"The parameter {parameterName} does not exist at {Path}.");
                }
                var parameter = _parameters[parameterName];
                if (parameter is ValueTemplateParameter)
                {
                    return ((ValueTemplateParameter)parameter).Value;
                }
                if (parameter is TargetTemplateParameter)
                {
                    var state = Find(((TargetTemplateParameter)parameter).Path);
                    return state.GetTargetFunction()();
                }
                if (parameter is PathTemplateParameter)
                {
                    var state = Find(((PathTemplateParameter)parameter).Path);
                    return state.Path;
                }
                if (parameter is NameTargetParameter)
                {
                    var state = Find(((NameTargetParameter)parameter).Path);
                    return state.Name;
                }
                throw new ArgumentException($"Invalid configuration of the template parameter '{parameter.Name}' at {Path}.");
            }

            #endregion
        }

    }
}
