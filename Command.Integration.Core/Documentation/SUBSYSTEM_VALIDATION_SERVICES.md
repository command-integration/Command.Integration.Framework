# 📄 Subsystem Specification: Validation Services Subsystem
## 1. Purpose
Validation is an essential aspect of any software system, ensuring that any data entering the 
system from the environment would not corrupt its internal state. As a single entry point for
a module, its façade element must be ensured that the payload of its method is certified to 
be valid both in terms of decision logic for the façade being able to precisely route control 
to operation handlers as well as the consistency and integrity of the module's state.  
Validation is a complex problem that involves business data policies, enterprise data 
architecture, application system wide state and more. This is why the framework takes the 
validation responsibly away from the module. One of the core responsibilities of this 
subsystem is thus orchestration of the validation process. A modules façade completely unaware
of the underlying validation process. This will be achieved by interception of calls to façade,
using its payload as target of previously constructed validation rule and allow the call to go
through only when the payload complies the rule.

---
## 2. Structure
The subsystem consists of a highly cohesive set of modules that are responsible for operations
over their respective designated domains:  

1. **ExceptionalCondition** module defines primitive predicate as a parameterized function of 
of objects called Arguments. Its `bool IsValid(MethodInfo method, object?[] arguments)` method
is used to determine if the payload of a façade method is evaluated to true. It also defines 
Message and NegativeMessage properties that generate error message when the condition (or its 
negation) is evaluated to false. Note that the Negation of the predicate could (in the same
way as the predicate) serve as operand in the Boolean algebraic expression that constitute the 
validation rule.

2. **ValidationClientProtocol** Finite State Machine represents the fluent interface system that
client agents of the validation subsystem use to define the Boolean Expression underlying the 
validation rule on the target payload. The following set of interfaces define the protocol
```
    // The base type of all interfaces in fluent interface system 
	public interface IState
    {
        // Convinience terminal transition usefull FSM without terminal state.
        // ClientAgent can terminate transition sequence at any state
        void End();
    }

    // The start state of the protocol FSM
    public interface IValidation
    : IState
    {
        // The ClientAgent selects the targeted façade method for validation
        ITarget  On(MethodInfo target);
    }

    public interface ITarget
    : IState
    {
        // Select the method parameter to define an ExceptionalCondition on
        ICondition ForParameter(string parameterName);
        
        // Define coherence predicate on all parameters of the method
        ICondition Coherent();
        
        // use precompiled predicate functions
        IExpression ThrowWhen(Type exceptionType, string parameterName, string conditionId);
        IExpression ThrowWhen(string parameterName, string conditionId);
    }
    
    public interface ICondition
    : IState
    {
        ICondition WithArgument(
            Func<object?[],bool> predicate,
            string[] parameterNames);
        ICondition WithArgument(
            Type argumentType, 
            object? argument);
        ICondition WithArgument(
            Type stateType, Type argumentType,
            object state, string stateDelegateName,
            string stateArgumentPath);
        ICondition Not();
        IExpression ThrowWhen(Type openImplementationType, Type exceptionType);
        IExpression ThrowWhen(Type openImplementationType);
    }

    public interface IExpression
    : IState
    {
        IOperator Or();
        IOperator And();
        Func<MethodInfo,object?[],Exception> Build();
    }

    public interface IOperator
    : IState
    {
        ICondition ForParameter(string parameterName);

        IExpression ThrowWhen(Type exceptionType, string conditionId);

        IExpression ThrowWhen(string conditionId);
        
        IExpression ThrowWhen(Type exceptionType, string parameterName, string conditionId);

        IExpression ThrowWhen(string parameterName, string conditionId);

        ICondition Not();
    }

```

3. **EnvironmentContext** module is responsible for orchestration of initialization dedicated 
configuration objects for the logic underlying interception logic. Once all the required 
configuration objects are initialized, It can be requested to produce a pipeline of proxies 
around the requested modular element. Currently the framework supports only the validation 
proxy wrapping the façade of a module. As more features are added, the EnvironmentContext 
module becomes the decision making point for deciding which set of proxies to use to which 
module element. What is the order of the proxies in the pipeline. 

4. **PurposeProxyGenerator** module is responsible for identifying the relevant interceptor 
and creating a proxy to the provided target. It's façade is defined by the interface:
```
   [Flags]
    public enum InterceptionType
    {
        // capturing data entering(call parameters) and exiting(returned) intercepted 
        // object
        DataFlow = 1,
        RequestValidation  = 2,
    }

    public interface IPurposeProxyGenerator
        : IModule
    {
        TInterface Generate<TInterface>(TInterface target, InterceptionType purpose = InterceptionType.DataFlow)
        where TInterface : class;
        object Generate(Type interfaceType, object target, InterceptionType purpose = InterceptionType.DataFlow);
    }

    internal class ValidationInterceptor(IValidationRule validator)
    : IInterceptor
    {
        public void Intercept(IInvocation invocation)
        {
            if(validator.IsValid(invocation.Method, invocation.Arguments))
            {
                invocation.Proceed();
            }
        }
    }

```
The InterceptionType parameter of the façade determines which Interceptors are associated with 
the generated proxy. Currently only the RequestValidation InterceptionType is supported. The 
associated interceptor, `ValidationInterceptor` applies the DI injected `IValidationRule`
to trigger the validation process.

