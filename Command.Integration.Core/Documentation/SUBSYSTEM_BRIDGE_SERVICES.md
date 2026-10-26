# 📄 Subsystem Specification: Bridge Services Subsystem
## 1. Purpose
The general condition in which the framework deploys the subsystem in action arises from the 
need for a client module to execute an external operation the outcome of which takes a span 
of multiple mini-operations the client needs to invoke on the target module. The underlying 
reasons why the target module  requires as sequence of interaction could be generalized in 
the behavioral model governed by the following rules:
- The module has well defined, discrete states that can be classified as terminal and 
non-terminal states
- Terminal are at which the module is capable of producing a predetermined outcome and the 
can not be made to change its state any more
- NonTerminal state is an intermediate state that has to be changed for the module to attain
a terminal state
- An appropriate mini-operation, potentially with payload, transitions the module from its 
current state the next state  

This behavioral model is called a finite state machine.  
Such a complex interaction of a module is one of the situations the framework is designed to 
resolve. The issue being that the module is required to know the workings of another module 
breaking down the principle of isolated concern. The bridge subsystem is the foundation over
which the framework builds a solution in which an external operation remains a single operation 
that the client module's façade can not tell it apart from the internal operations. 

___

## 2. Structure
The subsystem consists of a highly cohesive set of modules that are responsible for 
operations over their respective designated domain:

1. **BridgeBuilder** module is responsible for the construction of the metadata required to 
configure the bridge modules to perform operations specific integration services associated with
the client and its target module. Among other details, the metadata represent the integration 
protocol that the client module is to follow in order for the framework to be able to execute the 
external operation. Note that the protocol is defined in terms of the highest level of abstraction
leading to the complete disassociation of the client module from the target.  

2. **ClientBridge** module is responsible to orchestrate, on behalf of the client, the execute the 
client's protocol. In the end of the protocol execution process a sequence of "transitions" that 
will ultimately be feed to the target module  

3. **ServiceBridge** module deploys a full-fledged finite-state-machine to replay the sequence of 
"transitions" produced by the client bridge orchestrated process. In the course of the replay the 
service bridge (more precisely the underlying FSM engine) emits events the target module will 
listens and react to by changing its state until it reaches a terminal state.  

4. **CallbackCoordinator** module is a complete event publish-subscribe system that enables the 
framework disassociate the target module from concerns associated with the client and the bridge.
The service bridge is just one of the possible event publishing modules that disseminate events. 
The target module is also just one of the possible modules that subscribe to one or more events. 
The callback coordinator is responsible for the management of subscriptions and, when an event 
is published invoke the delegate subscribed for the event.  

5. **ServiceBridgeTerminal** module represents designed for the service bridge to delegate the 
task of produce the outcome associated with the terminal state the playback of client-bridge 
transitions inevitably arrive to. This is the explicit point of the framework where the target
module is hooked to respond to the client module's request. The service bridge terminal is an 
abstraction of the server side protocol the target module is required to comply to for the 
framework to execute its responsibility to maintain an environment around both the client and 
the target modules. Each terminal state of the client protocol has to be matched with the 
appropriate service bridge terminal

6. **ClientAgent** module is responsible, when it is needed, to execute the client protocol to 
produce the sequence of transitions that will be captured by the client bridge and ultimately 
be replayed by the service bridge. When the client module state contains all the payload regulated 
by the protocol, the role of the client agent is played by the client itself. Other wise when
the protocol demands more payload than that can be supplied with the client module's state, It 
requires a module that has access to the client module's state and is capable of producing the 
remaining payload. If there is nothing in the client module's state that can be used to satisfy
the client protocol the framework needs to intercept the call to the target module's operation,
through a strategic proxy to respond to the client's request.

```mermaid
classDiagram
	direction TB

	%% Module Interface Definitions
	class IClientBridge {
		<<interface>>
		+Start~TStartState~() TStartState
		+CaptureTransition(MethodInfo method, object?[] arguments) object? 
        +CaptureTerminalTransition(MethodInfo method, object?[] arguments)
    }

	class IServiceBridge {
		<<interface>>
		+Process(IDataChannel<FSMInput> channel) FSMOutput
	}

	class ICallbackCoordintatorInternal {
		<<interface>>
        +Dispatch(MethodCallExpression methodCall, object?[] payload)
    }

	class IServiceBridgeTerminal {
		<<interface>>
        +Build()
        +Build<TTerminal>() TTerminal
        +Create<TValue>() TValue
    }

	class IBridgeBuilder {
		<<interface>>
		+CreateModule(string ModuleName) IBridgeBuilder
        +Create~TStart~(DiscoveryOption option, int maximumSequenceLength = 10)
		+Guard(Func~bool~ condition) IBridgeBuilder
        +ConfigureState<TInterface>() IBridgeStateBuilder~TInterface~ 
        +ConfigureTransition() IBridgeTriggerBuilder
		+Create~TStart~() IBridgeBuilder
        +AddNonTerminal~TInterface~() IBridgeBuilder        
        *AddTerminalState~TData~() IBridgeBuilder
        +AddTerminalState() IBridgeBuilder
        +SetMaximumSequenceLength(int maximumSequenceLength) IBridgeBuilder
	}

	%% Relationships and Structural Layout
	IClientBridge ..> IServiceBridge
	IServiceBridge ..> ICallbackCoordintatorInternal
	IServiceBridge ..> IServiceBridgeTerminal

```
Diagram 1 Subsystem Structure

___

