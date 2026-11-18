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

using Command.Integration.Core.NameService;

namespace Command.Integration.Core.Context
{
    public delegate bool TryReadDelegate(object key, out object? data);
    public delegate void RemoveDelegate(out bool isEmpty);

    public interface IStateComponentInfrastructure
    {
        // Allows execution environment to lock the state container during long running I/O operations
        void EnterLock();
        void ExitLock();

        // Allows the persistence layer to grab a point-in-time state without type-erasure issues
        IEnumerable<object?> FreezeSnapshot();

        // Direct memory eviction management
        bool IsEmpty { get; }
        void ClearMemory();
    }

    public interface IContextData
    {
        Func<object?> Read { get; }
        Action<object> Write{ get; }
        Action<object> Add { get; }
        Func<Func<object,bool>, IEnumerable<object>> GetAll { get; }
        TryReadDelegate TryRead { get; }
        RemoveDelegate Remove {  get; }
        Func<object, object> GetKey { get; }
    }

    public interface IContext
    {
        void Store<TKey, TData>(
            Func<TData, TKey> identifier,
            TData data)
        where TKey: notnull;
        TData? Read<TKey, TData>(TKey key)
        where TKey : notnull;

        bool Write<TKey, TData>(TData data)
        where TKey : notnull;

        void Add<TData>(TData data);
        TData? Current<TData>();
        IEnumerable<TData> GetAll<TKey, TData>()
        where TKey : notnull;
        IEnumerable<TData> GetAll<TKey, TData>(
            Func<TData, bool> predicate)
        where TKey : notnull;

        bool HasStorage<TData>();

        IStoredSettings<TDataKey> GetStoredSettings<TDataKey>()
            where TDataKey: notnull;
        void RemoveStorage<TDataKey, TData>();
        bool TryRemove<TDataKey, TData>(TDataKey key, Func<TData, bool> predicate)
            where TDataKey : notnull;
        void Reset();
    }
}
