# Introduction
In this document, we will provide a technical overview of the Command.Integration.Core project. The overview will cover the architecture, key components,
and their interactions within the project. The goal is to give a clear understanding of how the project is structured and how it functions as a whole.
## Purpose
The purpose of this technical overview is to provide developers and stakeholders with a comprehensive understanding of the Command.Integration.Core 
project. It aims to explain the design decisions, the rationale behind the architecture, and how different components work together to achieve the project
objectives. This document serves as a reference for anyone looking to contribute to or maintain the project.
## Organization of the Document
The document is organized into three sections, each focusing on a specific aspect of the Command.Integration.Core project. The sections include:
1. Overall objectives and goals of the project.
2. Explanation of the key components and their responsibilities and interactions between them.
3. Summary of the benefits and advantages of the design approach.

# Overall Objectives and Goals
The primary objective of the Command.Integration.Framework is to provide a robust and scalable framework for integrating various domain specific 
services. The framework aims to facilitate seamless communication and coordination between different components while each operates within a confined 
domain context, referred to as environment, unaware of the existence of the components it interacts with. The aim is to reduce complexity to the benefit 
of the developer of the client system. The developer, at each stage of the development process will be concerned with how the component at hand will 
interact with its environment. Command.Integration.Framework, playing the role of the environment, collaborates with the target component to produce,
on behalf of the client the desired outcome.  
To achieve the primary objective the framework needs to address the following concerns:  
- ensure reliable and transparently maintained state of the component
- ensure concerns associated with deployment environment never spills over client components. This  means client components are not aware of anything 
that happens in the deployment environment. The only thing that determines the outcome of client's operation are the operation's payload and the state 
of the component.

On the other hand client components are required to
- establish a single point of entry to the operation's of the component
- establish a single point of exit from the component to the outside world (the environment)
- dedicate a single point of change in the state of the component. This point shall not be exposed to the outside world

To distinguish what we have been referring to as client components from any other component we call them modules.
A module, thus is defined as a business solution delivery unit that uses the Command.Integration.Framework to implement
its business functions.

The following major responsibilities are assigned to the framework to fulfil the objective described above
## Manage Modular State
Every non-trivial module has a state that is changed by the operations it performs. The framework is responsible for managing the state of the module
in terms of its persistence, recovery and consistency. The framework is also responsible for providing a mechanism for the module to access its state.
In the course of performing a system wide operation, the framework is responsible for ensuring the states of the modules involved in the operation are
predictable and consistent. This can only be guaranteed only if the system-wide operation is atomic, i.e, the states of the modules are, permanently 
changed only if the operations successfully completes, otherwise the states of the modules are rolled back to their previous state.
## Provide Access to External Functions
Every non-trivial module is dependent on other modules to successfully complete its operations. Such relations between modules is governed through 
contracts that determines the protocol for data and control flow from the client (dependent) to the service (dependency). The framework is responsible
for providing access to an implementation of the interface (not to the physical realization of the dependency).  This allows the framework to isolate the 
call to the operation from the interface. Furthermore it takes control of coordinating different parties to fulfill the protocol that binds the 
dependency to produce the desired outcome. This enables the client module treat a dependency like any other handler in side its boundary.
On the other hand the framework is enabled to perform all of its responsibilities. 
## Track External Call Sequence
Tracking external call sequence represents a path in directional graph containing the dependency relationship between the modules of a system. We shall 
refer to this graph as the execution graph. When a client of the system invokes an operation it triggers a chain of control descent along the
external call sequence.  The framework is responsible for tracking the external call sequence to perform house keeping activities including maintenance
of system wide state.
## Manage Lifecycle of Modules
From the point of view of a module its existence (with the exception of its state) is bound to its capability to perform an operation as part of an 
external call sequence. On the other hand, the resource constraints on the deployment environment requires that no module should stay alive (has 
footprint in the system's memory) unless it is required. This leads to modules being created and destroyed in the course of performing a system wide 
operation. Taking into account to the static nature of the IoC container (DI), the framework is responsible for managing the lifecycle of modules.

For the framework to be able to fulfil its responsibility a module should fulfil the following responsibilities
## Define a Context
The context is a structural element of the module which is responsible for the maintenance of its state. It also is the point at which the framework 
is hooked to the module. This means it also serve as a conduit to the environment for the remaining elements. State management is a complex process 
which require a collaborative effort of several services. The context is just an agent of module handlers and the façade to get access to primary 
operations on state data. The framework incorporates the IContext module that a module context is responsible to define as a dependency and forward
all state operations to this service. All external operations (with the exception of the .NET Framework Runtime) a module needs to invoke should be
hosted by a module (the interface of its façade element). When a module element needs to invoke an external operation it requests the context to 
resolve the interface on which the operation is defined. The context uses another dependency (IEnvironmentContext) to acquire an implementation of
the requested module's façade element. The framework incorporates the IEnvironmentContext module that is used (when the appropriate configuration 
conditions are met) to wrap the requested target module with a pipeline of proxies. This is the primary mechanism for the framework's intervention 
to create the appropriate environment around the module. For now modular handler elements are resolved by the DI service provider, which is another 
dependency of the Context. But this is a temporary configuration. As the framework evolves into the stage of implementing the External Call Sequence
management subsystem handlers will be subject to interception for the framework to build External Call Sequence management operation around them.
## Define a Façade
The Façade is a structural element of the module which serves as a single entry from the outside world to the operations of the module. The façade is
responsible to inspect the payload and current state of the module to determine which handler should handle the requested operation. As mentioned 
above the façade is a primary point of integration with the framework. One concern that needs to be addressed is validation of operation payloads
that have been brought into contact with the module at the façade. Currently the framework incorporate the Command.Integration.Validation subsystem
which is responsible for orchestration of the validation process. In fact the subsystem demonstrates how the framework builds an executive environment
around modules and will be used to demonstrate how the framework is intended to operate.
## Define Handlers
A handler is an element of the module to create a new state and request the context the new state is applied to the module. A handler mainly uses the 
payload of the operation for which it is responsible and the current state of the module as input to produce the new state. When production of the new
state requires it a handler may (fully or partially) delegate the production of the new state to an outsider dependency module. This is the mechanism 
for the emergence of External Call Sequence that may cascade across multiple modules. The framework's responsibility to track a live External Call 
Sequence is at the root of module lifecycle management, system-wide state management, asynchronous execution of operations and more.  

The distribution of responsibilities among the framework and application modules is essential for the framework to meet its primary objective. However
its use-case is not limited by the lack of complete adherence of modules to the stated responsibilities. Client applications can always choose a 
selection of features to benefit from and manually extract those features from the framework. Most of testcases are aimed at isolated features and 
use a similar approach to isolate the targeted feature. 

