using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public Transform firePoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void LaunchAttack(GameObject bullet, Vector3 target)
    {
        GameObject spawnedBullet = Instantiate(bullet, firePoint.position, Quaternion.identity);
        BulletController bulletController = spawnedBullet.GetComponent<BulletController>();
        if (bulletController != null)
        {
            bulletController.Attack(firePoint.position, target, 40f);
            Debug.Log(spawnedBullet.transform.position);

        }
        else
        {
            Debug.LogWarning("PlayerAttack: The bullet prefab does not have a BulletController script attached.");
        }
    }
}
