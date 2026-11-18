# 📄 Subsystem Specification: Validation Services Subsystem
The Validation Subsystem provides a dual-phase, compile-on-initialization policy engine that 
secures module boundaries. Instead of using expensive runtime reflection or procedural code 
inside business logic, it leverages the framework's core Bridge and FSM infrastructure to 
compile declarative fluent policies into high-speed validation delegates during system startup.

Client modules remain entirely agnostic of this perimeter; if no validation rule is configured
for a module façade, the framework bypasses interception entirely, avoiding runtime overhead.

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
validation rule on the target payload. The following set of interfaces define the protocol. Here 
is the Backus-Naur Form (BNF) of the protocol  
::= `<IValidation>`  
`<IValidation>` ::= `On(MethodInfo)` `<ITarget>`  
`<ITarget>` ::= `ForParameter(string)` `<ICondition>` | `Coherent()` `<ICondition>` | `ThrowWhen(Type,string,string)`  `<IExpression>` | `ThrowWhen(string,string)` `<IExpression>`  
`<ICondition>` ::= `WithArgument(Func<object?[],bool>,string[])` `<ICondition>` | `WithArgument(Type,object?)` `<ICondition>` |  `WithArgument(Type,Type,object,string,string)` `<ICondition>` | `Not()` `<ICondition>` | `ThrowWhen(Type,Type)` `<IExpression>` | `ThrowWhen(Type)` `<IExpression>`  
`<IExpression>` ::= `Or()` `<IOperator>` | `And()` `<IOperator>` | `Func<MethodInfo,object?[],Exception> Build()`
`<IOperator>`  ::=  `Not()``<ICondition>` |`ForParameter(string)` `<ICondition>` | `ThrowWhen(Type,string)` `<IExpression>` | `ThrowWhen(string)` `<IExpression>` | `ThrowWhen(Type,string,string)` `<IExpression>` | `ThrowWhen(string,string` `<IEcondition>`


3. **EnvironmentContext** module is responsible for orchestration of initialization dedicated 
configuration objects for the logic underlying interception logic. Once all the required 
configuration objects are initialized, It can be requested to produce a pipeline of proxies 
around the requested modular element. Currently the framework supports only the validation 
proxy wrapping the façade of a module. As more features are added, the EnvironmentContext 
module becomes the decision making point for deciding which set of proxies to use to which 
module element. What is the order of the proxies in the pipeline. 

4. **PurposeProxyGenerator** module is responsible for identifying the relevant interceptor 
and creating a proxy to the provided target. The InterceptionType parameter of the façade 
determines which Interceptors are associated with the generated proxy. Currently only the 
RequestValidation InterceptionType is supported. The associated interceptor, 
`ValidationInterceptor` applies the DI injected `IValidationRule` to trigger the validation
process.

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
### Phase 1: Bootstrapping and Meta-Compilation (System Initialization)
1. **Discovery:** `IEnvironmentConfiguration` kicks off initialization and delegates validation setup to `IValidationConfiguration`.
2. **Scanning:** The configuration engine scans the `AppDomain` for all concrete implementations of `IModuleValidationRule<TModule>`.
3. **Proxy Generation:** For each rule, a dedicated targetless `ClientBridge` generates an initial proxy tracking the targeted module method.
4. **Replay & Emit:** The rule runs its fluent sequence to its terminal token (`Build`), triggering the underlying `ServiceBridge` to play back the recorded transitions and emit events to the boolean expression engine.
5. **Compilation:** The terminal state resolves at the `BuildExceptionTerminal`, which compiles the evaluated expression tree into an optimized execution delegate (`Func<MethodInfo, object?[], Exception>`).
6. **Caching:** The resulting validator is returned through the client bridge and stored in the runtime cache.

### Phase 2: Runtime Interception and Perimeter Evaluation (Application Runtime)
1. **Request:** A client requests a module façade from `IEnvironmentContext`.
2. **Conditional Interception:** 
   * If the façade has rules configured, the environment wraps it in a strategic proxy and returns it to the client. The client has no awareness of the interception.
   * If no rules are configured, the context returns the raw instance resolved by the DI container.
3. **Execution Guard:** Upon method invocation, the proxy hands the frame to `IValidationRule`, which executes the cached delegate against the runtime `object?[]` payload array, throwing an explicit exception if an invariant is violated.

The sequence diagrams one for each phase of the process are provided below:
```mermaid
sequenceDiagram
    autonumber
    actor Client as System Client
    participant EConfiguration as  IEnvironmentConfiguration
    participant VConfiguration as IValidationConfiguration
    participant ModuleRule as IModuleValidationRule
    participant Cache as ValidationRuleCache

    Client->>EConfiguration: ConfigureValidation()
    EConfiguration->>VConfiguration: GetConfiguredModules()
    loop For each defined module validation rule accross the entire system
        VConfiguration->>ModuleRule: Create()
        loop For each target method in the module
            ModuleRule->>Cache: Add(MethodInfo, CompiledValidationRule)
        end
    end
    VConfiguration-->>EConfiguration: IEnumerable~Type~ (ConfiguredModuleTypes)
```
Diagram 2 Compilation Phase Sequence  

---

```mermaid
sequenceDiagram
    autonumber
    actor Client as System Client
    participant Interceptor as ValidationInterceptor
    participant Validator as RequestPayloadValidator
    participant Cache as ValidationRulesCache
    participant Target as Target Handler Node

    Client->>Interceptor: Invoke Facade Method(object?[] Payload)
    Interceptor->>Validator: Validate(MethodInfo, Payload)
    
    activate Validator
    Validator->>Cache: GetRules(MethodSignatureKey)
    Cache-->>Validator: Func~MethodInfo_object?[]_Exception~(Compiled Lambda)
    
    alt invocation of compiled lambda returns exception
        Validator-->>Interceptor: Throw Custom Domain Exception
    end
    deactivate Validator
    
    Interceptor->>Target: Safe Handoff to Clean Execution Cascade
    Target-->>Client: Return Secure Result
```
Diagram 3 Execution Phase Sequence

---


## 🧱 Appendices: Subsystem Component Breakdown

### 1. IValidationConfiguration

• Role: Validation Rules Builder.  
• Responsibility: Defines the client protocol for the validation process, Scans all the 
assemblies in the AppDomain to collect validation rule definitions (Validation Client Agent)
Executes the validation rules to build and cache the compiled validation rule delegates.

---

### 2. ExceptionalConditions (Elementary Predicates)

• Role: Parameterized predicates on the set of method payloads or payload elements.  
• Responsibility: Convert an instance of method payload, or payload element to a proposition
so that ClientAgent would be able to define Boolean algebra expressions in which the operands 
are assertions on the instance of the method payload.

---

### 3. BuildExceptionTerminal (The Service Hook to Validation Bridge)

• Role: Parameterized predicates on the set of method payloads or payload elements.  
• Responsibility: Convert an instance of method payload, or payload element to a proposition
so that ClientAgent would be able to define Boolean algebra expressions in which the operands 
are assertions on the instance of the method payload.

---

### 4. IValidationRuleBuilder (The Boolean Algebra Expression Engine)

• Role: Boolean Expression to Expression Lambda Converter.  
• Responsibility: Listen to the Validation Bridge Events to Parse the incoming Boolean expression,
Build an expression tree to create a lambda expression with the method and its payload as its input
and a nullable exception as its output. Compile the lambda expression to produce the delegate the
BuildExceptionTerminal returns as the targeted terminal object.

---

### 5. ValidationRulesCache 
• Role: Validation Rules Repository
• Responsibility : Retrieve the validation rule delegate that has been defined for the method input

---