# Architectural and Design Patterns
We start this section by describing the 
A component should only know what data it needs and how to produce the data it is responsible for. 
This is a significant result because it removes unnecessary coupling between components.
## Stateless Components
This relates to ensuring operational components (responsible for producing a business result) are stateless. 
This allows to conceive  operations as atomic and idempotent. This is a significant result because it allows operational 
components exist for exactly a single purpose.
## Functional Decomposition
Functional decomposition is associated with representation of problems with functions. The objective here is to facilitate 
hierarchical functional decomposition of the desired outcome in the problem space. This in its turn supports articulation of 
a matching  hierarchical structure of operations in the solution space by disassociating, at the earlies design stage, concerns
related to the execution environment infrastructure.
The ultimate desired result is efficient discovery of basic operations and synthesis of the solution hierarchy from bottom up.
This is a significant result as it allows the encapsulation of downstream branches as opaque operational units, 
which we refer to as modules.
## Modular Organization of Operations
The key outcome of functional decomposition is the fact that an operation is conceived as an orchestrated execution of a set of, 
presumably simpler, secondary operations. The secondary operations themselves could be basic (terminal) or composite 
(primary at a lower abstraction level). However, The primary operation is not concerned with this detail. We call this arrangement 
local (at the level of abstraction). The structural localization of solution units (modules) brings into focus the concern of 
organizing units into a global structure. The objective is to define a generalized process for dynamically organizing such units 
into a solution hierarchy, at the level of the problem. This in its turn leads to the  development of a generalized representational
model of the structure, provide a framework  for defining and execution of a process for construction/deconstruction of the global 
solution 
## Extra modular data flow
Non trivial problems rarely generate nicely confined solution hierarchy. In general it involves independently running processes, 
that interact with each other. The nature of this interaction may involve exchange of information and synchronization.
The specific objective here is providing a generalized mechanism for tunneling data from one process to another with the 
potential of using the  mechanism for synchronization of the processes

## Coordination/Integrations Between Functional and Infrastructural Processes
In the course of performing functional decomposition we would have been abstracting away, what, traditionally  are known as, 
non-functional operations. This normally is done by assuming that domain specific data (referred to as entities) are somehow 
become available when an operation is executed, the same holds true in the other direction as well. What is meant by 
coordination/integration with the execution environment is the mechanism for the execution of non-functional operations as part
of the functional operations. The same mechanism defined in the extra-modular  data flow objective would be used to ensure the 
operational detail is addressed.

## Identification
Modular organization of operations, both functional and non-functional, is anchored to the definition of data structures to store 
configuration data guiding the process of construction/deconstruction of a  global solution. The objective of developing a scheme 
for versatile identification of components is to address how components are represented in these data structures. Different 
naming schemes are defined depending on the scope of representation. In the local (to the module) scope, components are 
identified by the interface they implement, in the global scope the component (usually a module) is identified by the signature
used by the compiler to statically identify the component.

# Detailed description of the architecture and design patterns used.
We start by defining key concepts used in the description of the architecture

## Module
Module represents an operational unit (functional or infrastructural) that exists independently by itself. The simplest 
functional module is such that all of its operations are basic. In general functional modules, including the simplest ones, 
require non-functional modules to run inside the execution environment (infrastructure). Most practical modules are composite 
modules. Composite is a module that contains at least one functional operation that requires the existence of another module. 
The concept referred to as composite has specific meaning in this architecture. The relationship between the composite and the 
module responsible for executing the non-basic operation is one of dependency. The composite doesn't exercises any control over 
the dependency module, except requesting the execution of the designated operation. This arrangement of the dependency 
relationship responds to our objective of decoupling components. The problem of how a composite gets hold of its dependency and 
requests to execute the desired operation is one excellent example of abstraction of the execution environment out of the 
functional concerns. We will come back to describe how this particular problem is resolved in later sections of the document.  
The module is structured into three or more types of components. Note that this is an internal structure of a module that is 
invisible to much of the external world. Nothing in the functional operational space should depend on the internal structure 
of the module.

### The façade
The façade is the master component of a module. It is (more precisely the interface it implements) what the external world sees
in a module. It's sole responsibility is to organize  and orchestrate the operational components into producing the desired 
outcome of a request received from the external world.

### Handler
A handler is a worker component of a module. Its purpose, in the most general way, is to transform the state of its context and 
potentially produce change in the state of its the context. It is stateless in the sense that nothing depends on whether or not 
it has previously been called on to perform its operation. The result of its operation only depends on the input (arguments it 
has been provided with) and the state of its context. If the same set of arguments are provided and its context is in the same 
state the outcome of the operation is the same.

### The context
The context represents the state of the module. The state of the context can be changed by the operations (functional or 
non-functional) performed on it. The only thing that changes in the module is the context.  
The context also serves as a resource locator for the module. The façade gets access to the desired handler through the context.
When a module is composite access to a dependency from any component of the module is provided by the context. This makes the 
context a single point of integration with the outside world, including the execution environment.

## Structural Classification of Modules
Based on the variation in their structure we may categorize modules to different classes
1. Trivial Modules are the rarest type of modules.  They have no state, support a single basic operation, they don't require 
any external (including non-functional) operation. They are equivalent to a function. They need only the input arguments to 
compute the returned result. Such modules need only have the façade.

2. Simple Modules are the most common type of modules. A simple module support at least 2 basic operations and has state. 
Simple modules are common because every solution hierarchy has them as leaves. They are simple because they are not composite.
Their structure is the regular Façade-handler-context form. If there is anything complex about them it would be hidden in 
side the facades orchestration logic. Depending on the module's use case, it could behave like a simple finite state machine.
3. Complex Modules are composite. Composite modules require at least one dependency, which raises an integration concern 
that impact the design decision for determining which of the three type of the module is assigned the responsibility to manage 
the dependency.
	- When the dependency is part of a functional decomposition of an operation (for instance: f(x) = x * g(x)) it would be 
	handled by the handler, with the context serving as a resource locator. For all practical purposes the dependency looks like
	another handler, the module handler starts to behave like a controller (a façade). Structurally the module degenerates to a 
	simple module
	- When the dependency doesn't affect the state of the module, and the module serves as a forwarder to the dependency, the 
	façade is best equipped to manage the dependency, with context serving as a resource locator. This also is another case of a 
	composite with simple structure. 
	- When the dependency impacts the state of the module, independently of any single existing handler, a new architectural 
	component is added to the module. The purpose of such a component, which we shall call a wrapper, is to encapsulate the 
	dependency such that it appears a handler to the remaining components in the module. The façade of the module treats the 
	wrapper as any other handler and invokes it to handle the designated operation. The wrapper, uses the context to access 
	the dependency and executes, potentially a sequence of operations on it. It performs the necessary transformation to affect 
	the state of the local context. Since the wrapper is stateless it can only execute a single operation on the dependency. 
	In cases where more operation are required, multiple wrappers are introduced on the same dependency, the orchestration of
	the wrappers (like any other handler) becomes the responsibility of the façade. The significance of such design decisions
	should be driven by management of complexity and semantic confinement of the module.

## Fluent Interface System
Consider a set of interfaces &Phi; which have methods of return type in the interface set.
We define method chain as a sequence of method calls with the following induction:  
	- The head of a chain is a call to a method on any interface from the set,  
	- An element in the chain is a call to a method on the interface returned by the previous element  
	- The last element of  the chain is a call to a method on some interface from the system which returns void or any type
	that is not a member of the fluent interface system.  
We shall call the last call in a method chain terminal call and the type it returns a terminal.  
We define the Fluent Interface Machine as the union of the set of interfaces and the set of all terminals 


