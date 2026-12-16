# Command.Integration.Framework 
### Enterprise Interface-Driven Bridge Framework (v1.0.0-alpha.3)
[![Release](https://shields.io)](https://github.com)  
[![.NET](https://shields.io)](https://microsoft.com)  
[![Architecture](https://shields.io)](#)  
[![License](https://shields.io)](LICENSE)  

> **A compile-time, zero-emit .NET platform for domain-centric functional programming—delivering protocol-driven fluent state machines, isolated service pooling, and deterministic AOP interception without runtime reflection overhead.**

---

## 🏗️ Architectural Topology

Architecturally, an application is composed of self-contained units called **Modules**. **Kernel Services** implement core framework capabilities, while **Client Modules** encapsulate domain-centric business functions.

### Anatomy of a Module
Every module is structured around three strictly separated responsibilities:
* 🧩 **The Façade (`IModule` / `IState`):** The sole externally visible boundary of the module. All control and data enter the module through the Façade.
* 🧠 **The Module Context (`IModuleContext`):** Manages the module's internal resources, state storage, operation handlers, and controlled access to external dependencies.
* ⚙️ **Operation Handlers (`IOperationHandler`):** Execute atomic units of state mutation. Control and data flow out of the module exclusively through Operation Handlers.

```mermaid
flowchart LR
    Caller([Client / Caller])
    Framework([Framework])
    AnotherModule[Another Module]

    subgraph Module Boundary
        Facade["Façade<br/><i>ref: OperationHandler</i>"]
        Handler["OperationHandler<br/><i>ref: ModuleContext, Another Module</i>"]
        Context["ModuleContext"]
    end

    %% Control & Data Flow (Solid)
    Caller -->|Control / Data| Facade
    Facade -->|Control / Data| Handler
    Handler -->|Control / Data| AnotherModule
    Handler -->|State / Resource Access| Context

    %% Implementation Object Resolution (Dashed)
    Context -.->|Resolves| Facade
    Context -.->|Resolves| Handler
    Framework -.->|Resolves| Context
```

### Three Modular Composition Chains
Modules compose into higher-order application functions through three deterministic chaining topologies:

1. 📦 **Composite Function Chains:** A direct execution cascade connecting an Operation Handler of one module to the Façade of the next, assembled programmatically to compose higher-level domain operations.
2. 🔀 **Event-Driven Cascades:** Non-linear collaboration across decoupled publisher and subscriber modules (such as domain discovery and configuration priming), mediated asynchronously through the `CallbackCoordinator` without direct coupling.
3. 🔌 **Protocol-Driven Sessions:** Stateful, order-dependent sequences executed between a client module and a service module. Neither party holds a reference to the other—their interaction is governed by a strongly-typed `IState` protocol mediated across `ClientBridge` and `ServiceBridge`.

An **`ExecutionSession`** orchestrates the lifecycle, registration, pooling, and resolution of all modules participating in an application function.

---

## 🚀 Release Milestone: `v1.0.0-alpha.3`

In **`1.0.0-alpha.3`**, the framework achieved complete independence from runtime dynamic proxy libraries:
* **Removed `Castle.DynamicProxy` & Runtime Emit:** Replaced all runtime proxy generation with Roslyn incremental source generators (`StateProxyGenerator` for targetless fluent state tokens and `EnvelopeProxyGenerator` for module interception).
* **Custom Zero-Dependency State Machine:** Replaced external state machine libraries with a streamlined, event-driven `Machine` implementation built specifically for protocol transitions and lifecycle hooks.
* **Refactored `ExecutionSession` & `ServicePool`:** Introduced isolated `SessionServiceCollection` micro-providers, `SessionLeaseKey`-driven pooling, and `GenericConditionPoolProvisioner` for compiled open-generic validation rules.

---

## ⚡ Quick Start: Pure Domain Modeling

Model your business protocol using pure C# interfaces—zero framework attributes or base classes required on your domain contracts:

```csharp
// 1. Define Pure Protocol States (Roslyn generates *StaticProxy tokens automatically)

public interface IOnHook : IState
{
    IOffHook DialTone();
}

public interface IOffHook : IState
{
    IRinging CallDialed(string callee);
}

public interface IRinging : IState
{
    IConnected CallConnected();
}

public interface IConnected : IState
{
    IConnected SetVolume(int volume);
    IConnected MuteMicrophone();
    IOnHold PlaceOnHold();
    CallData HungUp(); // Terminal transition returning domain payload
}

public interface IOnHold : IState
{
    IConnected TakeOffHold();
    void PhoneHurledAgainstWall();
}

// 2. Define Declarative AOP Validation on Downstream Modules
internal class SubscriptionValidationRule : ModuleValidationRuleBase<ISubscription>
{
    public override IEnumerable<ConfigurationData> Create(IConfigurationContext context)
    {
        var logMethod = typeof(ISubscription).GetMethod(nameof(ISubscription.Log))!;
        var rule = (ITarget t) => t
            .ForParameter("callData")
            .WithArgument(null)
            .Not()
            .ThrowWhen(typeof(Equal<>))
            .Build();

        return [new ValidationConfigurationData(typeof(ISubscription), logMethod, rule)];
    }
}

// 3. Execute the Strongly-Typed Fluent Protocol Across the Bridge
CallData summary = clientBridge.Start<IOffHook>()
    .CallDialed("Callee")
    .CallConnected()
    .SetVolume(75)
    .MuteMicrophone()
    .PlaceOnHold()
    .TakeOffHold()
    .HungUp();

// 3. Define the phone call service. 
public interface ICallService
{
    void Dial(string callee);
    void Connect();
    void HangUp();
    void SetVolume(int volume);
    void Mute();
    void Unmute();
    void Subscribe();
}

// 4. Implement the desired application. In the demo PhoneCall application the service 
// produces the call data (callee, duration) whit it sends to a companion ISubscription 
// module

```

---

## Building & Running From Source  

> *NuGet packages will be published starting with 'V1.0.0'. During the 'alpha' stabilization phase, clone and build directly from source using the .NET 10 SDK:*  

```bash
git clone 'https://github.com/command-integration/command.integration.framework
cd Command.Integration.Framework
dotnet test -c Release
```

## 📈 Performance Benchmarks (`v1.0.0-alpha.3`)

Benchmarked end-to-end on **.NET 10** using **BenchmarkDotNet** against the full `PhoneCallSample` domain workflow—exercising `ExecutionSession` facade lookup, `ServicePool` leasing, `ClientBridge` fluent state transitions, `ServiceBridge` workflow routing, `CallbackCoordinator` event dispatch, and `ISubscriptionEnvelopeProxy` runtime validation interception (**zero mocks or simulators**).

| Benchmark Scenario | Workflow Scope | Mean Latency | Error | StdDev | Gen0 | Allocated |
| :--- | :--- | ---: | ---: | ---: | ---: | ---: |
| **`LNoSequence`** | Pre-warmed facade lookup & keyed `IClientBridge` pool lease | **1.780 µs** | 0.0364 µs | 0.1075 µs | 0.3128 | **1.28 KB** |
| **`LEmptySequence (OnlyTerminal)`** | Single terminal invocation (`Start<IOffHook>().End()`) | **27.895 µs** | 0.5569 µs | 0.5209 µs | 6.7139 | **27.46 KB** |
| **`LSequence of OneNonTerminal`** | Single state transition + terminal completion | **46.670 µs** | 0.6626 µs | 0.5533 µs | 11.4746 | **47.25 KB** |
| **`LSequence of Seven NonTerminals`** | Full 7-transition protocol + domain handler + `EnvelopeProxy` validation | **168.849 µs** | 3.1847 µs | 2.9789 µs | 40.0391 | **164.46 KB** |

### Key Takeaways from the Data
* **Sub-2 Microsecond Session Leasing:** Resolving pre-warmed facades and leasing a configured `IClientBridge` takes **`1.78 µs`** (`1.28 KB`).
* **~18.8 µs Per State Transition:** Each fluent state transition across `ClientBridge` $\rightarrow$ `ServiceBridge` $\rightarrow$ `StateMachine` $\rightarrow$ `CallbackCoordinator` adds just **`~18.8 µs`** (`~19.8 KB`), scaling linearly across multi-step protocols.
* **~5,900+ Full End-to-End Workflows/sec per Core:** A complete 7-step protocol execution with live `EnvelopeProxy` validation interception completes in **`168.85 µs` (`0.17 ms`)** with **zero Gen1/Gen2 GC collections**.

---

## 🗺️ Sponsorship Roadmap (`v1.0.0-alpha.3` $\rightarrow$ `v1.0.0`)

Your sponsorship directly funds the stabilization and completion of the remaining subsystems for our `1.0.0` production release:

1. **Roslyn Compile-Time Analyzers (`CIF001+`):** Static build-time diagnostics enforcing architectural invariants (e.g., strictly one validation rule configuration per facade, state graph reachability checks).
2. **State Management & Pool Reclamation Subsystem:** Deterministic instance reclamation and memory compaction for high-concurrency, multi-tenant workloads.
3. **Async Workflow & Cancellation Support:** Native `ValueTask`/`Task` fluent state transitions and asynchronous interception pipelines.
Use code with caution.
4. NuGet Packaging & buildTransitive Analyzer Integration: One-command installation (dotnet add package Command.Integration.Framework) with automatic Roslyn generator wiring for consumer projects.

🤝 Contributing & Sponsoring  

If this zero-emit, protocol-driven architecture helps solve complex decoupling or high-throughput workflow challenges in your .NET systems, consider supporting the project:  
• 💖 Become a GitHub Sponsor — Fund full-time development toward v1.0.0, NativeAOT verification, and NuGet distribution.  
• 📐 Explore the Architecture — Read our [Technical Overview](TechnicalOverview.md) and PhoneCallSample/ for full end-to-end reference implementations.  
• 🛠️ Contribute — See [CONTRIBUTING.md](CONTRIBUTING.md) to submit benchmarks, Roslyn analyzer rules, or issue reports.  

---
