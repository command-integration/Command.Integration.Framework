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

namespace Command.Integration.Framework.Test.Command.Integration.Core
{
    internal record User(int Id, string Name, string Email);
    public interface IUserRegister
    {
        void Register(string email, int id, string name = "[anonymous]");
        bool Send(string message, string email);
    }

    internal class UserRegister
        : IUserRegister
    {
        private User? _user;
        private readonly Dictionary<int, List<string>> _recievedMessages = [];
        
        public UserRegister()
        {

        }
        public void Register(string email, int id, string name = "[anonymous]")
        {
            _user = new User(id, name, email);
            _recievedMessages.Add(id, []);
        }

        public bool Send(string message, string email)
        {
            if (_user != null && _user.Email == email)
            {
                var messages = _recievedMessages[_user.Id];
                messages.Add(message);
                return true;
            }
            return false;
        }
    }
}
