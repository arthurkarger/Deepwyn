using UnityEngine;

namespace Deepwyn
{
    // References are resolved on first import by the matching installed Unity packages.
    public sealed class Entry : MonoBehaviour
    {
        void Awake()
        {
            var valley=Resources.Load<GameObject>("Deepwyn/ValleyRoot");
            if(!valley)throw new System.InvalidOperationException("Run Deepwyn > Prepare Valley before starting Play Mode.");
            Instantiate(valley,Vector3.zero,Quaternion.identity);
        }
    }
}
