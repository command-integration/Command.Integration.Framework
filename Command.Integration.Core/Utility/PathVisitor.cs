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

using Command.Integration.Core.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Command.Integration.Core.Utility
{
    class PathVisitor : ExpressionVisitor
    {
        private List<string> _path = [];
        public PathVisitor(Expression lambda)
        {
            Visit(lambda);
        }
        public string Path => string.Join(".", _path.Select(p => p).Reverse());
        protected override Expression VisitConstant(ConstantExpression node)
        {
            _path.Add($"({node.Type.GetFullName()}){node.Value}");
            return base.VisitConstant(node);
        }
        protected override Expression VisitMember(MemberExpression node)
        {
            _path.Add($"{node.Member.Name}");
            return base.VisitMember(node);
        }
        protected override Expression VisitMethodCall(MethodCallExpression node)
        {
            _path.Add($"{node.Method.Name}({string.Join(",", node.Arguments.Select(a => new PathVisitor(a).Path))})");
            return base.VisitMethodCall(node);
        }
    }
}
