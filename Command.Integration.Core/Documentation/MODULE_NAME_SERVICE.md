# 📄 Component Specification: Name Service Module
## 1. Purpose

The Name Service is a fundamental, framework-wide utility designed to provide deterministic, 
uniform naming conventions across all architectural layers. In an isolated domain context 
where modules are completely unaware of their physical deployment layout, naming consistency 
serves as the predictable anchor for mapping metadata, tracking execution paths, and 
identifying runtime assets.  

Rather than relying on magic strings or hardcoded configuration paths, the framework utilizes 
the Name Service to calculate standardized string keys from strong type definitions, method 
signatures, and structural component paths.

## 2. Core Architectural Responsibilities

The Name Service heavily relies on the compiler's ability to locate Type definitions at a 
unique position in its namespace (Assembly,Namespace, TypeName). It operates as a stateless 
utility module cross-cutting three critical areas:

A. **Resource Identification**  
• Calculates unique string keys for the Type definition of the resource. It creates a name of
the form TypeName_xxxx, where xxxx is a hash of the type's fingerprint constituting of the 
full namespace, assembly name and, recursively, the generic argument types.  
• It is up to the client to further distinguish instances of the same resource types such as multiple 
implementation of the same interface. 

B. **Representation of Graph Nodes & Directional Links**  
There are two primary types of graphs used in the framework: Finite State Machines and 
Execution Graphs. In both cases interface types are used as nodes of the graph while 
MethodCallExpression are used to represent the directional links between nodes. The 
name service  
• Calculates node names in exactly the same way as described in list item A   
• Calculates link names uniquely as string key of the form MethodName_xxxx, where xxxx is a 
hash of link fingerprint constituting of the underlying method signature, generic argument list, 
and expression's Object.Type property.

C. **DTO Equivalence Grouping (Coset Organization)**  
• Used by the Data Service to map dynamic records.  
• Provides the standardized structural signatures used to compare incoming method signatures 
against cached, adequate DTO types—ensuring that argument permutations can be cleanly mapped 
to their designated equivalent class.

D. **Method Resource Identifier**  
• Used by in the Validation Subsystem, where predicates `Func<object?[],bool>` are used as 
operator arguments. Arguments are required to be uniquely identified. Name service uses the 
same finger print as in MethodCallExpression without the Object.Type component

E. **Execution Path Traceability**  
• Generates clear, human-readable visual identifiers for tracking non-linear pathways through the Execution Cascade.  
• Ensures system logs, debugging footprints, and context telemetry speak a universal naming language.

## 3. Class Diagram & Abstraction Boundary

Here is the structural design of the interface, highlighting its pure, stateless evaluation logic:
```mermaid
classDiagram
    direction TB

    class INameService {
        <<interface>>
        +CreateName(Type type) string
        +CreateName(MethodCallExpression methodCall) string
        +CreateArgumentPermutationClassName(MethodInfo method) string
        +CreateName(MethodInfo method) string
    }

    class NameService {
        +CreateName(Type type) string
        +CreateName(MethodCallExpression methodCall) string
        +CreateArgumentPermutationClassName(MethodInfo method) string
        +CreateName(MethodInfo method) string
    }

    INameService <|.. NameService : Realizes
```

## 4. Principle of Operation: Deterministic Mapping
The service relies heavily on reflection parameters and string normalization strategies to 
guarantee that the same C# element will always generate the exact same string key across 
different execution contexts or server deployments.
```csharp
// Example structural workflow
public class NameService : INameService
{
    // ... skipped members for brevity
    public string CreateArgumentPermutationClassName(MethodInfo method)
    {
        // uses a static class method to perform the calculation
        return NameServiceHelpers.GetRecordName(method);
    }
    // ... skipped members for brevity
}

// Utility class for static helper algorithms
public static class NameServiceHelpers
{
    // ... skipped members for brevity
    public static string GetRecordName(MethodInfo method)
    {
        // 1. encode method payload permutation equivalence signature
        //    string of the argument types
        var parameters = method.GetParameters();
        if (parameters.Length == 0)
        {
            return "Record_Empty";
        }

        // methods differ by their parameters (name,type and position)
        var paramSignatures = parameters.Select(
            p =>
            {
                var pType = p.ParameterType.AssemblyQualifiedName ?? p.ParameterType.ToString();
                var pName = p.Name;
                var position = p.Position;
                return $"{pType}{pName}{position}";
            });

        string strictDataStructureFingerPrint = string.Join("|", paramSignatures);

        // 2. Hash the fingerprint to get a compact, fixed-length string 
        // safe for identifiers
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(strictDataStructureFingerPrint));

        // Take the firs 16 characters of the hex hash(64-bit space, unlikely for disinct
        // argument lists to collide
        string structuralHash = Convert.ToHexString(bytes)
            .Substring(0, 16);

        return $"Record_ArgShape_{structuralHash}";
    }
    // ... skipped members for brevity
}
```
## 4. Aspect Oriented Programming and the Execution Graph
Since the module is stateless it doesn't have handlers for the operations defined in the 
façade. By definition operational handlers are needed to change the state of the module. 
Also note that the module operations don't need any external modules to accomplish their
task. This means that all the utilities of the context element are gone. In this regard, 
the NameServiceFaçade is the only element that the module needs to execute its 
responsibilities. This degenerate the NameService to a façade. It also puts the 
INameService façade into a very rare position being a façade and module operation. This 
is the reason why it implements both the IModule and IOperationHandler markers.

The fact that the façade uses a static utility class to delegate the actual operation is
irrelevant to the framework.
