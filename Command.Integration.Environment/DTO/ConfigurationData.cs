// Copyright (c) Yishak T. Lemmi. 
//
// Licensed under the Apache License, Version 2.0 (the "License")
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
// http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.
//


using Command.Integration.Core;
using Command.Integration.Core.DTO;
using Command.Integration.Core.Exceptions;
using System.Reflection;

namespace Command.Integration.Environment.DTO
{
    public abstract record ConfigurationData(
        Type ModuleType
    );
    public record ValidationConfigurationData(
        Type ModuleType,
        MethodInfo Method,
        Func<ITarget, Func<MethodInfo, object?[], Exception>> RuleDescriptor)
        : ConfigurationData(ModuleType);

    public record InterceptionConfigurationData
     (
         Type ModuleType,
         ConstructorInfo ProxyConstructor,
         Func<IEnumerable<Type>> ActionSequence
     ) : ConfigurationData(ModuleType);

    public record InterceptionActionTree(
        InterceptionActionNode VirtualRoot)
    {
        public InterceptionActionNode GetStrandHead(InterceptionActionNode node)
        {
            var current = node;
            // Walk up while parent is not the virtual root AND parent does not branch
            while (current.Parent != null &&
                   !current.Parent.IsVirtualRoot &&
                   current.Parent.Children.Count == 1)
            {
                current = current.Parent;
            }
            return current;
        }

        public InterceptionActionNode GetStrandTail(InterceptionActionNode node)
        {
            var current = node;
            // Walk down as long as there is a single unbranched child
            while (current.Children.Count == 1)
            {
                current = current.Children[0];
            }
            return current;
        }
        public void Prepend(
            Type interceptionActionType, 
            InterceptionActionNode? reference = null)
        {
            var newNode = new InterceptionActionNode(interceptionActionType);

            if (reference == null)
            {
                AddChild(VirtualRoot, newNode);
            }
            else
            {
                var head = GetStrandHead(reference);
                newNode.Parent = head;
                SpliceAbove(head, newNode);
            }
        }

        // Rules 8.3 & 8.4: Append
        public void Append(
            Type? interceptionActionType, 
            InterceptionActionNode? reference = null)
        {
            if (reference == null)
            {
                // 8.3: Equivalent to Prepend with no reference
                Prepend(interceptionActionType!, null);
            }
            else
            {
                var tail = GetStrandTail(reference);
                var newNode = new InterceptionActionNode(interceptionActionType!)
                { 
                    Parent = tail 
                };
                if(tail.Children.Count == 0)
                {
                    AddChild(tail, newNode);
                }
                else
                {
                    //expand the referenced strand
                    SpliceBelow(tail, newNode);
                }
                
            }
        }

        public void Insert(
            Type interceptionActionType, InterceptionActionNode reference)
        {
            if (reference == null) throw new ArgumentNullException(nameof(reference));

            var newNode = new InterceptionActionNode(interceptionActionType)
            {
                Parent = reference
            };
            SpliceAbove(reference, newNode);
        }

        public void Branch(
            Type interceptionActionType, InterceptionActionNode reference)
        {
            if (reference == null) throw new ArgumentNullException(nameof(reference));

            var newNode = new InterceptionActionNode(interceptionActionType)
            {
                Parent = reference
            };
            AddChild(reference, newNode);
        }

        public IEnumerable<Type> GetExecutionSequence()
        {
            var queue = new Queue<InterceptionActionNode>(VirtualRoot.Children);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                yield return current.InterceptionActionType!;

                foreach (var child in current.Children)
                {
                    queue.Enqueue(child);
                }
            }
        }

        // Exposes nodes grouped by Distance (0, 1, 2...) for wave-based async execution
        public IEnumerable<IReadOnlyList<Type>> GetExecutionWaves()
        {
            var currentWave = new List<InterceptionActionNode>(VirtualRoot.Children);

            while (currentWave.Count > 0)
            {
                yield return currentWave.Select(c=>c.InterceptionActionType).ToList();

                var nextWave = new List<InterceptionActionNode>();
                foreach (var node in currentWave)
                {
                    nextWave.AddRange(node.Children);
                }
                currentWave = nextWave;
            }
        }

        private void SpliceAbove(
            InterceptionActionNode target, 
            InterceptionActionNode newNode)
        {
            var parent = target.Parent!;
            int index = parent.Children.IndexOf(target);

            parent.Children[index] = newNode;
            newNode.Parent = parent;

            target.Parent = newNode;
            newNode.Children.Add(target);
        }


        private void SpliceBelow(
            InterceptionActionNode target, 
            InterceptionActionNode newNode)
        {
            // Transfer all existing children of target to newNode
            foreach (var child in target.Children)
            {
                child.Parent = newNode;
                newNode.Children.Add(child);
            }

            // Replace target's children with newNode
            target.Children.Clear();
            AddChild(target, newNode);
        }

        private void AddChild(InterceptionActionNode parent, InterceptionActionNode child)
        {
            child.Parent = parent;
            parent.Children.Add(child);
        }
    }

    public class InterceptionActionNode
    {
        public InterceptionActionNode(
            Type? interceptionActionType = null)
        {
            InterceptionActionType = interceptionActionType;
            Children = [];
        }

        public Type? InterceptionActionType { get; init; }
        public InterceptionActionNode? Parent { get;  internal set; }
        public List<InterceptionActionNode> Children { get; init; } = [];

        // True for the invisible container holding distance-0 nodes
        internal bool IsVirtualRoot => InterceptionActionType == null;

        public int Distance
        {
            get
            {
                int distance = -1;
                var current = Parent;
                while (current != null)
                {
                    distance++;
                    current = current.Parent;
                }
                return distance;
            }
        }
    }

    public record InterceptionGatewaySetting(
        string InterceptionTarget,
        IEnumerable<Type> ExecutionSequence
    ): ConfigurationSetting(InterceptionTarget);
}