Lets consider the relationship between the set of all finite state machines and the  set of all fluent interface systems.
1. Let  &Gamma; be any finite state machine, where &Sigma; is the set of its states, &Iota; is the set of its input 
tokens and &Omicron; is the set of its terminal states. Let &Mu;(&alpha;,&beta;) be the set of all directional links 
in the  graph G&gamma;, i.e., the transitions from state &alpha; to &beta; with label in &Iota;.
2. Construct a fluent interface system &Phi; as
	- {&sigma; &isin; &Phi; |  &forall;&sigma; &isin; (&Sigma; - &Omicron;)}, where &sigma; &isin; &Phi; is an interface 
	from the fluent interface system. Note that terminal state are defined implicitly with methods.
	- for each interface &sigma; &isin; &Phi; define the set of methods &Mu;(&sigma;,&beta;): 
	{&mu; &isin; &Mu;(&sigma;,&beta;) | &Mu;(&sigma;,&beta;) &isin; G&gamma; &and; &sigma; &isin; (&Sigma; - &Omicron;)
	&and; &beta; &isin; &Sigma;}. Note that since &beta; &isin; &Sigma; (states including terminal states) the constructed
	fluent interface system is complete.

We claim that the relationship we constructed above is an equivalence relationship. This means we can construct an injective
function between the cosets of the fluent interface system and the set of finite state machines. Assuming that names of 
methods match the input tokens of the corresponding finite state machine (i.e., we are execluding method overloads in the
definition of the fluent interface system), elements of a coset in the set of all fluent interface systems differ only in the 
number of parameters defined in the methods of interfaces corresponding to an input symbol from the equivalent finite state 
machine.
The restriction imposed on fluent interface system could be dropped by allowing different overloads of a method to match 
different input tokens in the equivalent finite state machine. As a coset can be represented by any of its elements we can 
easily construct the inverse function of the map f: &Gamma; &rarr; &Phi; by mapping a method to the appropriate input 
token of &Gamma;.  

### Interface
We need to re define the interface concept because of its overloaded meaning in the context of the project. In addition to being
a contract between the client and the implementation class, interfaces are subject to a meta programming operations to produce
essential metadata. In the majority of the cases interfaces are used, in the initialization phase of a solution (configuration), 
to capture the intention of the client how to use the interface (or instances of an implementation class) in the execution phase. 
However a significant departure from its standard purpose stems from the role they play in the fluent interface systems described
above. To fulfill the purpose of an interface as a state in finite state machine, it doesn't need to be implemented (at least 
statically).

###  Method
Similar to interfaces methods play a non standard role in this project. Obviously methods are being interprated as transition
in a finite state machine demonstrates that methods could be used in different context than flow of control. In most cases
methods are used in their data flow utility with no (or little) emphasis on  passing control from one object to another. In this
project this will be achieved by using proxies and interceptors.

## Key Architectural Components
### Context
Context is a module that incorporates modular data storage and access functions. Its main purpose is to separate concerns 
associated with the execution environment from domain specific problems assigned to a module. Modular context components create
a thin wrapper around it to implement domain specific language (DSL) to data management language (DML) translation to prevent 
inadvertent scope leak across the abstraction barrier.
It is important to note that this module is designed to manage data access concerns in the Command.Integration framework. The 
framework mostly work with data produced inside its modules. The assumptions and condition about how data is produced, 
transported, communicated and persisted may not be applicable to a general data management concerns. Thus it is not meant
to be usable to the clients of the framework.
The context module consist of the following components:

#### ContextData
ContextData is responsible for in-memory storage of data. It represents a storage unit with an injective function that maps the
the data being stored with a key that serves as a name for the storage unit. Once a data storage is created it provides basic 
basic data management services
```
    public delegate bool TryReadDelegate(object key, out object? data);
    public delegate void RemoveDelegate(out bool isEmpty);

    public interface IContextData
    {
		// To read current state of the store 
        Func<object?> Read { get; }

		// To write data as current state of the store
        Action<object> Write{ get; }

		// To add data to the store, making the new data as current state
		// while keeping the last state in memory
        Action<object> Add { get; }

		// To iterate through all data added to store
        Func<Func<object,bool>, IEnumerable<object>> GetAll { get; }

		//	To fetch any state by its identifier and make it current
        TryReadDelegate TryRead { get; }

		// To remove the current state from memory, make the last one current
		// indicates if the remove operation empties the store - its controller
		// would be expected to clear the whole store out of memory
        RemoveDelegate Remove {  get; }

		// The injective map between data and its identifier key
        Func<object, object> GetKey { get; }
    }

```
Once a storage unit is created one can read and write data to it.
One can also use an Add operation to store data to the storage unit. Instead of discarding the  previously stored data (as it
for does for the Write operation) it keeps track of it. A ContextData object also implements the IStateComponentInfrastructure
to allow execution environment infrastructure modules to access its state, independently of functional modules.

```
    public interface IStateComponentInfrastructure
    {
        // Allows execution environment to lock the state container during long running I/O operations
        void EnterLock();
        void ExitLock();

        // Allows the persistence layer to grab a point-in-time state without type-erasure issues
        IEnumerable<object?> FreezeSnapshot();

        // Direct memory eviction management
        bool IsEmpty { get; }
        void ClearMemory();
    }

```
The context module consists of two more components responsible for abstraction levels to present data in a form functional 
module components (via their context component) operate as state variable of the module.

#### Context
Context provides the necessary DSL view of the underlying context data. 

```
    public interface IContext
    {
        void Store<TKey, TData>(
            Func<TData, TKey> identifier,
            TData data)
        where TKey: notnull;
        TData? Read<TKey, TData>(TKey key)
        where TKey : notnull;

        bool Write<TKey, TData>(TData data)
        where TKey : notnull;

        void Add<TData>(TData data);
        TData? Current<TData>();
        IEnumerable<TData> GetAll<TKey, TData>()
        where TKey : notnull;
        IEnumerable<TData> GetAll<TKey, TData>(
            Func<TData, bool> predicate)
        where TKey : notnull;

        bool HasStorage<TData>();

        IStoredSettings<TDataKey> GetStoredSettings<TDataKey>()
            where TDataKey: notnull;
        void RemoveStorage<TDataKey, TData>();
        bool TryRemove<TDataKey, TData>(TDataKey key, Func<TData, bool> predicate)
            where TDataKey : notnull;
    }

```
Context also serves as an integration point between the execution environment's data infrastructure functional modules. It is
the dependency injected to functional modules context component. The modular context then provides access to basic state 
variables to handler (wrapper) components. For more structured state is provided the StoredSettings view.

