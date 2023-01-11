using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IService
{
    GameObject gameObject { get; }
    bool IsReady();
}
