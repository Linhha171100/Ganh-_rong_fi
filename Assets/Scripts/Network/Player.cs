using Fusion;
using UnityEngine;

public class Player : NetworkBehaviour
{
    [SerializeField] private float speed = 5f;

    public override void FixedUpdateNetwork()
    {
        if (GetInput(out NetworkInputData data))
        {
            Vector3 dir = new Vector3(data.horizontal, 0, data.vertical);
            transform.position += dir * speed * Runner.DeltaTime;
        }
    }
}
