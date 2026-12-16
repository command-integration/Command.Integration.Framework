# Command.Integration.Framework — Technical Overview (`v1.0.0-alpha.3`)  

## 1 . Framework Objective
The primary objective of **Command.Integration.Framework** is to provide a robust, zero-emit, and scalable platform for integrating domain-specific services. The framework facilitates seamless coordination between independent components while each operates within a confined domain context—referred to as its **Environment**—completely unaware of the concrete components it interacts with.

By isolating infrastructure mechanics from domain logic, the developer of a client system focuses purely on how a component models its domain rules and interacts with its contract boundaries. **Command.Integration.Framework**, acting as the runtime environment, orchestrates execution, contract validation, state isolation, and protocol mediation on the client's behalf.

To achieve this objective, the framework enforces two foundational guarantees:
* **Reliable, Transparent State Isolation:** Module state is managed deterministically within isolated context boundaries without leaking persistence or lifecycle mechanics into domain code.
* **Zero Deployment Environment Spillover:** Client components remain agnostic to deployment, pooling, proxy interception, and routing topologies. The outcome of any client operation is determined solely by its input payload and the current state of the module.

### The Three Structural Boundary Rules

To operate safely within this isolated environment, every module is strictly bound to three architectural invariants:
1. **Single Point of Entry:** All operations entering a module must pass through a single gateway (**The Façade**).
2. **Single Point of Exit:** All communication from a module to the outside environment must flow through a single gateway (**Operation Handlers** $\rightarrow$ **`IEnvironmentContext`**).
3. **Single, Isolated Point of State Change:** All mutations to module state are encapsulated within a dedicated state guardian (**The Module Context**), hidden from external callers.

---

## 2. Core Architectural Components & Responsibilities

The framework governs a module's execution boundary through three primary structural elements, complemented by pure protocol abstractions (`IState`) for cross-module session workflows:

```mermaid
flowchart LR
    Caller([Client / Caller])
    AnotherModule[External Module Façade]
    Framework([Framework / ExecutionSession])

    subgraph Module Boundary
        Facade["Façade (IModule)<br/><i>ref: OperationHandler</i>"]
        Context["ModuleContext"]
        Handler["OperationHandler (IOperationHandler)<br/><i>ref: ModuleContext, External Façade</i>"]
    end

    %% Control & Data Flow (Solid)
    Caller -->|Control / Data| Facade
    Facade -->|Control / Data| Handler
    Handler -->|Control / Data| AnotherModule
    Handler -->|State / Resource Access| Context

    %% Implementation Object Resolution (Dashed)
    Context -.->|Resolves| Facade
    Context -.->|Resolves| Handler
    Framework -.->|Resolves & Pools| Context
```

> **Legend:** **Solid arrows (`→`)** represent runtime control and data flow; **dashed arrows (`⇢`)** represent dependency and implementation object resolution.

### A. The Module Context (`IModuleContext`)
The Module Context is the primary structural element, the state guardian, and the exact boundary where the framework hooks into a module. It acts as both an agent and an internal service gateway giving handlers controlled access to state and external dependencies:
* **In-Memory State Operations (`IContext`):** The Module Context delegates state storage, isolation, and lifecycle resets to the framework's transient `IContext` abstraction, confining state mutations to a controlled in-memory boundary.
* **External Dependency Resolution (`IEnvironmentContext`):** When a module needs to invoke an external capability hosted by another module's Façade, it requests that interface through its Module Context rather than referencing concrete types.
* **The Environment Pipeline (`ExecutionSession` & `EnvelopeProxy`):** `IEnvironmentContext`—implemented by `ExecutionSession`—resolves external façades from an isolated micro-provider (`SessionServiceCollection`). When interception rules are configured for a target type, `ExecutionSession` wraps it in a **compile-time Roslyn-generated `EnvelopeProxy`** backed by a pooled `InterceptionGateway` without runtime IL emit.
* **Handler & Lifecycle Resolution:** `ExecutionSession` coordinates pre-warmed stateless façades (`~1.78 µs` resolution) alongside `ServicePool` keyed leases (`SessionLeaseKey`) for stateful bridges and gateways, decoupling module composition from global container state.

### B. The Module Façade (`IModule`)
The Façade is the module's single point of entry from the outside world:
* **Concrete Contract Boundary:** Implemented by the module to expose its public operations (`IModule`) to external callers and downstream modules.
* **Handler Routing:** Inspects incoming operation payloads and current module state to route execution to the appropriate internal Operation Handler.
* **Contract Enforcement via Façade Interception:** Interception on `IModule` façades is dedicated to **contract enforcement**—such as validating input preconditions via declarative `IModuleValidationRule<TModule>` rules compiled during session priming.

### C. Operation Handlers (`IOperationHandler`)
Operation Handlers are the atomic behavioral execution units and state mutators of a module:
* **Nodes of the Execution Graph:** Structurally, Operation Handlers represent the active execution nodes and intra-modular links that compose higher-level application functions.
* **Cascade Sequencing & Atomic State Governance:** Unlike `IModule` façades (which enforce external contracts), interception on `IOperationHandler` is strictly concerned with **sequencing the execution cascade** and governing **atomic state mutations**—both directly at the modular state level and indirectly across composite application-level functions.

### D. Pure Protocol Abstractions (`IState`)
* **Targetless Protocol Contracts:** `IState` interfaces live exclusively inside protocol definitions (`ClientBridge` $\leftrightarrow$ `ServiceBridge`) and are **never implemented by concrete module classes**.
* **Compile-Time Targetless Proxies:** Roslyn's `StateProxyGenerator` synthesizes targetless `*StaticProxy` implementations for every `IState` interface at compile time, enabling strongly-typed fluent state transitions without concrete target instances or runtime dynamic proxy emit.

---

## 3. Framework Environment Responsibilities

While each module remains isolated inside its context boundary, **Command.Integration.Framework** orchestrates four core runtime responsibilities:

1. **Manage Modular State (`IContext` & `ExecutionSession`):**
   * Isolates per-execution state in transient `IContext` instances and pre-warms compiled validation conditions (`ExceptionalConditionPool`) during session initialization.
   * *`v1.0.0` Evolution:* Full transactional state management enabling atomic multi-module commit on success and deterministic rollback/compaction upon execution cascade completion.
2. **Provide Decoupled Access to External Functions:**
   * Isolates interface contracts from physical implementations through `ExecutionSession` micro-providers and protocol-driven bridges (`ClientBridge` $\leftrightarrow$ `ServiceBridge`), allowing client modules to drive stateful workflows via targetless `IState` protocols without referencing service implementations.
3. **Track Execution Cascades:**
   * Maps and mediates active execution paths across `IOperationHandler` nodes—supporting linear **Composite Function Chains**, non-linear **Event-Driven Cascades** (`CallbackCoordinator`), and stateful **Protocol-Driven Sessions** (`StateMachine`).
   * *`v1.0.0` Evolution:* Native `ValueTask`/`Task` asynchronous cascade execution and cancellation propagation.
4. **Manage Module Lifecycles & Pooling (`ServicePool`):**
   * Pre-warms stateless façades once per session and manages stateful, high-cost components (`ClientBridge`, `InterceptionGateway`, `ServiceBridge`) via keyed `ServicePool` leases (`SessionLeaseKey`) to minimize allocations and eliminate Gen1/Gen2 GC pressure on hot paths.
