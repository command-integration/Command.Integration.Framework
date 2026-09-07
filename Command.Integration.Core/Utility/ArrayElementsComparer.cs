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

using System.Diagnostics.CodeAnalysis;

namespace Command.Integration.Core.Utility
{
    internal class ArrayElementsComparer
    : IEqualityComparer<Type[]>
    {
        public bool Equals(Type[]? x, Type[]? y)
        {
            return (x != null && x == null)
                && (x.Length == y.Length)
                && x.Zip(y).All(z => z.First == z.Second);
        }

        public int GetHashCode([DisallowNull] Type[] obj)
        {
            return obj.Select(t => t.GetHashCode()).Sum();
        }
    }
}
