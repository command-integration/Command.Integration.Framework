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

using System;
using System.Collections.Generic;
using System.Linq.Expressions;

public class MethodCallExpressionSemanticComparer : IEqualityComparer<MethodCallExpression>
{
    public bool Equals(MethodCallExpression? x, MethodCallExpression? y)
    {
        if (ReferenceEquals(x, y)) return true;
        if (x is null || y is null) return false;

        // 1. Match the exact underlying MethodInfo
        if (x.Method != y.Method) return false;

        // 2. Safely extract and match the Type of the Object target
        Type? xObjectType = x.Object?.Type;
        Type? yObjectType = y.Object?.Type;

        return xObjectType == yObjectType;
    }

    public int GetHashCode(MethodCallExpression obj)
    {
        unchecked
        {
            int hash = 17;
            hash = hash * 23 + (obj.Method?.GetHashCode() ?? 0);
            hash = hash * 23 + (obj.Object?.Type.GetHashCode() ?? 0);
            return hash;
        }
    }
}
