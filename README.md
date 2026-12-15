# Command.Integration.Framework Enterprise Interface-Driven Bridge Framework (v1.0.0-alpha.3)
[![Build & Test Status](https://github.com)](https://github.com  

[![NuGet Preview](https://shields.io)](https://nuget.org)  

A platform for clean domain specific functional programming. Non-functional concerns are transparently managed by the framework. AOP with proxy interception and fluent interface system based bridge for transparent delivery of infrastructure services.  

## 🏗️ Architectural Topology
Architecturally an application represents a set of units called modules. Some of these modules, called Kernel Services represent the implementation of the framework's services. The remaining modules are called client modules and represent a collection of domain centric functions.
A module, generally, consists of specialized components : The Façade, The Module Context and a set of Operation handlers.  
:wrench: The Façade is the only externally visible part of the module. Control and data flows to the module via the Façade element.  
:wrench: The Module Context is responsible for managing the resources of the module, including, state, operation handlers and access to the world outside the module. It represents the part of the module that directly interacts with the framework  
:wrench: An Operation Handler is responsible for effecting a unit of change to the state of the module. Control and data flows out of the module via a an Operation Handler  
Modules are chained to produce a higher level function. The framework supports three types of modular chains: Composite Functions, Event Driven, Session  
:package: Composite Function represent straight forward execution cascade produced by connecting an Operation Handler of one module with the Façade of the next. This chain is programmatically built in side the participating modules as part of designing higher level functions.  
:twisted_rightwards_arrows: Event Driven cascades represent, usually nonlinear, collaboration of modules in a higher level process like configuration, involving an event publisher and subscriber modules. None of these objects are aware of each other but a global actor mediating event exchange.  
:electric_plug: Session represents a statefull sequence (order matters) of operations that a client module performs on a service module with the purpose of producing specific outcome. The interacting modules are not aware of each other and their interaction is mediated with protocol driven bridge.  
An application function represents a call to a Module's Façade operation and a modular chain that control and data flow inscribes until control (or data) returns to the original invocation.
An ExecutionSession is a Framework Service responsible for registration and resolution of modules incorporating an application function.

## Implementation
Enterprise .NET systems often rely on runtime reflection, dynamic proxy generation, and tightly coupled service containers to enforce cross-cutting concerns (validation, state transitions, and multi-tenant protocol routing). Those approaches introduce startup latency, opaque stack traces, NativeAOT incompatibilities, and unpredictable memory overhead.  

Command.Integration.Framework replaces runtime magic with compile-time C# source generation and explicit session-scoped pooling:  

The framework is implemented as a compile-time, zero-emit .NET architecture for strongly-typed protocol workflows, stateful service pooling, and deterministic AOP interception.  

## Release Milestone (1.0.0-alpha.3)
Completely eliminated runtime System.Reflection.Emit and third-party dynamic proxy dependencies (Castle.DynamicProxy) in favor of Roslyn IIncrementalGenerator static proxies (StateProxyGenerator & EnvelopeProxyGenerator), isolated ExecutionSession micro-providers, and a lightweight custom finite state machine.  


## ⚡ Quick Start: Pure Domain Modeling

Define your business process purely in domain terms using clean C# interfaces:

```csharp
// 1. Define Pure Domain Contracts
public interface IRingingState : IFluentState { IConnectedState Answer(); }
public interface IConnectedState : IFluentState { ITerminalState Disconnect(); }

// 2. Configure the Process via the Client Bridge
var config = clientBridge.Configure<IRingingState>()
    .OnEntry( ringing => ringing.Answer() )
        .Execute( (context) => Console.WriteLine("Call answered successfully!") )
    .OnTransition<IConnectedState>( connected => connected.Disconnect() )
        .Execute( (context) => Console.WriteLine("Call disconnected.") );

// 3. Drive the Execution Engine
// The framework coordinates lookups, loads the tracking components from context,
// and runs the flat Stateless machine loop completely crash-free.
```

---

## 📈 Micro-Benchmarks (Alpha Baseline)

• 100% Compile-Time Proxy Generation (Zero Runtime Emit): Roslyn incremental generators synthesize strongly-typed StaticProxy fluent state tokens and EnvelopeProxy interception wrappers directly into consumer assemblies—giving full IDE visibility, NativeAOT/trimming readiness, and zero dynamic assembly emit overhead.  

• Protocol-Driven Fluent State Machines: Business workflows are modeled as strongly-typed C# state interfaces (IState). Invalid state transitions are prevented at compile time by the C# type system and verified at runtime by a lightweight, zero-dependency finite state machine.  

• Isolated ExecutionSession & ServicePool Architecture: Each execution boundary builds a self-contained micro-provider with pre-warmed stateless facades (~1.78 µs resolution) and keyed ServicePool leases for stateful bridges and interception gateways.  

• Declarative AOP Validation & Interception: Cross-cutting validation rules (IModuleValidationRule<TModule>) are compiled once during session priming and enforced transparently through EnvelopeProxy -> InterceptionGateway without polluting domain handlers.  

Performance Benchmarks (v1.0.0-alpha.3)  

Benchmarked end-to-end on .NET 10 using BenchmarkDotNet against the full PhoneCallSample domain workflow—exercising ExecutionSession facade lookup, ServicePool leasing, ClientBridge fluent state transitions, ServiceBridge workflow routing, CallbackCoordinator event dispatch, and ISubscriptionEnvelopeProxy runtime validation interception (zero mocks or simulators).  

|Benchmark Scenario    |Description  |Mean Latency  |Error  |StdDev  |Gen0  |Allocated|
|:---|:---|:---|:---|:---|:---|:---|
|LNoSequence	|Pre-warmed facade lookup & keyed IClientBridge pool lease	|1.780 µs	|0.0364 µs	|0.1075 µs	|0.3128	|1.28 KB | 
| LEmptySequence (OnlyTerminal)	| Single terminal invocation (Start<IOffHook>().End())	| 27.895 µs	| 0.5569 µs	| 0.5209 µs	| 6.7139 | 27.46 KB |
| LSequence of OneNonTerminal | Single state transition + terminal completion | 46.670 µs | 0.6626 µs | 0.5533 µs | 11.4746 | 47.25 KB |
| LSequence of Seven NonTerminals | Full 7-transition protocol + domain handler + EnvelopeProxy validation | 168.849 µs | 3.1847 µs | 2.9789 µs | 40.0391 | 164.46 KB |


Key Takeaways from the Data

• Sub-2 Microsecond Session Leasing: Resolving pre-warmed facades and leasing a configured IClientBridge takes 1.78 µs (1.28 KB).  

• ~18.8 µs Per State Transition: Each fluent state transition across ClientBridge -> ServiceBridge -> StateMachine -> CallbackCoordinator adds just ~18.8 µs (~19.8 KB), scaling linearly across multi-step protocols.  

• ~5,900+ Full End-to-End Workflows/sec per Core: A complete 7-step protocol execution with live EnvelopeProxy validation interception completes in 168.85 µs (0.17 ms) with zero Gen1/Gen2 GC collections.  

Sponsorship Roadmap & Vision

Your sponsorship directly accelerates the path from 1.0.0-alpha.3 to a production-ready 1.0.0 release:  
1. Roslyn Compile-Time Analyzers (CIF001+): Static diagnostics enforcing architectural invariants at build time (e.g., single validation rule configuration per facade, state graph reachability checks).
2. State Management & Pool Reclamation Subsystem: Deterministic lifecycle reclamation and memory compaction for high-concurrency, multi-tenant environments.
3. Async Workflow & Cancellation Support: Native ValueTask/Task fluent state transitions and async interception pipelines.
4. NuGet Packaging & buildTransitive Analyzer Integration: One-command installation (dotnet add package Command.Integration.Framework) with automatic Roslyn generator wiring for consumer projects.

---

## 🤝 Contributing & Sponsorship

We are currently stabilizing our **composite state event configurations** and refactoring our error boundaries. 
* Review our `ARCHITECTURE.md` to see detailed blockless switch layouts.
* To contribute or submit optimizations, check out `CONTRIBUTING.md`.

*Support development:* If this zero-allocation decoupling architecture helps solve high-scale processing problems in your infrastructure, consider becoming a project sponsor!

------------------------------
