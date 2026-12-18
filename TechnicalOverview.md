# Command.Integration.Framework — Technical Overview ('v1.0.0-alpha.3' $\rightarrow$ 'v1.0.0')

## 1. Framework Objective & Core Guarantees  

The primary objective of **Command.Integration.Framework** is to provide a robust, zero-emit, and scalable platform for integrating domain-specific services. The framework facilitates seamless coordination between independent components while each operates within a confined domain context—referred to as its **Environment**—completely unaware of the concrete components it interacts with.  

By isolating infrastructure mechanics from domain logic, the developer of a client system focuses purely on how a component models its domain rules and interacts with its contract boundaries. **Command.Integration.Framework**, acting as the runtime environment, orchestrates execution, contract validation, state isolation, protocol mediation, and transactional governance on the client's behalf.  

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
Use code with caution.

> **Legend:** **Solid arrows (`→`)** represent runtime control and data flow; **dashed arrows (`⇢`)** represent dependency and implementation object resolution.

### A. The Module Context (`IModuleContext`)
The Module Context is the primary structural element, the state guardian, and the exact boundary where the framework hooks into a module. It acts as both an agent and an internal service gateway giving handlers controlled access to state and external dependencies:  
* **In-Memory State Operations (`IContext`):** Delegates state storage, isolation, and lifecycle resets to the framework's transient `IContext` abstraction, confining state mutations to a controlled in-memory boundary.  
* **External Dependency Resolution (`IEnvironmentContext`):** When a module needs to invoke an external capability hosted by another module's Façade, it requests that interface through its Module Context rather than referencing concrete types.  
* **The Environment Pipeline (`ExecutionSession` & `EnvelopeProxy`):** `IEnvironmentContext`—implemented by `ExecutionSession`—resolves external façades from an isolated micro-provider (`SessionServiceCollection`). When interception rules are configured for a target type, `ExecutionSession` wraps it in a **compile-time Roslyn-generated `EnvelopeProxy`** backed by a pooled `InterceptionGateway` without runtime IL emit.  

### B. The Module Façade (`IModule`)
The Façade is the module's single point of entry from the outside world:  
* **Concrete Contract Boundary:** Implemented by the module to expose its public operations (`IModule`) to external callers and downstream modules.  
* **Handler Routing:** Inspects incoming operation payloads and current module state to route execution to the appropriate internal Operation Handler.  
* **Contract Enforcement via Façade Interception:** Interception on `IModule` façades is dedicated exclusively to **contract enforcement**—such as validating input preconditions via declarative `IModuleValidationRule<TModule>` rules compiled during configuration.  

### C. Operation Handlers (`IOperationHandler`)
Operation Handlers are the atomic behavioral execution units and state mutators of a module:  
* **Nodes of the Execution Graph:** Structurally, Operation Handlers represent the active execution nodes and intra-modular links that compose higher-level application functions.  
* **Cascade Sequencing, Atomic State & Governance:** Unlike `IModule` façades (which enforce external contracts), interception on `IOperationHandler` governs **execution cascade sequencing**, **atomic state mutations** (direct modular mutations and composite application functions), and **transactional policy enforcement**.  

### D. Pure Protocol Abstractions (`IState`)
* **Targetless Protocol Contracts:** `IState` interfaces live exclusively inside protocol definitions (`ClientBridge` $\leftrightarrow$ `ServiceBridge`) and are **never implemented by concrete module classes**.  
* **Compile-Time Targetless Proxies:** Roslyn's `StateProxyGenerator` synthesizes targetless `*StaticProxy` implementations for every `IState` interface at compile time, enabling strongly-typed fluent state transitions without concrete target instances or runtime dynamic proxy emit.  

---

## 3. Application Function, Transaction Governance & Process Taxonomy

### Formal Definition: What Is an Application Function?
An **Application Function** ($F$) is an **atomic, policy-governed unit of domain transformation** initiated by an external actor across a single **Entry Module Façade** and orchestrated end-to-end by an **`ExecutionSession`**:  

