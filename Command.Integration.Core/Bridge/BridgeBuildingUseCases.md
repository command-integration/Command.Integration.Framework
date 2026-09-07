        # The Bridge Usecases  
        ## Intoduction  
        In Bridge system interfaces are used as states and their methods are used as triggers
        for transitioning between each other. In Stateless language states are of Type type
        and tringers are of MethodCallExpression types. For interface to be usefull for the
        purpose they have to be linked with each other by defining methods returning the type 
        of an interface linked (as destinaation to a transition). In this regard interfaces of
        the same FSM input language create a connected graph, with one of them designated as 
        the start non-terminal state. Terminal are induced by an action method (returning void)
        or the returned type  doesn't belong to  the input language  

        Discovery of input language is the proces in which, given a start-state we walk through
        all the next states (interfaces) by following the methods of the predeeding one. When 
        the return type of a  method is not an interface the path terminates (and the  type is
        identified as at terminal state  

        The system automatically defines the void terminal as alanding for inalid transision  

        A use-case starts with a call to one of the CreateXXX methods  

        - CreateWithStartState<TInterface>
        - CreateWithNonTerminalStates<TStart, TNonTerminal>
        - CreateWithNonTerminalStates<TStart, TNonTerminal1, TNonTerminal2>
        - CreateWithNonTerminalStates<TStart, TNonTerminal1, TNonTerminal2, TNonTerminal3>
        - CreateWithNonTerminalStates<TStart, TNonTerminal1, TNonTerminal2, TNonTerminal3, TNonTerminal4>
        - CreateWithNonTerminalStates<TStart, TNonTerminal1, TNonTerminal2, TNonTerminal3, TNonTerminal4, TNonTerminal5>

        > The default option for discoving the  remaining states is None, which means these are the
        > only states of the system. The remaining options are 
        > - Complete: all linked non-terminals and terminals
        > - OnlyNoneTerminals: the remaining non-terminals are discorved
        > - OnlyTerminals: the remianing terminals are discoverd

        ## Complete Flow 
        1. Create the scope
        2. Identify the start, non-terminal and terminal states of the bridge
        3. return this instance of the builder for the client to make the next step
        3.1  client calls configure with a state
             pending ... (1) validate if the state belongs to our FSM
        3.2  determine if the state is terminal and non-terminal, resule the
             appropriate service, resolve it and call its instance to the client
        4.1   if non-terminal, client calls Permit (or one of the state's call back
             methods, else if terminal Permit is not available
        4.1.1  client calls Permit, by indicating which transition to follow
             (one of the methods of the interface we are using as state)
        4.1.2  state builder returns an instance of a trigger builder object
        5    client calls InternalXXX, DynamicXXX, SubstateXXX methods
             XXX could be empty or AndBuild (indicates that client desires to
             set guards to the selected transition. Otherwise configuring the
             transition has completed
             pending ... (1) separating guard configuration is not yet done
        5.1  if guard configuration is not indicated trigger builder puts
             the transition configuration to the context and returns
             a statebuilder instance.
        5.2  client repeat steps 4.1 with a different transition
        4.2.1 client calls one of state configuration methods (OnEntry, OnExit)
        4.2.2 state builder accumlates the required configuration and returns
             itself
        4.3.1 client calls build
        4.3.2 state builder assembles a StateConfigurationData, stores it to the 
             context and returns the bridge builder
        6.   Client Repeats steps from 3.1 until all the desired states are configured
        4.2  if terminal, client proceed with 4.2.1
        7.   client calls build on bridge builder
        7.1  bridge builder resolves an IBridge service, using the product factory
             calls its configure method and returns it as a prouct
        8    use-case completes, scope is disposed
