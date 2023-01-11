using System.Collections.Generic;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;

namespace Timba.SceneNavigation {
    public interface INavigation : IService {
        AsyncOperationHandle<SceneInstance> GoTo(string sceneAddress, bool saveHistory = true);
        void Back();
        Stack<string> GetHistory();
        void Quit();
    }
}