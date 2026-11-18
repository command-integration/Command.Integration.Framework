# 📄 Subsystem Specification: Environment Services Subsystem
## 1. Purpose
The Environment is what the Command.Integration.Framework surrounds a domain centric module
with so that the module is never concerned with what happens outside of its context. The 
Environment Services Subsystem is designed to coordinate the initialization and interaction 
of the resources deployed to create the appropriate environment. In general it creates the 
conditions for these resources, and the domain modules to be able conduct the processes and 
operations they are responsible for.

The design leverages the internal organization of the modules, to intervene and provide the
support the module needs to function. Namely the façade as the singular point of entry, the
context as the module's state guardian, and the handlers as experts for the production of 
the new state of the module and output of the underlying operation module operation.

The core mechanism for intervention is based on Aspect Oriented Programming (AOP) Paradigm 
involving fit-for-purpose proxies and interceptors (courtesy of the Castle Project).

---
## 2. Structure
The subsystem consists of highly cohesive set of modules that are responsible for operations
over their respective designated domains:

1. **EnvironmentConfiguration** is the module responsible for the orchestration of the 
application initialization process. It makes sure that all the resources required for the 
creation of module environments are loaded and ready for highspeed flow of the processes and 
operations of their responsibility. It defines the logic for stacking the resources in 
Interception Pipeline.

2. **EnvironmentContext** serves as entry point for assembling on demand a modules environment.
It is injected to module contexts which require services outside of the module's contextual 
boundary. When a module element requests and external module, the environment context serves
as IoC container's dependency provider and makes certain that the requested module has the 
necessary (as determined by th EnvironmentConfiguration) proxies are put in place for the 
module to function properly. Note that EnvironmentConfiguration and EnvironmentContext share
the same context. This means these are just two facades of the same module, that wears them 
in different occasions.

3. **PurposeProxyGenerator** is the core module for the creation of the conduit for 
the frameworks interventions in Aspect Oriented Programming fashion. The client 
(mostly an EnvironmentContext) requests a proxy be generated on a target service for a specific
purpose (InterceptionType) the generator creates the proxy with a set of interceptors designated
for the requested purpose.

4. **Interceptor** these are implementations of the Castle's IInterceptor with services, 
determining the purpose of interception, injected by the IoC container. In general each 
environmental service rendered by the framework is associated with an interceptor

```mermaid
classDiagram
	direction TB
	class IEnvironmentConfiguration {
		<<interface>>
		+ConfigureValidation()
	}

	class IValidationConfiguration {
		+GetConfiguredModules() IEnumerable~Type~
	}

	class IEnvironmentContext {
		<<interface>>
		+GetModule~TModule~()
        +GetModule(Type moduleType) object
	}

	class IPurposeProxyGenerator {
		<<interface>>
        +Generate~TInterface~(TInterface target, InterceptionType purpose) TInterface
        +Generate(Type interfaceType, object target, InterceptionType purpose) object
	}

	class ValidationInterceptor {
		void Intercept(IInvocation invocation)
	}

	class IValidationRule {
		<<interface>>
		+IsValid(MethodInfo method, object?[] arguments)
	}

	IEnvironmentConfiguration --> IValidationConfiguration
	IEnvironmentContext --> IPurposeProxyGenerator
	IPurposeProxyGenerator ..> ValidationInterceptor
	ValidationInterceptor --> IValidationRule
```
---

## 3. Principle of Operation
The Environment Services deployment process has two distinct phases initialization and 
provisioning phases. The initialization phase is triggered when the hosting environment
deploys the application powered by the framework. It concludes when all such resources are
loaded and ready for them to be linked to a module's environment.
The provisioning phase is triggered when a module requests access to another module. the phase
completes by building the necessary environment around the requested module, if this has 
not yet been done. The following sequence diagram present the detail of these phases.

```mermaid
sequenceDiagram
	autonumber
	actor Client as System Client
	participant EConfiguration as IEnvironmentConfiguration (eConfig)
	participant VConfiguration as IValidationConfiguration (vConfig)
	
	Client->>EConfiguration: ConfigureValidation()
	EConfiguration ->> VConfiguration: GetConfiguredModules()
	VConfiguration -->> EConfiguration: IEnumerable~Type~ (TypesConfiguredForValidation)  
```
Diagram 2 Initialization Phase Sequence

```mermaid
sequenceDiagram
	autonumber
	actor Client as Client Module
	participant EContext as IEnvironmentContext (eContext)
	participant Proxy as IPurposeProxyGenerator (proxy)
	
	Client->>EContext: GetModule~TModule~()
	alt Case 1: No environment service configured for the Module
		EContext -->> Client: TModule  (plain service implementation returned)
	end
	alt Case 2: validation service is configured for the Module
		EContext ->> Proxy: Generate~TModule~(module, InterceptionType.RequestValidation) 
		Proxy -->> EContext: TModule (proxy with validation interception)
		EContext -->> Client: TModule (proxy)
	end
```
Diagram 3 Provisioning Phase Sequence

---

## 🧱 Appendices: Subsystem Component Breakdown

### 1. IEnvironmentConfiguration

• Role: Environment Services Initializer.  
• Responsibility: Coordinate the identification of environ service deployment agents; loading
and verification of readiness of environment services.

---

### 2. IEnvironmentContext

• Role: External Module Provider.  
• Responsibility: It serves as wrapper to an IoC container provides the requested service 
implementation wrapped with proxy of different purpose interceptors.

---

### 3. IPurposeProxyGenerator

• Role: AOP Master
• Responsibility: Given the specified purpose of intervention it creates a wrapper 
around the given concrete implementation a proxy with a pipeline of fit-to-purpose 
pipeline of interceptors

---

### 3. Interceptors

• Role: Hook for Environment Services to process intercepted calls before it hits the target.  
• Responsibility: Interceptor is injected with Environment Service façade element. The 
is responsible to forward intercepted calls to the service before it proceeds down the 
interception pipeline

---
