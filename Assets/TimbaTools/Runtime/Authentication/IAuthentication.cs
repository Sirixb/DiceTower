using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Timba.Backend {
    public interface IAuthentication : IService {
        string PlayerId { get; }
        void Login();
        void Logout();
    }
}