$$F(x, S_t) \longrightarrow (y, S_{t+1}, \mathcal{T})$$  

* **$x$ (Input Payload):** Domain arguments delivered to the Entry Module Façade.  
* **$S_t$ (Pre-Execution State):** The consistent snapshot of modular state accessible via `IContext` at session entry.  
* **$y$ (Immediate Output):** The return value, domain artifact, or `void` completion signal returned to the external actor.  
* **$S_{t+1}$ (Post-Execution State):** Mutated state committed atomically upon completion—persisting into the environment and shaping subsequent Application Functions ($`F'(x', S_{t+1})`$).  
* **$\mathcal{T}$ (Transactional Certificate Chain):** An immutable, causally ordered ledger of **Transactional Certificates** minted during the Execution Cascade—proving that every business milestone obeyed declarative domain policies and capturing the verifiable audit trail of the function.  

#### Four Defining Properties
1. **External Trigger & Single Entry Boundary:** Always initiated by an external actor entering a single Entry Façade; internal calls (`Facade` $\rightarrow$ `OperationHandler` $\rightarrow$ `Downstream Facade`) are sub-steps within the same Application Function.  
2. **Atomicity:** Either succeeds completely (returning $y$, committing $S_{t+1}$, and sealing $\mathcal{T}$ as `Committed`) or fails cleanly (rolling back transient mutations to $S_t$ and sealing $\mathcal{T}$ as `RolledBack` with fault diagnostics).  
3. **Dual Effect Classification:** Supports pure **Observation / Query Functions** ($S_{t+1} = S_t$) and **State-Mutating Command Functions** ($S_{t+1} \neq S_t$).  
4. **1-to-1 Correspondence with `ExecutionSession`:** `ExecutionSession` is the runtime incarnation of $F$, acting as its **Grand Orchestrator**.  

### Active Cascade Governance & Transactional Certification (`TransactionGovernor`)  
For domain workflows with strict business compliance requirements (e.g., an e-commerce `PlaceOrder` Application Function producing *Purchase Order*, *Payment Order*, and *Shipment* transactions), the framework includes an active **Governance & Certification Kernel Service** (`TransactionGovernor`):  

* **Active Policy Gate (Not a Passive Logger):** Before state-mutating `IOperationHandler` nodes execute, `TransactionGovernor` evaluates declarative **Cascade Governance Rules** against the certificates minted so far in the active cascade (e.g., *forbidding `ScheduleShipment` unless a `PaymentAuthorized` certificate is already present in $\mathcal{T}$*). Violations immediately halt the cascade and trigger atomic rollback.  
* **Certificate Minting, Storage & Presentation:** Driven by `ExecutionSession` lifecycle events, `TransactionGovernor` mints causally linked **Transactional Certificates** (capturing `CascadeId`, parent certificate hash/ID, operation payload fingerprint, and `IContext` state delta $\Delta S$), stores them within the session scope, and presents the verifiable certificate bundle ($\mathcal{T}$) on demand to the caller or external compliance sinks.  

### Temporal Classification of Application Processes
Collections of Application Functions evolve over time across four concurrency regimes:  

|Process Class	|Temporal Invariant	|State & ExecutionSession Impact  |
|:---| |:---| |:---|
|Class 1: Sequential (Synchronous)|	At most one $F_i$ is active at any instant ($\text{End}(F_1) \le \text{Start}(F_2)$).	|Linear state evolution ($S_0 \rightarrow S_1 \rightarrow S_2$); zero read/write contention; a single ExecutionSession and ServicePool slot can be reused sequentially across calls.  |
|Class 2: Interleaved Asynchronous|	Multiple $F_i$ overlap in time on a cooperative scheduler, yielding at await / I/O boundaries.	|Requires isolated ExecutionSession arenas (AsyncLocal scope), keyed pool leases (SessionLeaseKey), and snapshot/optimistic isolation at commit time.  |
|Class 3: Parallel Multi-Core|	Multiple $F_i$ execute physically simultaneously across CPU threads ($F_1 \parallel F_2 \parallel \dots \parallel F_n$).	|Requires 100% immutable shared blueprints, lock-free proxy/rule caches, thread-safe ServicePool leasing/reclamation, and transactional IContext commits.  |
|Class 4: Distributed Long-Running Saga|	Spans multiple OS processes or wall-clock time across durable checkpoints.	|Requires serializable IContext snapshots ($S_t$), persistent IState cursors, serializable certificate chains ($\mathcal{T}$), and compensating Application Functions on failure.  


