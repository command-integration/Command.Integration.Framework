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

using Command.Integration.Core.Extensions;

namespace Command.Integration.Core.Context.Implementation
{
    internal class ContextData<TKey, TData> 
        : IContextData, IStateComponentInfrastructure
        where TKey : notnull
    {
        private readonly LinkedList<TData> _list = new();
        private readonly Func<TData, TKey> _map;

        private readonly SemaphoreSlim _lock = new(1, 1);

        public ContextData(Func<TData, TKey> map)
        {
            //ErrorManagementExtension.Create()
            //    .When(() => map == null )
            //    .Notify(ERRORS.IS_REQUIRED, nameof(map))
            //    .Throw<ArgumentException>();

            _map = map;

            // 1. GetKey: computes TKey from TData
            GetKey = (object data) =>
            {
                if (data is TData typedData)
                {
                    return _map(typedData);
                }
                throw new ArgumentException($"{nameof(data)} should be of {typeof(TData).GetFullName()} type.");
            };

            // 2. TryRead: Finds item, removes it from middle, and moves it to the top 
            TryRead = (object key, out object? data) =>
            {
                data = null;
                if (key is TKey typedKey)
                {
                    LinkedListNode<TData>? current = _list.First;
                    while (current != null)
                    {
                        if (EqualityComparer<TKey>.Default.Equals(_map(current.Value), typedKey))
                        {
                            data = current.Value;
                            if (current != _list.First)
                            {
                                _list.Remove(current);
                                _list.AddFirst(current);
                            }
                            return true;
                        }
                        current = current.Next;
                    }
                }
                return false;
            };

            // 3. Read: Access the top of  the stack
            Read = () => _list.First != null ? _list.First.Value : null;

            // 4. Write: Update the top element
            Write = (object data) =>
            {
                if (_list.First == null)
                {
                    throw new InvalidOperationException("Empty data store.");
                }
                if(data  is TData typedData)
                {
                    _list.First.Value = typedData;
                }
            };

            // 5. Add: Push to top
            Add = (object data) =>
            {
                if(data is TData typedData)
                {
                    _list.AddFirst(typedData);
                }
            };

            // 6. Remove: Pop from top
            Remove = (out bool isEmpty) =>
            {
                if (_list.First != null)
                {
                    _list.RemoveFirst();
                }
                isEmpty = _list.Count == 0;
            };

            // 7. GetAll: Return sequence from top to bottom
            GetAll = (Func<object, bool> predicate) => _list
                .Where(item=>predicate(item!))
                .Select(item => (object)item!);
        }
        public Func<object?> Read { get; }

        public Action<object> Write { get; }

        public Action<object> Add { get; }

        public TryReadDelegate TryRead { get; }

        public RemoveDelegate Remove { get; }

        public Func<object, object> GetKey { get; }

        public Func<Func<object, bool>, IEnumerable<object>> GetAll { get; }

        bool IStateComponentInfrastructure.IsEmpty => _list.Count == 0;

        void IStateComponentInfrastructure.ClearMemory()
        {
            _list.Clear();
        }

        void IStateComponentInfrastructure.EnterLock()
        {
            // Used by mediation layer to hold the state steady during async persistence calls
            _lock.Wait();
        }

        void IStateComponentInfrastructure.ExitLock()
        {
            _lock.Release();
        }

        IEnumerable<object?> IStateComponentInfrastructure.FreezeSnapshot()
        {
            // Safe to call from internal locked scopes
            return _list.Select(item => (object?)item).ToArray();
        }
    }
}
