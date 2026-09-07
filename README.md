# INTRODUCTION

Validation is an operation of verifying if an input is acceptable. An input, in this context, is data associated with an event 
occurring outside the system. The system is designed to listen to the event and acquire the data associated with it. The need
to ensure that the input is as expected generally arises from the need for protecting the integrity of the system. We use the term
**subject** to refer to an input that requires validation. Validation involves the data type of the subject (designate by **Subject**)
and a set of assertions made on it.

More precisely, **Subject** (S) is the set of all the possible input under consideration. The set of assertions is a description of 
a logical function (f) defined on S and mapping each element of S to the set V = {true, false}.

![ValidationFunction Definition](./images/ValidationFunction.png)

The problems the offered validation framework is designed to tackle are:
1. Given any Subject and any criteria for any instance of the Subject to satisfy to be deemed valid, how to identify a process for
expressing, in a declarative manner, the validation function stated above
2. Provide an efficient algorithm for evaluating this function on any instance of Subject to conclude if the instance is valid or not
3. Identify a set of basic general logical functions that are defined on primitive data types and standard generic sequences, such that
a validation function on any Subject could be expressed as some compound function of these basic functions.

We call a basic logical function, defined above, a **validation rules**. The data type on which a validation target is defined is
referred to as **TTarget**. Here is a precise definition of a validation rule: 

Let **TTarget** (T) is a set of all the possible values of a primitive datatype (standard sequence of a given type). A **validation rule** 
is a logical function (t) defined on T and mapping each element of T to the set V = {true, false}.

![BasicValidationFunction Definition](./images/BasicValidationFunction.png)

For all practical purposes any **Subject** can be defined as a DTO (data transfer object) in a POCO form. In this case if  {T1, ..., Tn}
is the set of all properties defined in the **Subject**, there exist a set of surjective functions {p1,...,pn} defined on **Subject** 
with each function pi projecting any element of S to an element of Ti.

![TargetTransformer Definition](./images/PriojectionFunction.png)

We call the projections p_i **target transformers**. Let f be any validation function on S (i.e., any **Subject**). 
We can define the set of validation functions as:

![ValidationDecompositionFunction Definition](./images/ValidationDecompositionFunction.png)

Note that the above equation represents a decomposition of the validation function f on S to the set of functions {p1,...,pn}
which are defined on a less complex data types Ti. In general a recursive decomposition of validation functions would lead to
**TTarget** sufficiently simpler to apply **validation rules**. The problem of designing a general purpose validation algorithm
boils down to creating tree-like data structure, referred to as **validation tree**, in which leaves represent **validation rules** 
attached to edges representing basic **TTargets**. Nodes of the tree represent a set of **target transformers** associated with each
of the branches referred to as **validation target** radiating out of the node.

We would follow the following conventions to simplify the decomposition algorithm.

At any level of decomposition if T_i's image under h_i is {true} we can drop the branch associated to it. Example: Let **Subject** is: 
```
record Person(string Name, string Gender, int Age);
```
Let valid subjects be only persons with some name and age >=18. Since any person with any Gender (including null, string.Empty) 
a **validation tree** that does not contain any branch with Gender=p(Person) would be an adequate expression of the 
validation function.

Sometimes it is impossible to define a well defined  **target transformer** (projection) from a **Subject** to a **TTarget**.
In the above example, since the primitive type ``int`` has no definition for null, any projection Age=p(Person) fails for null value of
Person. We overcome such constraints by defining context dependent values (for example int.MinValue) as null value and create 
a **target transformer** function mapping null value to the specific value. In order to maintain the generality of a **validation rule**
we use a utility function **target provider** identifying the selected value as null. A **validation rule** would query the **target provider**
to properly handle the validity of a target which is recognized as null value.

Similar reasoning applies to a **TTarget** value/instance being empty.

In cases when the target of a validation rule is ordinal and the validation rule is based on comparison, **target provider** is used
to encapsulate an IComparer object, which could be a custom implementation configured on **target provider** rather than the **validation rule**.

## MVALIDATION FRAMEWORK
The validation framework is designed as a system of generic interfaces and subsystems to solve the validation problem as 
stated in the introduction section. Additionally the framework addresses specific usability and maintainability issues.

