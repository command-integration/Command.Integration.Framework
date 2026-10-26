# 📄 Component Specification: Data Service Module
## 1. Purpose
The Data Service module captures the payload of any intercepted method execution within the 
framework. The module dynamically manages Data Transfer Objects (DTOs of C# `record` type) 
that are structurally adequate for storing the intercepted payload. 

Architectural "adequacy" dictates that the DTO possesses the necessary storage properties and
type compatibility, even though the structural names of the DTO properties may not match  the 
actual names of the method parameters associated with the payload being stored.

This configuration establishes an **equivalence relationship** between method payloads and 
data service DTOs. Payloads with different permutations of their method parameter types belong
to the same architectural class (**coset**) and are mapped to the same underlying DTO type. To 
manage this mapping, the module tracks a metadata record named `MethodToDataFactoryMapping`. 
This record identifies the appropriate DTO for any intercepted method payload and seamlessly 
handles the bidirectional marshaling (storage and retrieval) of payloads into and out of the 
DTO instances.

The following diagrams illustrate the abstraction and structural layers of the module:  

```mermaid
classDiagram
    direction TB

    %% Interface Definitions
    class IDataStoreService {
        <<interface>>
        +CaptureMethodCallData(MethodInfo method, object?[] methodParameterValues) object
    }

    class IDataStoreContext {
        <<interface>>
        +HasMap(MethodInfo method) bool
        +GetMap(MethodInfo method) MethodToDataFactoryMapping
        +SaveMap(MethodInfo method, MethodToDataFactoryMapping map) void
        +SaveDataType(Type generatedType) void
    }

    class IDataTypeFactoryFinder {
        <<interface>>
        +FindAdequateDTO(MethodInfo method) MethodToDataFactoryMapping
    }

    class IMethodDataTypeGenerator {
        <<interface>>
        +GenerateNewDTO(MethodInfo method) MethodToDataFactoryMapping
    }

    %% Relationships and Structural Layout
    IDataStoreService ..> IDataStoreContext : Queries State
    IDataStoreService ..> IDataTypeFactoryFinder : Delegates to Find
    IDataStoreService ..> IMethodDataTypeGenerator : Delegates to Generate
```
Diagram 1: The Abstraction Boundary  

```mermaid
classDiagram
    direction TB

    %% Concrete Implementation
    class DataStoreService {
        -IDataStoreContext _context
        -IDataTypeFactoryFinder _finder
        -IMethodDataTypeGenerator _generator
        +CaptureMethodCallData(MethodInfo method, object?[] methodParameterValues) object
    }

    %% The Core Metadata Mapping Record
    class MethodToDataFactoryMapping {
        <<record>>
        +Type TargetDataType
        +string[] TargetParameterNames
        +Func~object?[]_object~ DataFactory
        +Func~object_object?~ DataPresenter
    }

    %% Behavioral Handlers implementing interfaces
    class DataTypeFactoryFinder {
        +FindAdequateDTO(MethodInfo method) MethodToDataFactoryMapping
        -CompileExpressionTrees(Type targetType, string[] permutations) MethodToDataFactoryMapping
    }

    class MethodDataTypeGenerator {
        +GenerateNewDTO(MethodInfo method) MethodToDataFactoryMapping
        -EmitDynamicAssembly(MethodInfo method) Type
    }

    %% Relationships
    IDataStoreService <|.. DataStoreService : Realizes
    IDataTypeFactoryFinder <|.. DataTypeFactoryFinder : Realizes
    IMethodDataTypeGenerator <|.. MethodDataTypeGenerator : Realizes

    DataStoreService --> MethodToDataFactoryMapping : Resolves / Caches
    DataTypeFactoryFinder ..> MethodToDataFactoryMapping : Compiles & Creates
    MethodDataTypeGenerator ..> MethodToDataFactoryMapping : Generates & Creates
```
Diagram 2: The Core Realization Layer

---

## 2. Principle of Operation
The core capability of the service is producing an instance of the appropriate DTO that 
precisely captures a requested method payload via the following contract:

```csharp
// Captures the payload and returns the structurally adequate DTO instance
object CaptureMethodCallData(
    MethodInfo method,
    object?[] methodParameterValues);
```

When a framework client invokes `CaptureMethodCallData`, the implementation of 
`IDataStoreService` (acting as the unified **Façade** of the module) coordinates a 3-step 
routing and evaluation lifecycle by querying the stateful module context:

### Scenario A: Mapping Cached in State
The Façade queries `IDataStoreContext` via its `HasMap` method to check if the current in-memory 
state contains a mapping associated with the incoming method parameter structure. 
* The state contains this map if the module was explicitly pre-configured with the method 
topology, or if it has previously captured a payload belonging to the same equivalence coset.
* **Outcome:** The Façade instantly uses the cached map to capture the payload into the 
associated DTO and returns it to the client.

### Scenario B: Mapping Missing but Adequate DTO Exists
If the `currentState` does not contain a mapping for the method, the Façade delegates control 
to the `IDataTypeFactoryFinder` behavioral handler. 
* This handler scans the system for any previously generated, existing DTO that is 
structurally adequate to store the payload.
* **Outcome:** If an adequate DTO is found, the finder creates a new `MethodToDataFactoryMapping` 
for this method, saves it to the `IDataStoreContext` state to cache it for subsequent calls, 
and uses it to return the captured payload.

### Scenario C: No Mapping and No Adequate DTO Found
When there is neither an existing mapping nor an adequate structural DTO available, the Façade 
invokes the `IMethodDataTypeGenerator` behavioral handler.
* **Outcome:** The generator builds a brand-new DTO type at runtime, using the exact parameters
of the method to define its properties. It then constructs a `MethodToDataFactoryMapping` 
utilizing an *identity permutation*, stores both the new DTO definition and the map inside the 
`IDataStoreContext` state, and returns the map to the Façade to finalize execution.

The following sequence diagram demonstrates this lazy evaluation and proxy intervention flow:

```mermaid
sequenceDiagram
    autonumber
    actor Client as System Client
    participant Proxy as Interception Proxy
    participant Façade as IDataStoreService (Façade)
    participant Context as IDataStoreContext (State)
    participant Finder as IDataTypeFactoryFinder
    participant Generator as IMethodDataTypeGenerator

    Client->>Proxy: Intercepted Method Execution(Payload)
    Proxy->>Façade: CaptureMethodCallData(MethodInfo, RawValues)
    
    %% STEP 1: Check cached mapping in state
    Façade->>Context: HasMap(MethodInfo)
    Context-->>Façade: bool (Result)

    alt Scenario A: Mapping Found in State Cache
        Façade->>Context: GetMap(MethodInfo)
        Context-->>Façade: MethodToDataFactoryMapping
    
    else Scenario B: Mapping Missing, Scan for Adequate DTO
        Façade->>Finder: FindAdequateDTO(MethodInfo)
        activate Finder
        Note over Finder: Evaluates Coset Equivalences<br/>via Expression Trees
        
        alt Adequate DTO Discovered
            Finder-->>Façade: MethodToDataFactoryMapping
            Façade->>Context: SaveMap(MethodInfo, Mapping)
        
        else Scenario C: No Match Found, Emit Brand New DTO Type
            deactivate Finder
            Façade->>Generator: GenerateNewDTO(MethodInfo)
            activate Generator
            Note over Generator: Emits Runtime Type Assembly<br/>(Identity Permutation)
            Generator->>Context: SaveDataType(NewDTOType)
            Generator->>Context: SaveMap(MethodInfo, IdentityMapping)
            Generator-->>Façade: MethodToDataFactoryMapping
            deactivate Generator
        end
    end

    %% STEP 2: Marshaling and Safe Handoff
    Note over Façade: Executes Compiled DataFactory Lambda<br/>with Permutation Arrays
    Façade-->>Proxy: Return Adequate DTO Instance (object)
    Proxy->>Client: Resume Execution Vector with Isolated Footprint
```

Diagram 3: Lifecycle of the Proxy Intervention Loop

In addition to this basic scenario, the Data Service—in tight coordination with the Data 
Channel service—represents one of the most versatile, cross-cutting modules in the framework.

---

## 3. MethodToDataMapping Structure
The `IDataTypeFactoryFinder` handler deploys an **expression tree algorithm** to dynamically 
compile optimized delegate hooks. It generates and assigns two lambda expressions to the 
mapping record:
* **`DataFactory`** (`Func<object?[], object>`): Compiles a high-speed instantiation loop to 
pack raw array parameters into the DTO constructor.
* **`DataPresenter`** (`Func<object, object?>`): Compiles a high-speed extraction loop to read 
data back out of the DTO.

By storing the resulting `MethodToDataMapping` record inside the module's state context—which 
functions for all practical purposes as a thread-isolated singleton—the framework effectively 
maintains an ultra-fast, live cache of these compiled execution lambdas.

### Permutation Properties
* **`TargetDataType`** (`Type`): Represents the exact runtime type of the mapped, structurally 
adequate DTO.
* **`TargetParameterNames`** (`string[]`): Represents the precise index or naming **permutation 
array** that must be applied to the incoming payload arguments to correctly align them with the 
constructor layout of the target DTO type.

## 4. Aspect Oriented Programming and the Execution Graph
Notice that the façade IDataStoreService is marked by the IModule interface. This allows the 
framework to conduct AppDomain wide search for module entry points. Under the right configuration 
condition, the framework in aspect oriented programming fashion, inspect their payload and perform
operations like validation, and other administrative activities like tracking the execution graph.

Notice also that the handlers IDataTypeFactoryFinder and IMethodDataTypeGenerator are marked with
IOperationHandler marker interface. In a similar to IModule elements these IOperationHandler are
discovered to constitute the execution graph. 