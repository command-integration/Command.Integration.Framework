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

namespace Command.Integration.Core.Context
{
    public interface IStoredSettings 
    { 
    }
    public interface IStoredSettings<TDataKey>
        : IStoredSettings
        where TDataKey : notnull
    {

        /// <summary>
        /// Used to create next value in an array setting (independent of how the first 
        /// value is created. If the datastore doesn't exist ite creates a new one
        /// </summary>
        /// <typeparam name="TParameter"></typeparam>
        /// <typeparam name="TSetting"></typeparam>
        /// <param name="context"></param>
        /// <param name="key"></param>
        /// <param name="parameter"></param>
        /// <param name="setting"></param>
        void Add<TParameter, TSetting>(
            IContext context, 
            TDataKey key, 
            TParameter parameter, 
            TSetting setting) where TParameter : notnull;

        /// <summary>
        /// Sets the provided in <paramref name="setting"/> value in the datastore.
        /// The store itself is dedicated to a unique value of KeyValuePair[TDataKey,
        /// Tuple[TParameter,TSetting]]. The method creates a new store (if it doesn't
        /// exist). A setting can be an element or an array of elements use CreateSetting
        /// only for an element.
        /// </summary>
        /// <typeparam name="TParameter"></typeparam>
        /// <typeparam name="TSetting"></typeparam>
        /// <param name="context">The caintainer of the target context data</param>
        /// <param name="data">Identifying the store</param>
        /// <param name="parameter">Identifying the value</param>
        /// <param name="setting">The value of the setting</param>
        void Set<TParameter, TSetting>(
            IContext context, 
            TDataKey data, 
            TParameter parameter, 
            TSetting setting) where TParameter : notnull;

        /// <summary>
        /// Fetches the latest value of the setting
        /// </summary>
        /// <typeparam name="TParameter"></typeparam>
        /// <typeparam name="TSetting"></typeparam>
        /// <param name="context">The conteainer of the target context data</param>
        /// <param name="data"></param>
        /// <param name="parameter"></param>
        /// <returns></returns>
        TSetting? GetSetting<TParameter, TSetting>(
            IContext context, 
            TDataKey data, 
            TParameter parameter) where TParameter : notnull;


        /// <summary>
        /// Fetches all settings accross all data stores of the the same TDataKey type
        /// </summary>
        /// <typeparam name="TParameter"></typeparam>
        /// <typeparam name="TSetting"></typeparam>
        /// <param name="context"></param>
        /// <returns></returns>
        IEnumerable<KeyValuePair<TParameter, TSetting>> GetAllSettings<TParameter, 
            TSetting>(IContext context) where TParameter : notnull;

        /// <summary>
        /// Fetches all settings accross all data stores of the same TDataKey type, for
        /// which the predicate returns true
        /// </summary>
        /// <typeparam name="TParameter"></typeparam>
        /// <typeparam name="TSetting"></typeparam>
        /// <param name="context"></param>
        /// <param name="predicate"></param>
        /// <returns></returns>
        IEnumerable<KeyValuePair<TParameter, TSetting>> GetAllSettings<TParameter, TSetting>(
            IContext context, Func<TDataKey, bool> predicate) where TParameter : notnull;

        /// <summary>
        /// Removes all settings of the specific TDataKey type from the context
        /// </summary>
        /// <typeparam name="TParameter"></typeparam>
        /// <typeparam name="TSetting"></typeparam>
        /// <param name="context"></param>
        void Remove<TParameter, TSetting>(IContext context) where TParameter : notnull;

        /// <summary>
        /// Remove the specified setting value from the context. If the setting 
        /// is an array all the remaining values are intact, if the latest added
        /// value is removed, the next latest value replaces it
        /// </summary>
        /// <typeparam name="TParameter"></typeparam>
        /// <typeparam name="TSetting"></typeparam>
        /// <param name="context"></param>
        /// <param name="key"></param>
        /// <param name="parameter"></param>
        /// <param name="setting"></param>
        void Remove<TParameter, TSetting>(IContext context, TDataKey key,
            TParameter parameter, TSetting setting);
    }
}
