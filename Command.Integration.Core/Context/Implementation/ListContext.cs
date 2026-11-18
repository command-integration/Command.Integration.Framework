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

using Microsoft.Extensions.DependencyInjection;

namespace Command.Integration.Core.Context.Implementation
{
    //-----------------------------------------------------------------------
    // SPECIFICATION
    //-----------------------------------------------------------------------
    // The purpose of the implementation is to provide a universal context
    // data storage facility.
    // The context hosts a separate storage space (store) for each data typed used.
    // The first attempt to store data of a given type leads to the creation
    // of the store. The store is organized as a generic type with TKey and TData
    // arguments. In its basic operation the store a single cell for each value
    // of TKey.
    // Being a communication mechanism for data producers and users. There are three
    // parties involved in the operation of a store.
    //      - The provider (usually specific contexts play the role) are responsible
    //        it facilitate the creation of the store. (initialized to its first value)
    //      - The producers (any one who has data of the specific type to share)
    //      - The users (any one who depends on a value of the specific type to operate)        
    // The store employs a simplified interface for access to the store, with the assumption
    // that producers and users have arrangement between them on what data is being exchanged
    // and how to use it.
    // (1)  The provider is an administrator of the store and it organizes the store.
    //      It provides the only access to the store. The store is created when it is called
    //      to operation (by the first producer). Upon establishing this is the first
    //      storage operation, it creates a one-to-one function mapping the data to its key
    //      and creates the store with this function. It calculates the key from the data 
    //      and saves the typeof(TData) and (key,store) in to a local dictionary
    //      of as key and value, respectively. Finally it stores the (TKey, TData) pair
    //      to the newly created store.
    //      
    // (2)  Provoders (of specific context), producers and users use the standard interface
    //      consisting of the operations:
    //      - bool HasStorage<TData>() : check if storage of specific type already exists
    //      - void Store<TKey,TData>(Func<TData,TKey>(key) : used by providers to create a store              
    //      - TData? Read<TKey,TData>(TKey data) : to read the last written data at the store
    //        identified by key (null if no data has been written at key
    //      - void Write<TKey,TData>(TData data) : to overwrite data in the store at the last
    //        key. If no data stored at key, it creates a new one using the map provided whwn 
    //        the store is created.
    //      - Add<TData>(TData data) - the same as write when there is no data at key. If key 
    //        exists, it pushes its value to a queue and writes the new one value in its place
    //      - TData? Current<TData>() - when the user needs the last written data in the store
    //      - GetAll<TKey, TData>() - all the data that has been stored, including old values
    //        that have been pushed into queue during Add operation  
    // Higher level providers define more complex operations to serve, parties with specific
    // arrangements (see the BridgeBuilderContext for example 
        
    internal class ListContext(
        IEnvironmentContext environmentContext)
        : IContext
    {
        // the actual stores
        private readonly Dictionary<Type, IContextData> _stores = [];

        // determines what to when requested data is not available and attempts
        // are made to create a store, while it exist. If true exceptions are raised
        // otherwise it the context returns null value (or ignore as the desired
        // effect prevails
        private bool IsStrict { get; set; } = false;

        // the store operation
        public void Store<TKey, TData>(
            Func<TData, TKey> identifier, TData data) 
            where TKey : notnull
        {
            //// the store already exist by proceeding store would be corrupted
            //// because as a result, the existing map will be lost
            //ErrorManagementExtension.Create()
            //    .When(() => _stores.ContainsKey(typeof(TData)))
            //    .Notify(ERRORS.REGISTERED_RESOURCE, "Context Data",
            //        typeof(TData).GetFullName())
            //    .Throw<InvalidOperationException>();

            // create the requested store, path the map along
            var contextData = new ContextData<TKey, TData>(identifier);

            // keep track of the store
            _stores.Add(typeof(TData), contextData);

            // add the provided data to the store, which becomes the latest
            // update (available from Current)
            contextData.Add(data!);
        }

        // quick access to the last updated data in the store
        // implicit reference to its key
        public TData? Current<TData>()
        {
            // check the data store exist            
            if(!_stores.ContainsKey(typeof(TData)))
            {
                // return default (null for reference types)
                return default;
            }

            // obtain the last key from the metadata
            var store = _stores[typeof(TData)];

            // read from the store using this key
            return (TData?) store.Read();
        }

        // read data from store using specific key
        public TData? Read<TKey, TData>(TKey key)
            where TKey : notnull
        {
            // check if the store exist
            if(_stores.ContainsKey(typeof(TData)))
            {
                var store = _stores[typeof(TData)];
                if(store.TryRead(key,out var data))
                {
                    return (TData?)data;
                }
                return default;
            }
            return default;
        }

        public bool Write<TKey, TData>(TData data)
            where TKey : notnull
        {
            if (_stores.ContainsKey(typeof(TData)))
            {
                var store = _stores[typeof(TData)];
                store.Write(data!);
                return true;
            }
            return false;
        }

        public IEnumerable<TData> GetAll<TKey, TData>()
            where TKey : notnull
        {
            return GetAll<TKey,TData>((TData data)=>true);
        }

        public IEnumerable<TData> GetAll<TKey, TData>(Func<TData,bool> predicate)
            where TKey : notnull
        {
            //if (IsStrict)
            //{
            //    ErrorManagementExtension.Create()
            //        .When(() => !_stores.ContainsKey(typeof(TData)))
            //        .Notify(ERRORS.NOT_FOUND, "Context Data of ",
            //            "(key,value): " +
            //            $"({typeof(TKey).Name},{typeof(TData).Name})")
            //        .Throw<ArgumentException>();
            //}
            //else
            if (!_stores.ContainsKey(typeof(TData)))
            {
                return [];
            }
            var store = _stores[typeof(TData)];
            return store.GetAll(data=>predicate((TData)data))
                .Select(data=>(TData)data);
        }

        public bool HasStorage<TData>()
        {
            return _stores.ContainsKey(typeof(TData));
        }

        public void Add<TData>(TData data)
        {
            //ErrorManagementExtension.Create()
            //    .When(()=>!HasStorage<TData>())
            //    .Notify(ERRORS.NOT_FOUND,
            //    "A storage for", typeof(TData).GetFullName());
            var store = _stores[typeof(TData)];
            store.Add(data!);
        }

        public IStoredSettings<TDataKey> GetStoredSettings<TDataKey>() where TDataKey : notnull
        {
            return environmentContext.GetModule<IStoredSettings<TDataKey>>();
        }

        public void RemoveStorage<TDataKey, TData>()
        {
            if (_stores.ContainsKey(typeof(TData)))
            {
                var store = _stores[typeof(TData)];
                store.Remove(out bool isEmpty);
                while (!isEmpty)
                {
                    store.Remove(out isEmpty);
                }
            }
        }
        public bool TryRemove<TDataKey, TData>(TDataKey key, Func<TData, bool> predicate)
            where TDataKey : notnull

        {
            if (!HasStorage<TData>())
            {
                return false;
            }
            var store = _stores[typeof(TData)];
            var successful = store.TryRead(key, out _);
            if (!successful)
            {
                return false;
            }
            store.Remove(out bool isEmpty);
            if(isEmpty)
            {
                _stores.Remove(typeof(TData));
            }
            return true;
        }

        public void Reset()
        {
            _stores.Clear();

        }
    }
}