5. **ValidationConfiguration** module is responsible for the initialization of IClientBridge, 
loaded with the validation client protocol, discovery of all ModuleValidationRules 
(Client Agents) defined on IModule (façade) elements across all AppModule assemblies and 
triggering the build of the corresponding validation rules. It completes the initialization 
process with compiled validation rules stored in the ValidationRulesCache

6. **ModuleValidationRule** is a Generic module responsible for defining the Boolean Algebra 
Expressions for the targeted IModule marked modular façade. The FSMInput sequences generated 
by the underlying ClientBridge are feed to the ValidationExpressionEngine to convert them to 
compiled lambda expressions of type `Func<MethodInfo,object?[],Exception>`. Note that this is
exactly the terminal state of the validation client protocol. 

7. **ValidationExpressionEngine/ExceptionBuilder/** module is one of the most mission critical
components of the framework. It represents a typical realization of the service module described
in the documentation of the bridge system. It seamlessly integrates with the bridge by 
subscribing to selected strategic events of the service bridge, coordinating its function with
the sequence of transitions executed in the client protocol state machine. By the time when the 
bridge posts the request for the terminal `Func<MethodInfo,object?[],Exception>` via its 
implementation of the service interface bridge, it has mobilized all the resources needed to 
create a catchable compiled delegate, representing the validation rule for the target method.

8. **ValidationRulesCache** is a simple thread safe dictionary of validation rule delegates 
keyed with the target method. During the initialization stage of the validation process, all 
modular façade methods for which the application has defined a validation rule, are processed
and stored in the validation rules cache. When a client (or any module of the system) request
a module, the client's context posts a request to the resident IEnvironmentContext to obtain 
an implementation of the module's façade. If the module is one of the modules for which a 
validation rule has been defined, the Environment Context wraps the implementation of the 
requested façade with the RequestValidation purpose proxy. If such rule has not been 
define, anywhere across the AppDomain, the requested module façade will be returned 
without any validation wrapping.
When the client invokes a method from the façade the interceptor triggers the resident 
IValidationRule module, which searches the method in the ValidationRulesCache. If a 
validation is found, it invokes the compiled validation rule delegate to produces, in 
case of the payloads non-compliance, an exception with the appropriate error message 
that it dully throws.

```mermaid
classDiagram
    direction TB

    %%Module Interface Definitions
    class IExceptionalCondition~TException~ {
        <<interface>>
        +IsValid(MethodInfo method, object?[] arguments) bool
        +Message string
        +NegativeMessage string
    }

    class IEnvironmentContext {
        <<interface>>
        +GetModule~TModule~() TModule
        +GetModule(Type moduleType) object
    }

    class IEnvironmentConfiguration {
        <<interface>>
        +ConfigureValidation()
    }

    class IPurposeProxyGenerator {
        <<interface>>
        +Generate~TInterface~(TInterface target, InterceptionType purpose) TInterface
        +Generate(Type interfaceType, object target, InterceptionType purpose) object
    }

    class IValidationConfiguration {
        <<interface>>
        +GetConfiguredModules() IEnumerable~Type~ 
    }

    class IModuleValidationRule~TModule~ {
        <<interface>>
        +Create(IValidationEnvironmentContext context) IEnumerable~ValidationConfigurationData~ 
    }

    class IValidationRuleBuilder {
        <<interface>>
        +OnOn(MethodInfo method)
        +OnForParameter(string parameterName)
        +OnWithArgument(Type argumentType, object? argument)
        +OnWithArgument(Type stateType, Type argumentType, object state, string stateDelegateName, string stateArgumentPath)
        +OnWithArgument(Func~object?[]_bool~ predicate, string[] parameterNames)
        +OnAnd()
        +OnNot()
        +OnOr()
        +OnThrowWhen(Type exception, string conditionId)
        +OnThrowWhen(string conditionId)
        +OnThrowWhen(Type openImplementationType, Type exception)
        +OnThrowWhen(Type openImplementationType)
        +OnThrowWhen(Type exception, string parameterName, string conditionId)
        +OnThrowWhen(string parameterName, string conditionId)
    }

    %% Relationships and Structural Layout
    IEnvironmentContext ..>IPurposeProxyGenerator
    IEnvironmentConfiguration ..> IValidationConfiguration
    IValidationConfiguration ..> IModuleValidationRule~TModule~
    IValidationConfiguration ..> IValidationRuleBuilder
    IValidationRuleBuilder ..> IExceptionalCondition~TException~
```
Diagram 1 Subsystem Structure

---

## 3. Principle of Operation