#### StoredSettings
StoredSettings a higher level abstraction defined on top of Context. It organizes state into entity like structure, where 
properties are represented by structural units called settings. 
The core of this abstraction is pivoted on the representation of a storage unit (that defines a ContextData) by:
``` KeyValuePair<TKey,Tuple<TParameter,TSetting>> ```
StoredSettings define the function f:KeyValuePair<TKey,Tuple<TParameter,TSetting>> -> (TKey,TParameter) as injection required 
to create a storage unit. Each unique value of (TKey,TParameter) defines an item in the storage unit.
The values of TParameter represent the name of the setting, and TSetting its value. StoredSettings also insures that there is
An injection between TParameter and  TSetting. Now we can formally define an entity as follows:
1. With in the context of a module, we call an entity the value (or instance) of the type TKey. Since the pair 
2. Define an instance of the Tuple<TParameters,TSetting> to be a property of an entity
3. Select the values of TParameter from a subset of the same power as number of properties the target entity.
4. Assume that when any instance of KeyValuePair<TKey,Tuple<TParameter,TSetting>> pair is set StoredSettings automatically 
populates the underlying storage with the  set of items:
    { KeyValuePair.Create(key, new Tuple(pi,default)) | pi &isin; {p1, .. pn}} where p1,..,pn are the values of TParameter
    selected in list item 3 above.
On the basis of the above definitions and assumptions we can claim that
each entity is stored in its  own dedicated storage unit

```
    public interface IStoredSettings<TDataKey>
        where TDataKey : notnull
    {
        // Create a  new instance of an entity
        void CreateSetting<TParameter, TSetting>(
            IContext context, 
            TDataKey data, 
            TParameter parameter, 
            TSetting setting);

        //  Add a property to  an entity
        //  Create it if entity doesn't exist
        //  Overwrite if a property already exists
        void Add<TParameter, TSetting>(
            IContext context, 
            TDataKey key, 
            TParameter parameter, 
            TSetting setting);

        //  Get the value of a property
        TSetting? GetSetting<TParameter, TSetting>(
            IContext context, 
            TDataKey data, 
            TParameter parameter);

        //  Get all entities defined by TDataKey and their properties
        IEnumerable<KeyValuePair<TParameter, TSetting>> GetAllSettings<TParameter, 
            TSetting>(IContext context);

        //  Get all properties of entities selected by  the predicate
        IEnumerable<KeyValuePair<TParameter, TSetting>> GetAllSettings<TParameter, TSetting>(
            IContext context, Func<TDataKey, bool> predicate);
        
        //  Remove all entities defined by TDataKey from  memory
        void Remove<TParameter, TSetting>(IContext context);

        //  Remove a single property from memory
        void Remove<TParameter, TSetting>(IContext context, TDataKey key,
            TParameter parameter, TSetting setting);
    }

```
### NameService 
NameService is the module responsible for creating names 3 key elements of the architecture.
Since the framework is targets types, methods and association between them, as input to the majority of  its operations it is
essential to device a scheme for uniquely identify their instances. On the other hand these objects are also targets of the 
compiler's operations. It is natural to reuse the same scheme for their identification. Practically all the modules of the 
framework use NameService as an authority for creating a fixed name for these objects. NameService uses an object's 'signature'
(for instance, AssemblyQualifiedName for Type) as raw identifier and construct a cryptographic hash suffix.  
The NameService module consists of a facade (INameService), a  context (INameServiceContext) ana 2 handlers

```
    public interface INameService
    {
        string CreateName(Type type);
        string CreateName(MethodCallExpression methodCall);
        string CreateName(MethodInfo method);
    }

    public interface INameStoreContext
    {
        ITypeNameCreator GetTypeNameCreator();
        IMethodCallNameCreator GetMethodCallNameCreator();
    }

    public interface ITypeNameCreator
    {
        string CreateTypeName(INameStoreContext context, Type type);
        string CreateMethodCallCaptureName(INameStoreContext context, MethodInfo method);
    }

    public interface IMethodCallNameCreator
    {
        string CreateMethodCallName(INameStoreContext context, MethodCallExpression methodCall);
    }

```
### DataStoreService
The DataStoreService module is responsible for dynamically generating records used for capturing argument list of method call.
The list of arguments used to call a method is referred to as method call payload (or simply payload).  
The general use-case is associated with interception of a method call with the purpose of recording the payload. The module 
maintains a dynamic assembly to which it emits record types used to capture payload. A record is adequate to
store payload, if it has the same set of property types as parameter types in the MethodInfo associated with the payload. The 
names and positions of parameters is irrelevant. The module is designed to incorporate these details associated metadata 
associated with the map. The map itself is a compiled expression lambda with type erasure.

Other related services include DataChannel. Although DataSoreService supports a general purpose data channel, the feature
we are exploring in this document is associated with method call interception and payload capturing.  
A data channel is essentially a FIFO data structure. It is complemented with a DataSource adaptor at its input end and a 
DataConsumer at its output end.

```
    // Payload to dynamic record mapping metadata
    public record MethodToDataFactoryMapping(
        // creates mapped dynamic record from payload  
        Func<object?[], object> DataFactory,

        // presentation of dynamic record as named and positioned payload
        Func<object, object?[]> DataPresenter,
        string[] TargetParameterNames,

        // the dynamic record type
        Type TargetDataType
    );

    // Module facade
    public interface IDataStoreService
    {
        // Interceptors call to capture payload
        void CaptureMethodCall(
            MethodInfo method,
            object?[] methodParameterValues);

        // Interceptors call to capture return data
        void CaptureMethodReturn(MethodInfo method, object? returnData);

        // Get the channel containing captured payload
        IDataChannel? GetChannel(MethodInfo method);

        // Get the channel dedicated to data of TData type
        IDataChannel<TData>? GetChannel<TData>();

        // Create a dynamic-record-payload mapping to be used for capturing payload 
        MethodToDataFactoryMapping ConfigureMethodCall(MethodInfo method);
    }

    // Module context
    public interface IDataStoreContext
    {
        IDataChannel GetDataChannel(Type type);

        bool GetDataType(MethodInfo method, out Type? dataType);
        
        IMethodDataTypeGenerator GetDataTypeGenerator();
        
        IDataTypeFactoryFinder GetDataTypeFactoryFinder();
        
        bool HasMap(MethodInfo method, out MethodToDataFactoryMapping? dataFactoryMapping);
        
        INameService GetNameService();
        
        void Store(string dataTypeName, MethodToDataFactoryMapping typeFactoryMap);
        
        ModuleBuilder GetModuleBuilder();
        
        void Store(Type dataType);
        
        IEnumerable<Type> GetDataTypes(Func<int, bool> value);
    }

    //  Handler - finds (if it exist) a dynamic record adequate to capture payload 
    //  and creates a mapping metadata 
    public interface IDataTypeFactoryFinder
    {
        bool FindDataTypeFactory(IDataStoreContext context, MethodInfo source, out MethodToDataFactoryMapping? dataFactoryMapping);
    }

    //  Handler - when adequate record is not found, generate (and emit) a new dynamic record type.
    //  the returned metadata is based on identity permutation providing a uniform interface to the resulting dynamic record
    public interface IMethodDataTypeGenerator
    {
        MethodToDataFactoryMapping GenerateMap(IDataStoreContext context, MethodInfo method);
    }

```
### ProxyServices
ProxyServices are one of the key services the framework deploys to realize the functional decomposition, and 
coordination/integration objectives. It provides a clean and transparent separation of functional/non-functional abstraction
boundary in aspect-oriented-programming fashion. The principle of operation proxy services is grounded on 2 operational
concepts:
    - interception of method call to analyze what method is called, its payload and returned result to inform the component 
    behind the interception how to fulfill its objective
    - purpose of interception to assign the appropriate component the interceptor relays method call data to.
