using UnityEngine;

public class GrapplingHookProjectile : MonoBehaviour
{
    private GrapplingHook owner;

    public void Initialize(GrapplingHook grapplingHook)
    {
        owner = grapplingHook;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Si toca al Player → destruir el gancho y resetear
        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            if (owner != null)
                owner.StopGrapple();

            Destroy(gameObject);
        }
    }
}
