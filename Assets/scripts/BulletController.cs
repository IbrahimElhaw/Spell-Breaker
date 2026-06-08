using UnityEngine;

public class BulletController : MonoBehaviour
{
    public BulletType bulletType;

    private void Start()
    {

        Destroy(gameObject, 15f);

    }
    private void OnTriggerEnter(Collider other)
    {
        BulletController otherBullet = other.GetComponent<BulletController>();

        if (otherBullet != null)
        {
            if (otherBullet.bulletType == bulletType)
            {
                Destroy(otherBullet.gameObject);
                Destroy(gameObject);
            }
            //else Destroy(gameObject);
            return;
        }

        if (other.CompareTag("Player"))
        {
            VRPlayerStatus playerStatus = other.GetComponentInParent<VRPlayerStatus>();

            if (playerStatus != null)
            {
                playerStatus.HandlePlayerHit();
            }

            //Destroy(gameObject);
        }
    } 
    
    public void Attack(Vector3 attacker, Vector3 target, float speed = 3f)
    {

        transform.position = attacker;
        Rigidbody rb = GetComponent<Rigidbody>();
        Vector3 direction = (target - attacker).normalized;

        if (rb != null)
        {
            rb.linearVelocity = direction * speed;
        }
        else
        {
            Debug.LogWarning("Rigidbody is missing for the bullet.");
        }
    }
}
public enum BulletType
{
    circle,
    wave,
    punch
}
