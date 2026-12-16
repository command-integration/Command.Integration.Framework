# Contributing to Command.Integration.Framework

Thank you for your interest in contributing to **Command.Integration.Framework**! This guide outlines our architectural invariants, local build/benchmark setup, and pull request workflow.

---

## 🏗️ Core Architectural Rules

Before submitting code, please review the [Technical Overview](TechnicalOverview.md) and ensure your changes preserve these foundational invariants:

1. **Zero Runtime Emit / Reflection-Free Hot Paths:**
   * Do **not** introduce `System.Reflection.Emit`, `Castle.DynamicProxy`, or uncached `MethodInfo.Invoke` / expression compilation on execution hot paths.
   * Proxy synthesis belongs strictly in our compile-time Roslyn `IIncrementalGenerator` engines (`StateProxyGenerator` and `EnvelopeProxyGenerator`).
2. **Strict Separation of Concerns:**
   * **`IState`:** Pure, targetless protocol abstractions synthesized into `*StaticProxy` tokens—never implemented by concrete module classes.
   * **`IModule` (Façade) Interception:** Dedicated to external contract enforcement (e.g., `IModuleValidationRule<TModule>`).
   * **`IOperationHandler` Interception:** Dedicated to execution cascade sequencing and atomic state governance.
3. **One Validation Configuration Per Façade:**
   * Each `IModule` façade interface may have at most one `IModuleValidationRule<TModule>` configuration class.
4. **Isolated `ExecutionSession` Boundaries:**
   * Stateless façades are pre-warmed once during session initialization; stateful components (`ClientBridge`, `ServiceBridge`, `InterceptionGateway`) must be leased via keyed `ServicePool` instances (`SessionLeaseKey`).

---

## 🛠️ Local Development & Testing

### Prerequisites
* **.NET 10 SDK** (or newer)
* Visual Studio 2022 / JetBrains Rider / VS Code with C# Dev Kit

### Build & Run Tests
```bash
dotnet restore
dotnet build -c Release
dotnet test -c Release
```

### Run End-to-End Benchmarks
All performance-sensitive changes to `ExecutionSession`, `ServicePool`, `StateMachine`, `Workflow`, or Roslyn generators should be verified against the full-stack `PhoneCallSample` BenchmarkDotNet suite (zero mocks/simulators):

```bash
cd Command.Integration.Framework.Benchmarks
dotnet run -c Release
```

*(Note: Because `dotnet build` caches Roslyn generator outputs in `obj/`, run `dotnet clean` if you modify `Command.Integration.Generators` and want to verify fresh source generation in consumer projects.)*

---

## 🔀 Pull Request Workflow

1. **Fork & Branch:** Create a feature or fix branch from `main` (e.g., `feat/cif001-duplicate-rule-analyzer` or `fix/pool-lease-reset`).
2. **Focused Commits:** Keep commits scoped to a single subsystem (`Core`, `Environment`, `Generators`, `StateMachine`, `Workflow`, `Validation`, or `PhoneCallSample`).
3. **Verify Benchmarks & Tests:** Ensure all unit/integration tests pass and include before/after BenchmarkDotNet results (`Mean` and `Allocated`) if touching hot execution paths.
4. **Open a Pull Request:** Reference any related issue and describe how your change aligns with the `v1.0.0` roadmap.

---

## 💖 Sponsoring Development

If **Command.Integration.Framework** brings value to your team or architecture, consider backing full-time development toward `v1.0.0` via **[Open Source Collective](https://opencollective.com)**.
