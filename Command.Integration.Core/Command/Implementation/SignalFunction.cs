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

using Command.Integration.Command;
using Command.Integration.Command.Implementation;
using Command.Integration.Core.Builder;
using Command.Integration.Core.Data;

namespace Command.Integration.Core.Command.Implementation
{
    internal class SignalFunction<TReturn>(
        IActionCommand signal,
        IDataSource<TReturn> source)
        :CommandBase, IFunction<TReturn>
    {
       public Action<object?>? ReturnFunction => (@return) => Return((TReturn?)@return);

        public void Execute()
        {
            signal.Execute();
        }

        public void Return(TReturn? @return)
        {
            source.Generate(@return);
        }
    }
}
