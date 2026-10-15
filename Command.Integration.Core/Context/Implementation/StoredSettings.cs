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

using Command.Integration.Core.DTO;

namespace Command.Integration.Core.Context.Implementation
{
    internal class StoredSettings<TKey>
        : IStoredSettings<TKey>
        where TKey : notnull
    {
        public void Add<TParameter, TSetting>(
            IContext context, TKey key, TParameter parameter, TSetting setting)
            where TParameter : notnull
        {
            if (context.HasStorage<StoredSettingData<TKey,TParameter,TSetting>>())
            {
                var existingSetting = GetSetting<TParameter, TSetting>(context, key, parameter);
                if (existingSetting is null)
                {
                    context.Add(new StoredSettingData<TKey, TParameter, TSetting>(
                    key, parameter, setting));
                }
                else
                {
                    throw new InvalidOperationException($"An element with parameter: {parameter} already exists.");
                }
            }
            else
            {
                context.Store(s => (s.Key,s.Parameter),
                    new StoredSettingData<TKey, TParameter, TSetting>(
                    key, parameter, setting));
            }
        }

        public void Set<TParameter, TSetting>(
            IContext context, TKey key, 
            TParameter parameter, TSetting setting)
            where TParameter : notnull
        {
            //Note that a setting is a storage where every distinct data of type
            //KeyValuePair<TDatakey,Tuple<TParameter,TSetting>> is stored.
            //In the underlying storage there is an injection f:key->data, where key
            //is a TDataKeyValue and data is value of KeyValuePair<TDatakey,
            //Tuple<TParameter,TSetting>> because the set of storage is organized as a
            //dictionary. This means there is only one value could be stored for a given
            //value of TDataKey. This contradicts our definition of settings, where every
            //distinct value of KeyValuePair<TDatakey,Tuple<TParameter,TSetting>> should
            //be provided its own space. We reconcile this by employing the mechanism in
            //in storage to maintain all values set to the storage as a trace organized 
            //as a queue.
            //Another point to note is the tuple Tuple<TParameter,TSetting> are actually
            //what we call a setting, whereby the TParameter is a reference to TSetting.
            //this means we establish an injective f:parameter->setting. This is done by
            //replacing the tuple as a unit

            //  1.  check if there is already a storage defined.
            if (context.HasStorage<StoredSettingData<TKey,TParameter,TSetting>>())
            {
                //  2. check the parameter value exists in the storage and its trace
                var existingSetting = GetSetting<TParameter, TSetting>(context, key, parameter);
                if(existingSetting == null)
                {
                    //  2.3 just add a new setting
                    context.Add(new StoredSettingData<TKey, TParameter, TSetting>(
                        key, parameter, setting));
                }
                else
                {
                    //  2.1 first remove it from the storage (and its trace)
                    Remove(context, key, parameter, setting);

                    //  2.2 add the new value
                    Add(context,key,parameter, setting);
                }
            } else
            {
                // 3.   create a new storage
                context.Store(s => (s.Key, s.Parameter),
                    new StoredSettingData<TKey, TParameter, TSetting>(
                    key, parameter, setting));
            }
        }

        public IEnumerable<KeyValuePair<TParameter, TSetting>> GetAllSettings<TParameter, TSetting>(IContext context)
            where TParameter : notnull
        {
            return context.GetAll<(TKey,TParameter),StoredSettingData<TKey,TParameter,TSetting>>()
                .Select(d=>KeyValuePair.Create(d.Parameter, d.Setting));
        }

        public IEnumerable<KeyValuePair<TParameter, TSetting>> GetAllSettings<TParameter, TSetting>(
            IContext context, Func<TKey, bool> predicate)
            where TParameter : notnull
        {
            return context.GetAll<
                (TKey, TParameter), 
                StoredSettingData<TKey, TParameter, TSetting>>(
                    s=>predicate(s.Key))
                .Select(d => KeyValuePair.Create(d.Parameter, d.Setting));
        }

        public TSetting? GetSetting<TParameter,TSetting>(
            IContext context,
            TKey dataKey,
            TParameter parameter)
            where TParameter : notnull
        {

            return context.GetAll<
                (TKey, TParameter), 
                StoredSettingData<TKey, TParameter, TSetting>>(
                d => (d.Key.Equals(dataKey) 
                    && d.Parameter!.Equals(parameter)))
                .Select(d=>d.Setting).FirstOrDefault();
        }

        //public TSetting? GetSetting<TParameter,TSetting>(
        //    IContext context,
        //    Func<TDataKey, bool> data,
        //    Func<TParameter, bool> parameter)
        //{
        //    return context.GetAll<TDataKey, KeyValuePair<TDataKey,
        //        Tuple<TParameter, TSetting>>>(
        //        kvp => (data(kvp.Key) && parameter(kvp.Value.Item1)))
        //        .Select(kvp=>kvp.Value.Item2).SingleOrDefault();
        //}

        public void Remove<TParameter,TSetting>(IContext context)
            where TParameter : notnull
        {

            if (context.HasStorage<StoredSettingData<TKey, TParameter, TSetting>>())
            {
                context.RemoveStorage<
                    (TKey, TParameter), 
                    StoredSettingData<TKey, TParameter, TSetting>>();
            }
        }

        public void Remove<TParameter,TSetting>(IContext context, TKey key,
            TParameter parameter, TSetting setting)
            where TParameter : notnull
        {
            if (context.HasStorage<StoredSettingData<TKey, TParameter, TSetting>>())
            {
                var settingToRemove =
                context.TryRemove<
                    (TKey, TParameter),
                    StoredSettingData<TKey, TParameter, TSetting>>
                ((key,parameter), 
                d => d.Key.Equals(key) && d.Parameter.Equals(parameter));
            }
        }
    }
}
