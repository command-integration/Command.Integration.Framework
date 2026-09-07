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

using System.Runtime.CompilerServices;

namespace ErrorManagement
{
    public static class ErrorManagementExtension
    {
        public static IErrorNotification Create()
        {
            return new ErrorNotification();
        }
        public static IErrorNotification When(this IErrorNotification errorNotification, Func<bool> condition)
        {
            if (errorNotification is IStart)
            {
                return ((IStart)errorNotification)
                    .When(condition);
            }
            if (errorNotification is IMessageCapture)
            {
                return ((IMessageCapture)errorNotification).When(condition);
            }
            throw new ApplicationException("This command is not available");
        }

        public static IMessageCapture Notify(this IErrorNotification errorNotification, string template, params object[] parameters)
        {
            if (errorNotification is IErrorCondition)
            {
                return ((IErrorCondition)errorNotification).Notify(template,parameters);
            }
            throw new ApplicationException("This command is not available");
        }

        public static void Throw<TException>(this IErrorNotification errorNotification) where TException : Exception
        {
            if (errorNotification is IMessageCapture)
                ((IMessageCapture)errorNotification).Throw<TException>();
            else
                throw new ApplicationException("This command is not available");
        }
    }
}