Essentially the validation operation is concerned with the compliance of a subject validity conditions. The framework extends
compliance by providing diagnostic information on which target in the validation tree has failed to comply to which validation rule.

While initially (during development stage) a client program uses the fluent interface of the framework to build a validation tree
in a production environment a validation tree could be loaded from persisted state. This allows the hosting organization to 
maintain a validation function independent of application.

The following diagram shows a clients view of the framework. In subsequent sections of the document we shall provide a
detailed presentation of subsystems supporting the framework.

![High level view of the Framework](./images/MValidationFramework.png)

### Framework Organization
From the client application's highest level view, the framework consists of the ``IValidator<Subject>`` and ``IValidationRule<TTarget>``. 
The ``ValidatorBase<Subject>`` class, a standard implementation of the ``IValidator<Subject>`` interface, is provided as direct access to 
the framework's functions. 

In a basic scenario a client validator class inherits from ValidatorBase. Then, in the constructor of the validator class, client
uses the fluent interface conveniently provided with ValidatorBase class to build the validation tree.

> Example: Let **Subject** is Person. The PersonValidator client class could be defined as follows:
```
    // defining the subject
    public record Person(string Name, string Gender, int Age);

    // client defined PersonValidation class
    public class PersonValidator : ValidatorBase<Person>
    {
        public PersonValidator() 
        {
            //the required person validation rule 
            On().WithNull(null).Compliance(ValidationRuleName.NotNull).Apply<Person>();

            //the required name validation rule
            On(p=>p.Name)
            .WithEmpty(string.Empty)
            .Compliance(ValidationRuleName.NotEmpty)
            .Apply<Person>();

            //the minmax age validation rule with minimum value of 18 and less than 65 years
            On(p => p.Age).Compliance(
                ValidationRuleName.MinMax,
                arguments => arguments
                    .Add(ArgumentName.MinimumValue, 18)
                    .Add(ArgumentName.MaximumValue, 65))
                .Apply<Person>();
            Build();
        }
    }

    ...
    // When the validator is needed to validate a person object
    [Fact]
    public void Example1()
    {
        // an instance of a person to validation
        var mrBond = new Person("Bond", null, 45);

        // an instance of PersonValidator
        var validator = new PersonValidator();
        var errors = validator.Validate(mrBond);
        Assert.Empty(errors);
    }

```
The overall operation of the framework consists of two modes. The first mode involves building the validation 
tree as described in the [introduction section of this document](./#introduction). The second mode involves evaluating the evaluation
function underlying the validation tree built in the building validation tree mode. The persistence requirement on the implementation 
of the framework imposes the separation of the metadata required to build the validation tree from its execution. This leads to the 
need for creating a separate data structure, referred to as the **context tree**, designed for the provision of context specific data to the execution of the validation tree.

> In upcoming iteration of framework development asynchronous execution of the validation tree will be leveraged to 
realize parallel execution of the tree to enhance the performance of execution.

The execution of the validation tree proceeds in a sequential manner. A visitor (based on the visitor design pattern) scans the validation
tree with the ultimate goal of reaching the leaves of the validation tree where the validation rules are attached. When ever the visitor
hops to a new target the visitor notifies the **context tree** that the context of execution being changed.

When a validation rule is visited, the validation visitor passes the context tree for the validation rule to extract data
essential for evaluating the underlying validation rule. 

The visitor extracts the current value of the target to be validated and passes it to the validation rule to evaluate it. If the target
doesn't comply with the rule the visitor requests the **validation error message handler** to parse the error message, which is cached 
inside the visitor. The visitor moves to the next validation rule leaf until all the rules are visited.

To realize The validation operation, as described above, it is required to delineate different concerns of the overall operation of validation
in different subsystems. Accordingly the MValidation framework is organized into 3 subsystems:
1. The context subsystem
2. The validation tree subsystem
3. The builder subsystem

### Context Subsystem
The context subsystem is the backbone of the framework where most of the elementary functions reside. Both the validation tree and 
the builder subsystems are dependent on the context subsystem for the implementation of core functions of the framework. The central concern the
subsystem addresses is gathering the metadata associated with the validation tree, organize access to the data as a state machine and provide
contextual data to its clients.

Additionally the subsystem conveniently supports validation error handling and implementation of a search strategy important for
navigation the validation tree and the context state machine, the sates of which are organized in a tree like structure reflecting 
the validation tree.

The subsystem consists of the following interfaces:
- ``IContextFactory``
- ``IValidationContext``
- ``IContextBuilder``
- ``IValidationErrorMessageHandler``
- ``IFindStrategy``

![Context Subsystem Component Diagram](./images/ValidationContextSubsystem.png)

Fig. 1 The context subsystem component diagram

The component ``ValidationContext<Subject>`` is a realization of the ``IValidationContext``, ``IContextBuilder`` interfaces. 
It serves as facade to the subsystem and context of the context state machine. The ``IValidationContext`` is designed
to service **visitor** and **validation rule** objects operating the execution the associated validation tree. On the 
other hand the ``IContextBuilder`` is designed to service **builder** objects in the course of building the validation tree
and the context state machine.

> Example: How the builder subsystem uses the context subsystem to build the context state machine. The person DTO presented
earlier on a demonstrated usage of the context subsystem
```
    [Fact]
    public void ContextSubsystemTest()
    {
        // create factory objects
        var contextStateFactory = new ContextStateFactory();
        var contextFactory = new ContextFactory(contextStateFactory);

        // create validation context
        var validationContext = contextFactory.CreateContext<Person>(Comparer<Person>.Default, [], [null]);

        // acquire context builder
        var contextBuilder = contextFactory.GetContextBuilder(validationContext);

        // initial state of the context is the root, rules are applied to Person
        contextBuilder.ApplyRule(ValidationRuleName.NotNull, "{PropertyName} is required.", []);

        // context state matching to Person.Name target is created
        contextBuilder.CreateContext(new ContextDTO<Person, string>("Name", p => p.Name));

        // changing the context to Person.Name target to apply the NotEmpty validation rule on it
        contextBuilder.SetPath("Name");
        contextBuilder.ApplyRule(ValidationRuleName.NotEmpty, "{PropertyName} is required.", []);

        // changing to context back to the root to create the context Person.Age
        contextBuilder.SetPath(string.Empty);
        contextBuilder.CreateContext(new ContextDTO<Person, int>("Age", p=>p.Age));

        //changing the context to Person.Age target to apply the MinMax validation rule on it
        contextBuilder.SetPath("Age");
        contextBuilder.ApplyRule(ValidationRuleName.MinMax,
            "{PropertyName} shall be greater than or equal to {MinimumValue} and less than {MaximumValue}. It is {PropertyValue}.",
            [new ValueRuleArgument(ArgumentName.MinimumValue, 18), new ValueRuleArgument(ArgumentName.MaximumValue, 65)]);

        //verifying the context state machine we have built switches to the appropriate state  when the path is set
        validationContext.SetPath(string.Empty);

        //since the NotNull rule applied to the root context does not have an argument, exception should be thrown
        Assert.Throws<ArgumentException>(
            () => validationContext.GetNamedArgument<Person>(
                ValidationRuleName.NotNull, ArgumentName.MinimumValue, 0)
        );
        validationContext.SetPath("Age");

        // the Person.Age context has MinMax rule applied to it and the MinimumValue argument is 18
        var min = validationContext.GetNamedArgument<int>(ValidationRuleName.MinMax, ArgumentName.MinimumValue, 0);
        Assert.Equal(18, min);
    }
```

The ``ValidationErrorMessageHandler`` and the couple FindOnComponent and FindOnComposite components are
the realizations of IValidationErrorMessageHandler and IFindStrategy interfaces for core services the context
subsystem provides to the upstream subsystems.

The following class diagrams shows the implementation structure of the subsystem. 

![ValidationContext Class Diagram](./images/ValidationContextClassDiagram.png)

Fig.2 The context subsystem class diagram

Notice that implementation classes depend and use interfaces rather than implementation classes. The abstract 
factories provide integration to the subsystem. In upcoming iterations abstract factory class will be integrated
with dependency injection services provided by DotNet framework.

### Validation Tree Subsystem

The validation tree subsystem is concerned with the construction of the validation tree that matches the validation
function the client program desires to enforce on the subject. With instance data of the subject instance, validation 
arguments and template parameters abstracted away in the associated context state machine most components of the 
subsystem are generic classes and methods defined on the **Subject** and **TTarget** DTO classes.

The subsystem consists of the following interfaces:
- ``IValidationTreeFactory``
- ``IValidationTree``
- ``IValidationTreeBuilder``
- ``IValidationVisitable``
- ``IValidationVisitor``
- ``IValidationRule``

![ValidationTree Subsystem Component Diagram](./images/ValidationTreeSubsystem.png)

Fig.3 Validation tree subsystem component diagram

The ``ValidationTree<Subject>`` component is a realization of the ``IValidationTree`` and ``IValidationTreeBuilder`` interfaces
It serves as a facade to the subsystem. ``IValidationTree`` is designed for access of a visitor object to the subsystem in 
execution mode. ``IValidationTreeBuilder`` provides the builder access to the subsystem in building mode.

>Example: How to use the validation tree subsystem to build the validation tree and execute it
```
    [Fact]
    public void ValidationTreeSubsystemTest()
    {
        // create factory objects
        var validationTargetFactory = new ValidationTargetFactory();
        var validationTreeFactory = new ValidationTreeFactory(validationTargetFactory);

        // create validation builder
        var validationTreeBuilder = validationTreeFactory.BuildValidationTree<Person>();

        // acquire validation tree
        var validationTree = validationTreeFactory.GetValidationTree(validationTreeBuilder);

        // initial target of the validation tree is the root, rules are applied to Person
        validationTreeBuilder.ApplyRule(ValidationRuleName.NotNull);

        // creating the Person.Name target
        validationTreeBuilder.CreateTarget<string>("Name");

        // setting the current target to Person.Name to apply the NotEmpty validation rule on it
        validationTree.SetPath("Name");
        validationTreeBuilder.ApplyRule(ValidationRuleName.NotEmpty);

        // changing to current target back to the root to create the Person.Age target
        validationTree.SetPath(string.Empty);
        validationTreeBuilder.CreateTarget<int>("Age");

        //changing the current target to Person.Age to apply the MinMax validation rule on it
        validationTree.SetPath("Age");
        validationTreeBuilder.ApplyRule(ValidationRuleName.MinMax);

        //verifying the root contains the default (on which rules targeting Person are attached) and two regular
        //target branches: ([string.Empty, "Name", "Age"])
        var branches = ((CompositeValidationTarget<Person>)validationTree.Root) //using implementation class is not recommended 
            .Targets.Select(t => t.Name).ToHashSet();
        Assert.Equal([string.Empty, "Name","Age"], branches);
    }
```

The ``ValidationVisitor`` class realizes the IValidationVisitor to serve the ValidatorBase [discussed in the MValidationFramework section](./#mvalidation-framework) of
this document. The classes ``NotNullValidationRule<TTarget>``, ``NotEmptyValidationRule<TTarget>`` and ``MinMaxValidationRule<TTarget>`` represent the built-in 
realization of ``IValidationRule<TTarget>``.

The subsystem depends/use the ``IContextFactory``, ``IFindStrategy``, ``IValidationErrorMessageHandler`` and ``IValidationContext`` services of
the context subsystem

The following class diagrams shows the implementation structure of the subsystem.

![ValidationTree subsystem class diagram](./images/ValidationTreeClassDiagram.png)

Fig.4 The validation tree subsystem class diagram

## Builder Subsystem

The builder subsystem is concerned with providing a fluent interface for the construction of the validation tree and the corresponding 
context state machine. It enables the client to have integrated view matching elements of the validation tree and the context state
machine as a single logical unit. Such are the units:
- Validation Function (Builder),
- Validation Target (TargetBuilder),
- Validation Transformer (TransformerBuilder),
- Validation Rule Arguments (ArgumentBuilder)

Its implementation follows the state machine design pattern. The states of the builder state machine match the views
listed above. Every chain of statements (fluent style) starts with an initial state (Builder/Validation Function) flows through 
a sequence of [ValidationTarget, ValidationTransformer, RuleArgument] states until reaches a terminal state

![Builder State Diagram](./images/builderStateDiagram.png)

Fig.5 The builder subsystem state diagram

The subsystem consists of the following interfaces:

- ``IBuilderFactory``
- ``IBuilder``
- ``ITargetBuilder``
- ``ITransformerBuilder``
- ``IArgumentBuilder``

![Builder Component Diagram](./images/ValidationBuildersSubsystem.png)

Fig.6 The builder subsystem component diagram

Thw Builder class represents the realization of the IBuilder interface. It is the entry point to the fluent interface
of the framework for building the validation function.

A typical usage of the system starts by identifying a target by specifying the target transformer function (projector). Then
one describes the target provider to the validation rules attached with the branch. This includes null and empty values. 
Specify a custom comparer if required. Then validation rules are applied, together with any argument a validation rule may 
require. At the end the Apply command is invoked to build the captured metadata and invoke the appropriate context and 
validation tree builder functions to construct the desired branch. This continues until a complete validation tree is 
constructed representing the desired validation function.
finally the build command is invoked on the builder object to integrate the validation tree, context state machine and 
the validation error message handler into a single unit that can be used to create a validation visitor object to 
execute validation of an instance of the subject.

The subsystem also provides functions for building subtrees and extending the validation tree with an existing 
validation tree for nested subject

> Example: How to use the builder subsystem to build a complete validation function using a visitor to verify its execution 
on an instance of subject.

```
    [Fact]
    public void BuilderSubsystem()
    {
        //Creating the required factories to build complete validation function
        var contextStateFactory = new ContextStateFactory();
        var contextFactory = new ContextFactory(contextStateFactory);
        var validationTargetFactory = new ValidationTargetFactory();
        var validationTreeFactory = new ValidationTreeFactory(validationTargetFactory);
        var builderFactory = new BuilderFactory(contextFactory, validationTreeFactory);

        // building a validation function
        var builder = builderFactory.CreateBuilder<Person>();
        builder.On()
            .WithNull(null)
            .Compliance(ValidationRuleName.NotNull)
            .Apply<Person>();
        builder.On(p=>p.Name)
            .WithNull(null)
            .WithEmpty(string.Empty)
            .Compliance(ValidationRuleName.NotEmpty)
            .Apply<Person>();
        builder.On(p=>p.Age)
            .Compliance(ValidationRuleName.MinMax, 
                arguments=>arguments
                    .Add(ArgumentName.MinimumValue, 18)
                    .Add(ArgumentName.MaximumValue, 65))
            .Apply<Person>();

        //build result to use for execution with a visitor object
        var build = builder.Build();

        //creating the visitor
        var visitor = builderFactory.CreateVisitor(build);

        //validating a Person instance complying with the NotNull and MinMax rules, however non-compliant with NotEmpty applied to its Name property 
        var errors = visitor.Validate(build.ValidationTree.Root, new Person(string.Empty, null, 35));

        //expecting a single error message on non compliant Name
        Assert.Equal(["Name shall not be empty."], errors);
    }
```
The following class diagrams shows the implementation structure of the subsystem.

![Builder subsystem class diagram](./images/ValidationBuildersClassDiagram.png) 

Fig.7 The builder subsystem class diagram

## Conclusion
MValidation framework offers a representation of a validation function defined on an external input that needs
confirmation of its validation before it is applied to change the system's state. The definition of a validation
function as a composition of basic and reusable validation functions defined on simpler targets makes the 
validation process reliable and predictable. However the most significant promise of the offered representation
is its persistence. Enabling the client organization to maintain aspects of the validation function to reconfigure
it to reflect changes in policies. Persistence is also important in that it allows different components (like the 
application and presentation components) to use the same representation of the validation function instead of 
maintaining different versions of it.

To harness the convenient fluent interface provided it is simpler to define validator classes as a subclass of 
the provided ValidatorBase<Subject> generic class, as demonstrated in [the VALIDATION FRAMEWORK section](./#mvalidation-framework)
of this document. However the client program developer can use a more direct approach that benefits specific use cases

The current iteration could be considered as a proof of concept with most of the systems architecture and core 
functions implemented. Future iterations will build on this to implement persistence and a more comprehensive set of 
built-in validation rules, as well as a mechanism for defining custom validation rules. 
