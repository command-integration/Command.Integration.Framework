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

using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Command.Integration.Core.Context.Implementation
{
    internal class StoredSettings<TDataKey>
        : IStoredSettings<TDataKey>
        where TDataKey : notnull
    {
        public void Add<TParameter, TSetting>(
            IContext context, TDataKey key, TParameter parameter, TSetting setting)
        {
            if(context.HasStorage<KeyValuePair<TDataKey, Tuple<TParameter, TSetting>>>())
            {
                context.Add(KeyValuePair.Create<TDataKey, Tuple<TParameter, TSetting>>(
                    key, new(parameter, setting)));
            }
            else
            {
                context.Store(kvp => kvp.Key,
                    KeyValuePair.Create<TDataKey, Tuple<TParameter, TSetting>>(
                        key, new(parameter, setting)));
            }
        }

        public void CreateSetting<TParameter, TSetting>(
            IContext context, TDataKey key, 
            TParameter parameter, TSetting setting)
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
            if (context.HasStorage<KeyValuePair<TDataKey,Tuple<TParameter,TSetting>>>())
            {
                //  2. check the parameter value exists in the storage and its trace
                var existingSetting = GetSetting<TParameter, TSetting>(context, key, parameter);
                if(existingSetting == null || existingSetting.Equals(default))
                {
                    //  2.3 just add a new setting
                    context.Add(KeyValuePair.Create<TDataKey, Tuple<TParameter, TSetting>>(
                        key, new(parameter, setting)));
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
                context.Store(kvp=>kvp.Key,
                    KeyValuePair.Create<TDataKey,Tuple<TParameter,TSetting>>(
                        key,new (parameter, setting)));
            }
        }

        public IEnumerable<KeyValuePair<TParameter, TSetting>> GetAllSettings<TParameter, TSetting>(IContext context)
        {
            return context.GetAll<TDataKey,KeyValuePair<TDataKey,Tuple<TParameter,TSetting>>>()
                .Select(d=>KeyValuePair.Create(d.Value.Item1, d.Value.Item2));
        }

        public IEnumerable<KeyValuePair<TParameter, TSetting>> GetAllSettings<TParameter, TSetting>(
            IContext context, Func<TDataKey, bool> predicate)
        {
            return context.GetAll<TDataKey,KeyValuePair<TDataKey,
                Tuple<TParameter,TSetting>>>(kvp=>predicate(kvp.Key))
                .Select(d => KeyValuePair.Create(d.Value.Item1, d.Value.Item2));
        }

        public TSetting? GetSetting<TParameter,TSetting>(
            IContext context,
            TDataKey dataKey,
            TParameter parameter)
        {

            return context.GetAll<TDataKey, KeyValuePair<TDataKey,
                Tuple<TParameter, TSetting>>>(
                kvp => (kvp.Key.Equals(dataKey) 
                    && kvp.Value.Item1!.Equals(parameter)))
                .Select(kvp=>kvp.Value.Item2).FirstOrDefault();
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
        {

            if(context.HasStorage<KeyValuePair<TDataKey, Tuple<TParameter, TSetting>>>())
            {
                context.RemoveStorage<TDataKey, Tuple<TParameter,TSetting>>();
            }
        }

        public void Remove<TParameter,TSetting>(IContext context, TDataKey key,
            TParameter parameter, TSetting setting)
        {
            if (context.HasStorage<KeyValuePair<TDataKey, Tuple<TParameter, TSetting>>>())
            {
                var settingToRemove =
                context.TryRemove<
                    TDataKey,
                    KeyValuePair<TDataKey, Tuple<TParameter, TSetting>>>
                    (key, kvp => kvp.Value.Item2!.Equals(setting));
            }
        }
    }
}