## 3. Principle of Operation
The process the bridge subsystem orchestrates consist of following major steps:

A. **Initialization Step**  
	*  An initialization action activates the client protocol using BridgeBuilder module. In a 
	typical initialization scenario the protocol would have been established by defining a 
	fluent interface system. The starting state of the system is passed to 
	`void Create<TStart>(DiscoveryOption option, int maximumSequenceLength = 10)` method of the
	bridge builder method.  
	
	* A call to `void CreateModule(string ModuleName)` is made to specify the corresponding target 
	protocol. The service bridge uses this  setting to resolve the appropriate set of 
	ServiceBridgeTerminals

B. **Protocol Execution Step**  
	* A client agent will use the Build configurable module factory, with the appropriate 
	Configurator to acquire a ClientBridge, configured with the desired protocol.  
	* The client agent invokes the sequence of operation, from the protocols fluent system, to a 
	terminal call that produces the desired outcome. The IClientBridge methods :
	`TStartState Start<TStartState>()` and `object? CaptureTransition(MethodInfo method, object?[] arguments)`
	are involved in ensuring the flow that maintain the required call chain
	* The client bridge creates the appropriate target-less proxies, while recording the 
	associated transitions  

C. **Transition Replay Step**  
	* When the last call of the chain is detected the client bridge uses the Build configurable
	module factory and the appropriate Configurator to acquire a ServiceBridge, configured with 
	the client and target protocols  
	* The client bridge then calls the `FSMOutput Process(IDataChannel<FSMInput> channel)` of 
	the service bridge
	* The service bridge performs the transitions recorded in the input sequence on the underlying
	FSM engine  
	
	* As each transitions is performed the service bridge dispatches a set of events to the 
	Callback Coordinator  

D. **Handling the Terminal State**  
	* All sequences end with a terminal state. If the underlying FSM engine rejects a transition, an exception 
	occurs including with handling of events the process is terminated with an exception returned to the ClientBridge
	* If the final state in the sequence is recognized as terminal the appropriate ServiceBridgeTerminal is is activated
	the appropriate Build operation is invoked
	* The terminal would interact with the target module to produce the required outcome  
	
	* If the terminal state is associated with return type the terminal will return the value produced by the target module

```mermaid
sequenceDiagram
	autonumber
	actor ClientAgent as System Client
	participant ClientBridge as IClientBridge (ClientProtocol)
	participant Proxy as Interceptor Proxy
	participant ServiceBridge as IServiceBridge (ServiceProtocol)
	participant Mediator as ICallbackCoordinatorInternal (Mediator)
	participant Terminal as IServiceBridgeTerminal (Terminal)

	ClientAgent->>ClientBridge: Start~TStartState~()
	Proxy->>ClientBridge: CaptureTransition(MethodInfo, RawValues)
	ClientBridge-->>Proxy: object (NextProxy)
	Proxy->>ClientBridge: CaptureTerminalTransition(MethodInfo, RawValues)
	ClientBridge->>ServiceBridge: Process(TransitionChannel)
	loop For each transition in the FSMInput channel
		alt Scenario A: Tranisiton to NonTerminal
			ServiceBridge->>Mediator: Dispatch(MethodCall, Payload)
		else Scenario B: Transition to Terminal
			ServiceBridge->>Terminal: Build~TTerminal~()
			Terminal-->> ServiceBridge: (TerminalObject)
		end
	end
	ServiceBridge-->>ClientBridge: (TerminalObject)
	ClientBridge-->>ClientAgent: (TerminalObject)
```

## 🧱 Appendices: Subsystem Component Breakdown

### 1. BridgeBuilder (The Metadata Architect)

• Role in the Graph: Operates as an initialization factory.  
• Concrete Responsibility: It constructs the raw configuration maps and validation constraints that define the fluent protocol topology. It binds the abstract client-side states directly to the target protocol assembly signatures calculated by the NameService.

---
### 2. ClientBridge (The Recording Interceptor)

• Role in the Graph: Acts as the entry-side pipeline wrapper.  
• Concrete Responsibility: It materializes targetless, fluent proxies to intercept the client’s call chain mid-flight. It transforms method call expressions into an ordered data stream (IDataChannel<FSMInput>) without triggering any actual domain business logic.

---
### 3. ServiceBridge (The FSM Replay Engine)

• Role in the Graph: The execution manager of the cascade path.  
• Concrete Responsibility: It processes the FSMInput channel by feeding the recorded transitions into an internal Finite State Machine engine. As it steps through each non-terminal state, it translates the raw data payloads into decoupled system notifications.

---
### 4. CallbackCoordinator (The Event Fabric)

• Role in the Graph: The system-wide Publish-Subscribe bus.  
• Concrete Responsibility: It completely isolates target modules from the bridge engine. It manages multi-point registrations and handles the safe execution of subscribed delegates (IDispatch) whenever the ServiceBridge broadcasts state transitions.

---
### 5. ServiceBridgeTerminal (The Boundary Handoff)

• Role in the Graph: The terminal leaf node of the graph.  
• Concrete Responsibility: Once the replay engine reaches a terminal state, this component intercepts control to instantiate, configure, and invoke the final operation on the target module—safely returning the final output back up the execution chain.

---
### 6. ClientAgent (The State-Payload Synthesizer)  

• Role in the Graph: The fallback proxy controller.  
• Concrete Responsibility: It acts on behalf of the client module to pull missing runtime arguments out of the environment when the module's internal state cannot completely satisfy the requirements of the active integration protocol.
