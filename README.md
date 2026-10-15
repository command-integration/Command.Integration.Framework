# INTRODUCTION
The primary goal of the Command.Integration.Framework is creating a software engineering platform in which an architect can focus on the domain of 
interest and treat everything else as an integration concern. In the best case scenario the world outside the subject of concern has adequate solutions, 
given the architect can put in place mechanisms to forward operations falling out side of the scope of the domain to the relevant external service.
In the worst case scenario the architect needs to implement, from scratch a solution to the problems lying outside the scope of the original domain. 
It is always easier to operate in two separate problem spaces than a larger space containing the smaller ones. Avoiding the integration concern associated 
with separation of different domain concerns may tip the balance in the opposite direction. The tools provided in this framework benefits the architect to 
handle the integration problem so that this kind of choices could be seen as between good and bad, instead of bad and worse.

Specialized companion assemblies, like Command.Integration.Workflow, would focus on specific infrastructure problems expanding on what has been started with 
the Command.Integration.Core assembly.

# PROJECTS  INCLUDED
The Command.Integration.Framework solution consists of two projects 
- [Command.Integration.Core](Command.Integration.Core/TechnicalOverview.md)
- Command.Integration.Workflow