## 4. Three-Tier Lifecycle Specification

To protect Kernel Services during bootstrapping while keeping Application Function execution lock-free and sub-millisecond, the framework separates its lifecycle into three distinct horizons:  
```mermaid
flowchart TB
subgraph L1["Tier 1: System Lifecycle (AppDomain / Host Process)"]
    direction LR
    S1([Cold]) -->|OnSystemBootstrapping| S2[Kernel Priming]
    S2 -->|OnKernelArmed| S3[System Ready]
    S3 -->|OnSystemShutdown| S4([Terminated])
end
subgraph L2["Tier 2: Application Lifecycle (Domain / Tenant Blueprint)"]
    direction LR
    A1([Unconfigured]) -->|OnApplicationConfiguring| A2[Rule & Policy Compilation]
    A2 -->|OnBlueprintSealed| A3[Application Ready]
    A3 -->|OnBlueprintUnloaded| A4([Disposed])
end
subgraph L3["Tier 3: Function Lifecycle (ExecutionSession Arena)"]
    direction LR
    F1([Idle / Pooled]) -->|OnSessionInitializing| F2[Arena Primed]
    F2 -->|OnFunctionExecuting| F3[Active Cascade & Certification]
    F3 -->|OnCascadeCompleted| F4[Committing]
    F3 -->|OnCascadeFaulted| F5[Rolling Back]
    F4 & F5 -->|OnSessionReclaimed| F1
end
L1 ==>|Provides Armed Kernel| L2
L2 ==>|Provides Sealed Blueprint| L3
```

Tier 1: System Lifecycle (Process / AppDomain Horizon)  

• Stages (Modes): Cold $\rightarrow$ KernelPriming $\rightarrow$ SystemReady $\rightarrow$ Terminated  
• Lifecycle Events: OnSystemBootstrapping, OnKernelRuleCompiled, OnKernelArmed, OnSystemShutdown  
• Resources:  
	• State: Immutable DiscoveredInterceptionCatalog, KernelValidationRulesCache, Roslyn proxy constructor tables (StaticProxyFactory, EnvelopeProxyFactoryRegistry).  
	• Operations: DomainConfigurationScanner.ScanAppDomain(), Kernel validation rule compilation, Kernel InterceptionGateway arming.  
• Responsibilities (FrameworkBootstrapper): Establishes process-wide trust using strictly framework-owned configuration code, guaranteeing that every Kernel Service is armed and validated before any client or third-party code executes.  

Tier 2: Application Lifecycle (Domain / Tenant Blueprint Horizon)  

• Stages (Modes): Unconfigured $\rightarrow$ DomainConfiguring $\rightarrow$ BlueprintSealed $\rightarrow$ Unloaded  
• Lifecycle Events: OnApplicationConfiguring, OnValidationRuleDefined, OnGovernancePolicyDefined, OnExceptionalConditionCreated, OnProtocolRegistered, OnBlueprintSealed  
• Resources:  
	• State: Immutable ApplicationBlueprint (ValidationRulesCache, GovernancePolicyCache, CachedProtocolMappers, closed ExceptionalCondition<T> predicates bound to unique ConditionIds, PoolDescriptor manifests).  
	• Operations: Client and third-party rule/policy execution (guarded in real time by armed Kernel Services), expression compilation, ServicePool pre-allocation.  
• Responsibilities:  
	• Client & Third-Party Modules: Declare pure IModule façades, targetless IState protocols, IModuleValidationRule<T> contracts, and ICascadeGovernanceRule<T> policies.  
	• Framework (ApplicationConfigurator): Compiles the static superset of domain rules once, enforces one-rule-per-façade invariants, and seals all structures into a thread-safe, read-only blueprint.  

