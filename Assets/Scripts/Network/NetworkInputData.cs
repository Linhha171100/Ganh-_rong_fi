using Fusion;
using UnityEngine;

public struct NetworkInputData : INetworkInput
{
    public float horizontal;
    public float vertical;

    public bool  jump;         // Space
    public bool  sprint; 
}
