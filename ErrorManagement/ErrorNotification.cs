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

using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace ErrorManagement
{
    public record ErrorMessage
    (
        Func<bool> Condition,
        string Message
    );

    public interface IErrorNotification
    {

    }
    public interface IErrorCondition : IErrorNotification
    {
        IMessageCapture Notify(string template, params object[] templateParameter);
    }

    public interface IMessageCapture : IStart, IErrorNotification
    {
        void Throw<TException>() where TException : Exception;

    }

    public interface IStart : IErrorNotification
    {
        IErrorCondition When(Func<bool> condition);
    }
    internal class ErrorNotification : IStart
    {
        List<ErrorMessage> _messages = [];
        Func<bool>? _condition = null;
        IMessageCapture _messageCapture;
        IErrorCondition _errorCondition;
        
        internal ErrorNotification()
        {
            Messages = [];
            _messageCapture = new MessageCapture(this);
            _errorCondition = new ErrorCondition(this);
        }
        private Func<bool>? Condition { get; set; }
        private List<ErrorMessage> Messages { get; }
        private IErrorNotification Get<T>()
        {
            if (typeof(T) == typeof(IMessageCapture))
                return _messageCapture;

            if (typeof(T) == typeof(IErrorCondition))
                return _errorCondition;

            throw new NotSupportedException();
        }

        public IErrorCondition When(Func<bool> condition)
        {
            var initState = new MessageCapture(this);
            return initState.When(condition);
        }

        private class ErrorCondition : IErrorCondition
        {
            public ErrorCondition(ErrorNotification context)
            {
                Context = context;
            }

            public ErrorNotification Context { get; }

            public IMessageCapture Notify(string template, params object[] templateParameter)
            {
                var msg = string.Format(template, templateParameter);
                Context.Messages.Add(new ErrorMessage(Context.Condition, msg));
                return (IMessageCapture)Context.Get<IMessageCapture>();
            }
        }

        private class MessageCapture : IMessageCapture
        {
            public MessageCapture(ErrorNotification context)
            {
                Context = context;
            }

            public ErrorNotification Context { get; }

            public void Throw<TException>() where TException : Exception
            {
                var nConditions = Context.Messages.Count;
                string? msg = null;
                for (int i = 0; i < nConditions; i++)
                {
                    var (predicate, message) = Context.Messages[i];
                    if (predicate())
                    {
                        msg = message;
                        break;
                    }
                }
                if (msg != null)
                {
                    var exception = (TException)Activator.CreateInstance(typeof(TException), msg)!;
                    Context.Messages.Clear();
                    throw exception;
                }
                Context.Messages.Clear();
            }

            public IErrorCondition When(Func<bool> condition)
            {
                Context.Condition = condition;
                return (IErrorCondition)Context.Get<IErrorCondition>();
            }
        }

    }
}
