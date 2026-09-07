# Configuration
## All States of FSM
There are two global events that are fired in association with transition form one state to an other  
- OnTrasitioned event occurs when the machine has transitioned to the destitination state  
- OnTransitionCompleted event occurs after the statemachine transition to thed destination state  
and all the OnEntryFrom etc methods have been invoked.

The client can register action delegates to be invoked when these events occur. Registration is made  
on the state machine itself 
> ### How to  register action delegate to the system 
> You need an instance of a StateMachine object. You can create one using its constructor  
```	
	var phoneCall = new StateMachine<TState,TTrigger>(State.OffHook); 
```  
> Then on the SM instance call the OnTransitionCompleted method with the desired action handler  
 In the example below we use an empty (do nothing) action handler  
```
	// for Transitioned
	phoneCall.OnTransitioned((transition) => {});

	// or for the TransitionCompleted
	phoneCall.OnTransitionCompleted((transition) => {});
```  

## A state of FSM  
There are several events associated with states. Based on how they are triggered state events are 
are classified in three categories:
- Current state events,
- Trigger event  

## Current State
Such events occur in response to external actions on the current state.  
- OnActivate - occurs when the client calls the  Activate method of the machine. All action handlers 
configured on the current state are invoked
- OnDeactivate - occurs when  the client calls the Deactivate method of the machine. All action handler
configured on the current state are invoked  

Here is how handlers to these event are registered
> You need an instance of the SM and usually in the same fluent statement sequence as the introduction 
of the state  
```
	// segment in which the phoneCall instance  has been created
	...
	
	// The input language model is a subset of values from a selected type. enum, int, string ... 
	// When this method is called for the first time the SM registers it as one of its state
	// Subsequen calls applies to this state
	phoneCall.Configure(state) 
		.OnActivate(() => {})		// or any action delegate of desire
		.OnDeactivate(() => {});	// or any action delegate
```
## Trigger Events
Such events occur as a result of a transition being fired. In response to this action (with the specified 
transition) the machine enters in protected (from any other firing action) and undergoes a transient process. During this 
it exits the departure state and triggers the majority of state events before it settles into the destination state. The majority of state events occur during this process.
- OnExit - triggered at the departure state
- OnExit - with indication of the transition's trigger
- OnEntry - triggered at the destination state
- OnEntry - triggered with the transition info at the destination state
- OnEntryFrom - triggered with the transition info
- OnEntryFrom - triggered with payload of upto 3 arguments  

The delegates registered with OnEntry are dependent on the destination state and any trigger would cause thei 
invocation. On the other hand, delegates registered with OnEntryFrom events are invoked only by the specified

Here is how handlers to these event are registered
> You need an instance of the SM and usually in the same fluent statement sequence as the introduction 
of the state  
```
	// segment in which the phoneCall instance  has been created
	...
	
	phoneCall.Configure(destinationState)
		.Permit(trigger) // one of the permit overloads

		// any trigger causes the invocation of the delegate
		.OnEnter(() => {})

		// any trigger causes the invocation of the delegate, 
		// the delegate can investiage, the associated transition
		// is passed along with the invocation.
		.OnEnter((transiton) => {})	

		// only the specified trigger can cause the invocation
		// of the delegate, the associated transition is provided
		.OnEnterFrom(trigger, (transiton) => {});

		// only the specified trigger can cause the invocation
		// of the delegate, the associated transition is provided
		// the Fire<Arg0, .., ArgN> that caused the trigger has upto
		// N=2 argument typed set of data as payload data
		// this set would be passed along with  the invocation
		.OnEnterFrom(trigger, (transition) => {}) 

		// the OnExit events are targeted to the departure states
		// their invocation follows the respective entry event delegates
		.OnExit(()=>{})
		.OnExit((transition)=>{});

```


