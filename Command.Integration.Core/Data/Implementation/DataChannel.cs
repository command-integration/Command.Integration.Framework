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

namespace Command.Integration.Core.Data.Implementation
{
    public class DataChannel<TData>
        : IDataChannel<TData>
    {
        private readonly Queue<QueueEntry<TData>> _queue;
        public DataChannel()
        {
            _queue = new ();
        }

        public Action<object?, string> ProduceDelegate => 
            (object? data, string producer) => Produce((TData?)data, producer);

        public Func<string, object?> ConsumeDelegate =>
            consumer => Consume(consumer);

        public int Count => _queue.Count;

        public event EventHandler<CommandDataEventArgs<TData>>? Created;
        public event EventHandler<CommandDataEventArgs<TData>>? Consumed;

        public void Clear()
        {
            _queue.Clear();
        }

        public TData? Consume(string consumer)
        {
            //ErrorManagementExtension.Create()
            //    .When(() => !_queue.Any())
            //    .Notify(ERRORS.EMPTY_COLLECTION, GetType().GetFullName())
            //    .Throw<InvalidOperationException>();
            var entry = _queue.Dequeue();
            Consumed?.Invoke(this, new CommandDataEventArgs<TData>(
                entry.Data, entry.Token, consumer));
            return entry.Data;
        }

        public bool HasData(string consumer, out TData? data)
        {
            if(_queue.Count > 0)
            {
                data = _queue.Dequeue().Data;
                return true;
            }
            data = default;
            return false;
        }

        public void Produce(TData? data, string producer)
        {
            var entry = new QueueEntry<TData>((Guid.NewGuid()).ToString(), data);
            _queue.Enqueue(entry);
            Created?.Invoke(this, new CommandDataEventArgs<TData>(
                data, entry.Token, producer));
        }
    }
}