Defining and injecting the appropriate interceptor coupled with the desired non-functional component is a separate concern, 
outside the scope of Command.Integration.Core. However a general purpose, basic monitoring (more like a demonstration of
how to use the service) is provided.

```
    public interface IPurposeProxyGenerator
    {
        // client acquires an implementation of the target (using DI) and requests a proxy for the desired 
        // non-functional operation. The DataFlow monitoring purpose, is supported by the IServiceInterceptor and
        // the IDataService component for the monitoring purpose as  described above
        TInterface Generate<TInterface>(TInterface target, InterceptionType purpose = InterceptionType.DataFlow)
        where TInterface : class;
    }

    public interface IPurposeProxyGeneratorContext
    {
        IProxyGenerationHandler GetProxyGenerationHandler();
        ProxyGenerator GetProxyGenerator();
        IInterceptor[] GetPurposeInterceptors(InterceptionType purpose);
    }

    public interface IProxyGenerationHandler
    {
        TInterface Generate<TInterface>(IPurposeProxyGeneratorContext context, 
            TInterface target, InterceptionType purpose) where TInterface : class;
    }

    // The underlying castle dynamic proxy generator uses the following configuration 
    // classes to make sure the involved interceptors are confined to methods of targeted 
    // interface
    internal class InterfaceMethodHook
        : IProxyGenerationHook
    {
        private readonly Type _interfaceType;
        public InterfaceMethodHook(Type interfaceType)
        {
            _interfaceType = interfaceType;
        }

        public void MethodsInspected()
        {
        }

        public void NonProxyableMemberNotification(Type type, MemberInfo memberInfo)
        {
        }

        public bool ShouldInterceptMethod(Type type, MethodInfo methodInfo)
        {
            return methodInfo.DeclaringType == _interfaceType;
        }
    }

    internal class PurposeInterceptorSelector
        : IInterceptorSelector
    {
        private readonly IInterceptor[] _purposeInterceptors;
        private readonly Type _interfaceType;

        public PurposeInterceptorSelector(Type interfaceType, IInterceptor[] interceptors)
        {
            _interfaceType = interfaceType;
            _purposeInterceptors = interceptors;
        }
        public IInterceptor[]? SelectInterceptors(Type type, MethodInfo method, IInterceptor[] interceptors)
        {
            // Strict boundary: Only intercept methods explicitly defined on targeted interface
            if(method.DeclaringType != _interfaceType)
            {
                return Array.Empty<IInterceptor>();
            }

            // Filter out and return only the interceptors requested
            return interceptors.Where(interceptor =>
            {
                _purposeInterceptors.Contains(interceptor);
            }).ToArray();
        }
    }
```
### Builder
Builder represents a realization of a configurator pattern useful when a component has a significant initialization
operation. The initialization operation, naturally, represents setting the component to its initial state. It involves
two distinct steps. 
- determining what exactly is the desired initial state
- putting the component into the initial state.
These steps are associated with separate concerns in that the initial state determination is a configuration concern which,
most likely, at the client execution environment. While putting the component into the initial state is confined with in the
module the component is defined.  
The problem we want to address is the case when the desired initial state concerns the runtime instance of the component. the
general case of type configuration (the initial state is being shared by every instance) could be addressed by the DI provided
factory method. The pattern involves 3 structural elements
1. The configurable component, required to implement IConfigurable interface, responsible to initialize itself to the initial 
state provided in the ConfigurationSetting.
```
    public abstract record ConfigurationSetting();

    public interface IConfigurable
    {
        void Configure(ConfigurationSetting settings);
    }
```
2. The configurator component, responsible to create the appropriate ConfigurationSetting data and call the Configure method
of the designated configurable instance
```
    public interface IConfigurator<in TProduct>
    where TProduct : class, IConfigurable
    {
        void Configure(TProduct product);
    }
```
3. The Builder component, responsible for instantiate the specific subtype of IConfigurable (with all required dependencies
injected) and pass the instance to the designated configurator
```
    public interface IBuilder
    {
        TProduct Build<TIProduct, TProduct>()
        where TProduct : class, TIProduct,IConfigurable;
    }

    // Note that this is the sole implementation of IBuilder
    internal class ProductBuilder(IServiceProvider serviceProvider)
        : IBuilder
    {

        // TIProduct is the specific (operational) interface of the product
        // TProduct is an implementation class
        public TProduct Build<TIProduct, TProduct>()
            where TProduct : class, TIProduct,IConfigurable
        {
            // 1. Instantiate the completely blank concrete instance
            TProduct blankProduct = ActivatorUtilities.CreateInstance<TProduct>(serviceProvider);

            // 2. Ask DI directly for the configurator tied to this concrete product type
            var configurator = serviceProvider.GetService<IConfigurator<TProduct>>();

            // 3. If a configurator is registered in infrastructure, run it
            configurator?.Configure(blankProduct);

            return blankProduct;
        }
    }

```

### MappingService
MappingService is concerned with sourcing parameters of a delegate and its execution. A particular target of the service
is when the delegate being sourced involves configuration of a callback. Specifically, the callback is desired to be intercepted
by a virtual event sink serving as a gateway to a loosely connected event based message routing system. By loosely connected
we mean, the situation in which the event publishing component being intermittently available,  while its lifecycle is being 
managed, in terms of its callback configuration delegate being externally sourced and executed during its initialization process,
without the underlying message routing system being aware or affected.

Essentially, the mapping service represents a preconfigured execution machine which takes the configuration delegate and a set of
parameter sources and produces a set of compiled functions that the service uses to produce the actual delegate invocation 
arguments when the service is called to execute the configuration delegate.

While the mapping service could be deployed on its own to conduct its own use-cases, its greatest value, in connection to the
framework, is its collaboration with other related services in the implementation of the Bridge service we shall discuss shortly.

Its structural organization follows the modular architectural pattern we have been following throughout the framework.

```
    // The façade of the module
    public interface IDelegateExecutor<TDelegate>
    where TDelegate : Delegate
    {
        // configuration delegate selection step
        IDelegateExecutor<TDelegate> Select<TInterface>(Expression<Func<TInterface, TDelegate>> selector)
        where TInterface : class;

        // mapping ordinary (non-callback) arguments to their source.
        IDelegateExecutor<TDelegate> Map<TArgument, TSource>(
           string targetArgumentName,
           Expression<Func<TSource, TArgument>> mapper);

        // mapping callback argument, no event based message routing system involved
        IDelegateExecutor<TDelegate> Map<TDelegateParameter, TSource, TSourceParameter>(
            string targetArgumentName, Expression<Func<TSource, Action<TSourceParameter>>> mapper)
            where TSource : class, IDelegateSource<TDelegateParameter, TSourceParameter>;

        // mapping to  event sink as a gateway to loosely connected event base message routing system
        IDelegateExecutor<TDelegate> Map<TTargetDelegate>(
            string targetArgumentName, 
            IEventSinkSource<TTargetDelegate> sink)
            where TTargetDelegate : Delegate;

        // executing Action configuration delegate
        void Execute<TInterface>(TInterface instance, params (string argumentName, Type argumentType, object source)[] arguments);

        // executing Func confgiruation delegate
        object? Create<TInterface>(TInterface instance, params (string argumentName, Type argumentType, object source)[] arguments);
    }
```
MappingFactoryContext in its module state management role