Tier 3: Function Lifecycle (ExecutionSession Horizon)  

• Stages (Modes): Idle / Pooled $\rightarrow$ ArenaPrimed $\rightarrow$ ExecutingCascade $\rightarrow$ Committing / RollingBack $\rightarrow$ Reclaimed  
• Lifecycle Events: OnSessionInitializing, OnFacadeEntered, OnContractValidated, OnGovernanceVerified, OnCertificateMinted, OnStateTransitioned, OnCascadeCompleted, OnCascadeFaulted, OnSessionReclaimed  
• Resources:  
	• State: Transient IContext mutation buffer ($\Delta S$), session ICertificationStore ($\mathcal{T}$), active SessionLeaseKey leases (ClientBridge, ServiceBridge, InterceptionGateway), active cascade manifest, protocol cursor state.  
	• Operations: Pre-warmed façade lookup, EnvelopeProxy contract enforcement, TransactionGovernor policy checks & certificate minting, fluent StateMachine transitions, transactional state flush ($S_t \rightarrow S_{t+1}$), pool reclamation.  
• Responsibilities:  
	• ExecutionSession (Grand Orchestrator): Enforces atomicity, isolates concurrent function state, mediates pool leases, governs transactional certification ($\mathcal{T}$), and contains third-party faults so partial mutations never corrupt $S_t$.  

## 5. Collaborative Execution & Dynamic Cascade Discovery

Because the exact subset of modules an Application Function traverses depends dynamically on the runtime input payload ($x$) and intermediate module states ($S_t$), building an execution cycle is a collaborative process between the Client and the Framework:  
1. Static Superset Compilation (Tier 2 — ApplicationBlueprint):  
	• The framework pre-compiles the entire potential execution graph (all façades, EnvelopeProxy wrappers, ValidationRulesCache, GovernancePolicyCache, and ServicePool descriptors) into an immutable blueprint at startup.  
2. Entry Boundary Priming (Tier 3 Entry):  
	• When an external actor invokes an Entry Module Façade, ExecutionSession primes the entry boundary and any statically declared protocol closure (such as WorkflowConfigurationData states).  
3. Demand-Driven Cascade Materialization (Tier 3 Traversal):  
	• As runtime payload $x$ and state $S_t$ steer control flow down a specific branch of the execution tree, ExecutionSession materializes each newly reached façade on demand from the pre-compiled ApplicationBlueprint (a lock-free pointer bind with zero reflection or rule compilation) and records it in the session's Active Cascade Manifest.  
4. Scoped Finalization & Reclamation (Tier 3 Exit):  
	• When the Entry Façade exits, ExecutionSession uses its Active Cascade Manifest to commit/roll back transient IContext mutations ($\Delta S$), seal the Transactional Certificate Chain ($\mathcal{T}$), and reclaim ServicePool leases for only the exact subset of modules touched during that dynamic cascade.  

## 6. Ecosystem Service Roles Under ExecutionSession

|Actor Category|	Architectural Role|	Governance & Isolation Boundary|
|:---| |:---| |:---|
|Framework Kernel Services (IKernelService)|	Infrastructure organs (InterceptionGateway, ValidationAction, TransactionGovernor, ClientBridge, ServiceBridge, StateMachine, CallbackCoordinator, ExceptionalConditionPool, IContext).|	Primed and armed in Tier 1; domain-agnostic; mediates all protocol transitions, contract gates, transactional certification, and state isolation.|
|Client Domain Services|	First-party business modules (IModule, IModuleContext, IOperationHandler) and targetless IState protocols.|	Expresses pure domain logic, validation contracts, and cascade governance rules; resolves external dependencies solely via IModuleContext $\rightarrow$ ExecutionSession.|
|Third-Party Services|	External SDKs, gateways, persistence drivers, and plugin modules.|	Wrapped behind anti-corruption IModule façades; configured under Tier 1 armed Kernel protection; contained by ExecutionSession rollback and certification boundaries on failure.|


---

