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
using Command.Integration.Core.Data;
using System.Linq.Expressions;

namespace MvalidationTest.Command.Integration.TestResources
{
    internal record CommandDataEventData<TData>
    (
        ICommandData<TData> Sender, CommandDataEventArgs<TData> EventData
    );

    internal record ServiceConfiguratorPropertySetterData<TService, TProperty>(
        TService Service,
        Expression<Func<TService, TProperty>> PropertySelecter,
        ICommand<TProperty> PropertySetter) where TService : class;

    internal record ServiceBuilderPropertySetterData<TService, TProperty>(
        Expression<Func<TService, TProperty>> PropertySelecter,
        ICommand<TProperty> PropertySetter) where TService : class;
}