```
    public interface IMappingFactoryContext
    {
        void AddMappingFunction(Type sourceType, string argumentTypeName, Func<object, object> mappingFunction);

        IMappingArgumentFactory GetMappingArgumentFactory();

        Func<object, object>? GetMappingFunction(Type sourceType, string argumentTypeName);

        INameService GetNameService();

        IDelegateSelectionHandler GetDelegateSelectionHandler();
        
        ISourceValueExtractorVisitor GetSourceValueExtractorVisitor();
        
        void AddMethod(Type type, string delegateName, MethodInfo method);
        
        MethodInfo? GetMethod(Type type, string delegateName);
        
        Delegate? GetDelegate(Type type, string delegateName);
        
        IDelegateInvocationHandler GetDelegateInvocationHandler();
        
        void AddDelegate(Type type, string delegateName, Delegate @delegate);
        
        ISourceDelegateExtractor GetSourceDelegateExtractor();
        
        ISinkDelegateExtractor GetSinkDelegateExtractor();
        
        void ClearAllSettings();
    }
```
A number of handlers responsible to a multitude of operations. Some handlers support multiple operations to reduce the number
of handlers further evolution of the framework may lead (especially when asynchronous operations are defined) some of these
handlers may be broken down to individual operations.

```
    public interface IDelegateSelectionHandler
    {
        void ExtractMethodInfo<TInterface, TDelegate>(
            IMappingFactoryContext context,
            Expression<Func<TInterface, TDelegate>> selector) 
            where TInterface : class
            where TDelegate : Delegate;
    }

    public interface IMappingArgumentFactory
    {
        Func<object, object> CreateMap(
            IMappingFactoryContext context,
            ParameterExpression sourceParameter, Expression sourceBody);
        Func<object, object> CreateMap<TDelegateParameter, TSource, TSourceParameter>
            (IMappingFactoryContext context,
            ParameterExpression sourceParameter, Expression sourceBody)
            where TSource : class, IDelegateSource<TDelegateParameter, TSourceParameter>;
        Func<object, object> CreateDelegateMap<TTargetDelegate>(
            IMappingFactoryContext context, 
            IEventSinkSource<TTargetDelegate> sink)
            where TTargetDelegate : Delegate;
    }

    public interface IDelegateInvocationHandler
    {
        object? Create<TTarget,TDelegate>(IMappingFactoryContext context, 
            TTarget target,
            params (string argumentName, Type argumentType, object source)[] arguments)
            where TDelegate : Delegate;
        void Execute<TTarget, TDelegate>(IMappingFactoryContext context,
            TTarget target,
            params (string argumentName, Type argumentType, object source)[] arguments)
            where TDelegate : Delegate;
    }

```
A set of expression tree operation to produce lambda expressions and compiled delegate execution argument factories
used in the execution handlers

```
    public interface ISourceValueExtractorVisitor
    {
        Func<object,object> FindSourceValueFactoryBody(
            Type sourceType, 
            Expression sourceMapBody);
    }
    
    public interface ISourceDelegateExtractor
    {
        Func<object, object> CreateSourceDelegateFactory<
            TDelegateParameter, TSource, TSourceParameter>(
                Expression sourceMapBody)
            where TSource : class, IDelegateSource<TDelegateParameter, TSourceParameter>;
    }
    
    public interface ISinkDelegateExtractor
    {
        TTargetDelegate CreateSinkDelegateFactory<TTargetDelegate>(Type eventType)
        where TTargetDelegate : Delegate;
    }

```
An interface that every callback source is expected to implement

```
    public interface IDelegateSource<TDelegateParameter, TSourceParameter>
    {
        TSourceParameter Convert(TDelegateParameter delegateParameter);
        void Handle(TSourceParameter methodCall);
    }
```
The key architectural components presented above are designed to address their own characteristic concerns. While they have been 
focused in the expertise of their respective domains, they all share a common architectural principle, strategic approach and
a particular view point of how a software engineering problem should be resolved. It is important to note that as a result of 
these common characteristics their usage would also be constrained depending on how divergent is the strategic approach and view
of what are the engineering problems and how should they are resolved. To restate the fundamental strategic  positions
- Functional decomposition of the problem
- Modular organization of the solution
- Local/modular state management
- Separation of functional (domain) and non-functional (execution environment) concerns  

With in the above constraints each of these components can be used by client systems to execute their use cases.

The most important purpose of these components is, however, their utility to the workings of the Infrastructure Bridge we would 
present in the next few sections of this document.

## The Bridge
The infrastructure bridge (which, for brevity,  will be referred to as bridge) is architectural component that translates 
semantic intents, events and state mutations of the core domain into the configuration schemas and execution loops of a
third party infrastructure frameworks, ensuring that the domain model remains completely ignorant of the underlying framework's
APIs.
The goals we aspire to achieve by the construction of the bridge are:
1. To lay a solid architectural foundation, as all the components designed in the Command.Integration.Core do, to the benefit 
of upcoming specialized projects in terms of being able to define and implement interdependent (exchange data, events, 
synchronized) domain specific processes.
2. Seamlessly and transparently coordinate/integrate with infrastructural processes and third party APIs supporting these 
infrastructural processes
3. Define a logical framework (and standardized approach) for dealing with the problems of integration with the core principle
of separation  of domain/execution-environment concerns.

### Definitions and Assumptions

#### Client
Client is any software component that uses Command.Integration.Core to execute an operation, functional or non-functional. We 
assume that it recognizes and incorporates the desired operation as its dependency (in the manner described in the definition
of a module presented above). We call this an integration problem. We assume that the client is capable of describing it's 
intension of how it utilize the dependency at certain level of its solution hierarchy. The client does this by decisions it
makes how to organize the solution hierarchy. This in fact is the first instance in which the dependency (and the operation
it is capable of performing) emerges as part of the solution. On the other hand, the context would be aware of the dependency
in terms of the dependency (or the wrapper which controls its execution) being injected into the DI. The composite operation 
that calls a method of the dependency and applies the outcome to the state of the module completes the chain of events 
describing the intention of the client utilizing the dependency. Note that wrapper components are introduced, when they are
warranted, to coordinate a more complex interaction pattern. In such cases the description of intention would be built into
them.

#### Service
At its core service represents a software component that is capable of executing an operation with completely predetermined 
outcome. It is bound by a strict protocol, which we refer to as use-case, that governs its operation and the resulting outcome.
As always exceptional conditions that renders the client incapable of following the interaction protocol (the use-case), and 
recovery strategic are concerns related to the execution environment and its infrastructure, falls out of the scope of this
discussion. We assume that the service, with the exception of its use-case, it lacks any awareness of if any particular client
is using it, how it is being integrated with the client    

#### Client Service Gap
The gap between the client's desire to execute an operation and obtain the expected outcome and the services capability to 
perform the operation is essentially the space in which the bridge operates. 

