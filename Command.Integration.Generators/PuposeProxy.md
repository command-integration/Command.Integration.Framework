# Purpose Proxy
---
Purpose proxy (***you can suggest an appealing term for the Purpose Proxy concept***) is a wrapper for an implementation of a service interface. It intercepts any call to the service's operation before it hits the target. It forwards the call to an other component, and based on the result this component returns it resumes the call to the intended target and forwards the returned value (if any) or simply calls an action delegate of the component before control is returned to the method that initiated the operation.

So far, we have 2 operational purposes (1) DataFlow - demonstrative, (2) Validation.
1. **DataFlow Interception** represents capturing the payload for any downstream logging or analysis purposes. The component that implements the DataFlow interception could be defined as a module using our Data Service to capture the payload into a specific DataChannel.
2. **Validation Interception** represents an implementation of a Validation Gate that allows the call to hit the target only if it is valid. 
3. **Upcoming Evolution** Most of the framework's domain envelop illusion will be implemented using this mechanism. We already have implemented the Bridge and Validation services through proxy based Aspect Oriented Programming (AOP).

## Principle of Operation
The purpose proxy mechanism is based on 2 interfaces (no constraint like IState in the target-less proxy of the client bridge protocols)
1. **The Target Interface** defines the scope of the purpose proxies. Any implementation of the target interface will be wrapped with the purpose proxy.  
 
2. **The Purpose Proxy** intercepts the call and forwards it to the general purpose processing engine interface. If the engine permits resumption of the call, the proxy forwards the call to the target's implementation (the wrapped object).  

3. **The General Purpose Processing Engine Interface** (***Please define a better term for this mouthful noun phrase***) represents an interface to strategy behavioral design pattern implementations. In a straight forward strategy implementations conduct single operations (like payload capture or validation). In the more complex implementations the engine represents a routing gateway to a workflow with sequences of individual processing operations.