#### Bridge
A bridge is a software component that service the purpose of realizing the interaction between the client and the service, 
such that neither the client, nor the service are aware of the fact that the operation is being performed outside their
semantic boundary. This ensures that the domain specific concerns of the client remains separated even when the execution
of an operation, under the hood, crosses the boundaries of the domain.
To achieve this the provided implementation of a bridge is composed of three distinct parts:
- The client bridge
- The service bridge
- The callback coordinator

#### The client bridge
The primary purpose of the client bridge is to serve as a wrapper to the services operation in a module of the client.
The client defines the interaction with the service as fluent interface system representing its expectation of what the service
operation is and how it should be invoked. 

```
	// clients definition of sending a message to a customer and acknowledgement of receipt
	public interface IMessage 
	{
		IMessage AddReceipient(string customerName);
		bool Send(string message)
	}

	// how a handler uses to call the message service
	internal class NotificationHandler : INotificationHandler
	{
		void Notify(INotificationContext context, int purchaseOrder)
		{
			...
			var messageService = context.GetMessageService();
			var acknowledged = messageService.Start<IMessage>
				.AddReceipient(customerName)
				.Send();
			...
		}
	}
```

The client bridge implements the client's interaction protocol (the interfaces in the fluent interface system) with target-less
proxies. When an element of the host module (the façade or handlers) initiates a chain of method calls, it records the chain as
sequence of state transitions on the FSM backing up the client's fluent interface system. Upon detection of a terminal state it 
dispatches the recorded sequence to the associated service bridge. Notice how the client modules are completely confined to 
operate with in the client's domain model and expected interaction protocol.  
It is up to the client's execution environment to make sure some message service is deployed to implement
the expected operation.

The client bridge is defined with the following set of interfaces

```
    // a marker that an iterface enherits to be recognized as part of a fluent interface system
    public interface IState
    {
        // a general purpose terminal state (void) which allows a client to construct a finite method call chain when
        // the fluent interface system has no terminal state of its own 
        void End();
    }

    // Note that an implementation of IClientBridge is a configurable object, subject to initialization the configurator
    // makes sure the client bridge is configured  with the complete fluent interface system defined by the client
    public interface IClientBridge
    {
        // starts a new method call chain that runs upto a terminal condition
        TStartState Start<TStartState>()
            where TStartState: class, IState;

        // an interceptor calls the client bridge, when the client calls a method on the target-less proxy
        // whether the method is terminal or not is determined by the return type of the call.
        // if the method is non-terminal the appropriate target-less proxy is generated and returned to the client to
        // the method call chain
        object? CaptureTransition(MethodInfo method, object?[] arguments);

        // a void terminal method call is captured. The client bridge complets its input sequence. It dispatches the sequence
        // to the associated service bridge
        void CaptureTerminalTransition(MethodInfo method, object?[] arguments);
    }

    public interface IClientBridgeContext
    {
        ClientBridgeInterceptor GetBridgeInterceptor();
        
        ICommandClock GetCommandClock();
        
        IDataStoreService GetDataStoreService();
        
        IServiceBridge GetServiceBridge();
        
        IInputSequenceHandler GetInputSequenceHandler();
        
        INameService GetNameService();
        
        INonTerminalProxyHandler GetNonTerminalProxyHandler();
        
        ProxyGenerator GetProxyGenerator();
        
        IStartInputSequenceHandler GetStartInputSequenceHandler();
        
        ITerminalInputHandler GetTerminalInputHandler();
    }

    public interface IInputSequenceHandler
    {
        // creates a record of the transition sequence
        void HandleInput(
            IClientBridgeContext context,
            string stateName,
            string transitionName,
            MethodInfo method, object?[] arguments);

        // returns true if that the maximum allowed sequence length is attained
        bool IsLastInput(IClientBridgeContext context, int maximumSequenceLength);
    }

    public interface INonTerminalProxyHandler
    {
        object Generate(IClientBridgeContext context, Type returnType, IInterceptor interceptor);
    }

    public interface IStartInputSequenceHandler
    {
        TStart Start<TStart>(IClientBridgeContext context, IInterceptor interceptor)
        where TStart: class, IState;
    }

    public interface ITerminalInputHandler
    {
        object Handle(IClientBridgeContext context, MethodInfo method, object?[] arguments);
    }

```

#### The Service Bridge
The Service Bridge's primary responsibility is to execute an operation in accordance to the associated protocol (the use-case) 
of the service. This involves:
	- Setting up an event driven request builder which would be executed on the service, where the request builder maps to a 
	use-case scenario for the execution the desired,
	- Hooking up event handlers to the client side FSM to capture essential transitions and associated payload. The event handlers
	may apply intermediate data transformation and trigger appropriate request builder operation
	- The bridge executes the recorded sequence of transition against a state machine configured to run the client's interaction
	protocol. This, as expected, triggers the request building machinery to prepare a request, compliant to the use-case scenario
	of the service to execute the desired operation. When the recorded sequence completes execution, the request is executed and
	return the result. 
The request builder and associated event handlers operate in the domain of the service and serve as an active bridge to the 
service. Every service integrated to the framework is accompanied with its own active bridge and configured into the runtime 
environment. Just like the client, it is an external software component to Command.Integration.Core framework.
The FSM engine and the replay engine of the recorded sequence of transitions are constituents of what we referred to as the 
Service Bridge in this documentation. While the Client Bridge is implemented in the Command.Integration.Core assembly, due to the
stateless FSM engine, the Service bridge  is implemented in the Command.Integration.Workflow assembly.

The following interfaces define the Service Bridge. Not that the façade IServiceBridge is define in Command.Integration.Core 
assembly

```
    public interface IServiceBridge
    {
        FSMOutput Process(IDataChannel<FSMInput> channel);
    } 

    public interface IServiceBridgeContext
    {
        TResource? GetResource<TResource>();

        void SetResource<TResource>(TResource resource);

        INameService GetNameService();

        ITerminationHandler GetTerminationHandler();

        IFSMInputHandler GetFSMInputHandler();

        ICommandClock GetCommandClock();

        IDelegateExecutor<TDelegate> GetConfigurationHandler<TDelegate>()
            where TDelegate : Delegate;

        IEventConfigurationHandler GetEventConfigurationHandler();

        ICallbackCoordinatorInternal GetCallbackCoordinatorInternal();

        TEvent GetConfigurationEvent<TEvent>() where TEvent : notnull;

        WorkflowDomain.StateWNP GetStateWNPComposite();
        
        WorkflowDomain.StateWP GetStateWPComposite();
        
        WorkflowDomain.TransitionWNP GetTransitionWNPComposite();
        
        WorkflowDomain.TransitionWP GetTransitionWPComposite();
        
        IStatelessDriver GetStatelessDriver();
        
        ICallbackCoordinator GetCallbackCoordinator();
        
        ComponentEventBase<TTargetDelegate> GetEventHandler<TTargetDelegate>(
            IEventSinkSource<TTargetDelegate> composite, string componentId) 
            where TTargetDelegate: Delegate;
        
        IEnumerable<string> GetEventHandlerData(Type componentType, string componentId);
        
        IEnumerable<ComponentEventBase<TTargetDelegate>> GetEventHandlers<
            TTargetDelegate>(IEventSinkSource<TTargetDelegate> composite)
            where TTargetDelegate : Delegate;
        
        void AddEventHandler<TTargetDelegate>(
            IEventSinkSource<TTargetDelegate> composite,
            string componentId,
            ComponentEventBase<TTargetDelegate> handler) where TTargetDelegate : Delegate;
        
        object GetEventComposite(Type eventType);
        
        void SetCurrentState(string state);
        
        string GetCurrentState();
        
        void SetCurrentTransition(string state);
        
        void SetTransitionMetadata(string transition, TransitionType transitionType, Queue<TransitionStage> transitionStages);
        
        TransitionType GetTransitionType(string transition);
        
        string GetCurrentTransition();
        
        Queue<TransitionStage> GetTransitionStage(string transition);
        
        WorkflowDomain.OnTransitionCompleted GetTTransitionCompleted();
        
        WorkflowDomain.OnTransitioned GetTTransitioned();
        
        WorkflowDomain.EntryFromWNP GetEntryFromWNPComposite();
        
        WorkflowDomain.EntryFromWP GetEntryFromWPComposite();
        
        IDataStoreService GetDataStoreService();
    }

    public interface IFSMInputHandler
    {
        bool CreateTrigger(IServiceBridgeContext context, FSMInput? fsmInput, out string trigger);
    }

    public interface ITerminationHandler
    {
        FSMOutput CreateTerminalState(
            IServiceBridgeContext context, string terminalState);
        FSMOutput CreateInvalidSequenceTerminal(
            IServiceBridgeContext context,
            FSMInput input);
        FSMOutput CreateInvalidTokenOutput(IServiceBridgeContext context, FSMInput fSMInput);
    }

    public interface IStatelessDriver
    {
        bool CanFire(IServiceBridgeContext context, string trigger);

        string GetCurrentState(IServiceBridgeContext context);

        void Trigger(IServiceBridgeContext context, string trigger);
    }

```
#### The Callback Coordinator
The callback coordinator is an event publishing and subscription system. Its primary purpose is to enable event publishers
to notify audiences that an event has occurred, without being concerned which, if any, audience is listening. This separation
of concerns event publishers to focus on the single responsibility of monitoring designated state for changes that trigger the
events they are responsible for. On the other hand, subscribers would be able to listen to events of their interest without any
concern of the mechanics of how and what source has triggered the event. Both the publisher and the subscribers depend on the 
most stable and reliable part of the system. The callback coordinator. Its stability and reliability arises from the fact that
it is completely ignorant of the publisher and the subscribers of the events. What it knows of the event itself, is its identity
necessary to dispatch the event to delegates registered by the subscribers.
The following concepts are involved in the callback coordinator's principle of operation:

##### Domain
Domain represents a semantic boundary associated with the operation of the publisher. It helps provide operational context 
around the publisher to be regarded as a service rather than an ad hock source of event. The events themselves could be cleanly
identified with a subject matter organization of the process causing the circumstance of their immergence. The subsystem sets up 
a framework, detached from the runtime execution environment, for describing the essence and utility of the event for the 
subscriber to latch precisely to the event of its concern. Operationally a domain is represented by a hierarchy of nested classes
matching the hierarchical event taxonomy that subscribers use to identify an event.

```
    public interface IDomain
    {
    }
```

##### DomainElement
What we generally call a domain element is a component, in the domain service, responsible for communicating an event to the 
callback coordinator. However the domain service's structural can distribute this responsibility across multiple nodes in 
taxonomical path. Instead of designating a particular structural element (like the leaf of the taxonomical tree) we associate the
taxonomical path the responsibility of communicating the event. It is possible (and actually the event communication/dispatch 
implemented in the Command.Integration.Workflow  assembly is a concrete example of this approach), that multiple components 
collaborate in the dispatch of an event.defined as an interface type that inherits the IDomainElement interface. From the 
callback coordinators perspective it has a uniquely identifying name.

```
    public interface IDomainElement
    {
        string Name { get; }
    }
```

##### Event
Event is what subscribers target to connect with. It has a name that uniquely identifies it. The domain taxonomy is used to 
identify an event. Furthermore an event needs to declare what payload, if any, maybe associated with it. We use a 
MethodCallExpression to describe the payload associated with it. The MethodCallExpression  is used by the callback coordinator 
to validate the adequacy of the callback delegate being registered. A subscriber can register an Action delegate (with no 
payload) to any event. It takes an adequate delegate to register for the event and receive the associated payload.

Due to its universal utility we shall revisit the Service Bridge module and explore how it participates in the callback 
coordination process. 

#### The Service Bridge (Event Publisher)
As it has been described in >(TheServiceBridge) above the service bridge depends on the stateless FSM engine to execute recorded
transition sequence received from the ClientService companion. The characteristic operation of stateless is focused on 
transitioning the underlying FSM from it's current state to the next, in response to being fired by a valid trigger. The 
transition itself is the core process flowing within stateless. The process consists of 3 stages are associated with events 
Stateless raises in a form of invocations of preconfigured callbacks:
- The state machine exits its current state,
- The state machine transitions to the next state,
- The state machine enters the next state.
Stateless allows its client to configure a number of callbacks to communicate an event associated with one of the stages. Many 
of these are variations on the nature of the payload associated with the event. Since the framework configures stateless as FSM 
with string typed states and transitions (StateMachine<string,string>), from stateless view point, states and triggers are 
simple tokens. It has no awareness of the fact that transitions  are  associated with payload and thus the events it raises have
no payload. This is one reason why the service bridge needs to interpret in terms of the expected transition and its payload 
triggered by the current FSMInput in the recorded sequence it is processing.
The services uses the WorkflowObject class to define the State Machine event taxonomy. In addition to the taxonomic position 
Stateless events are also distinguished with the source and destination states and the particular transition underlying the 
event. A decision has been made that instead of injecting into individual events DI, to treat the taxonomically significant 
elements as modular components and the events themselves as their states stored in the context components. During configuration
and dispatch the events are brought to life from the context and handle the operation. This decision is justified because 
neither the callback coordinator nor the subscribers are not aware of the mechanism of the event publication process.

# Summary of the benefits and advantages of the design approach.
The primary goal of the framework is creating a software engineering platform in which an architect can focus on the domain of 
interest and treat everything else as an integration concern. In the best case scenario the world outside the subject of 
concern has adequate solutions, given the architect can put in place mechanisms to forward operations falling out side of the 
scope of the domain. In the worst case scenario the architect needs to implement from scratch a solution to the problems lying
outside the scope of the original domain. It is always easier to operate in two separate problem spaces than a bigger space 
containing the smaller ones. Avoiding the integration problem associated with separation of concerns may tip the balance in 
the opposite direction. The tools provided in this framework benefits the architect to handle the integration problem so that
choices could be seen as between good and bad, instead of bad and worse.

Specialized companion assemblies, like Command.Integration.Workflow, would focus on specific infrastructure problems expanding 
on what has been started with the Command.Integration.Core assembly.

The context module of the framework facilitates functional decomposition by supporting the local state management and putting 
execution environment concerns of persistence, multithread concurrency away from the domain problem. Aspect Oriented 
Programming paradigm, like the one introduced with the Purpose Proxy Module could be used to overcome pollution of the domain
problem with infrastructure concerns.


