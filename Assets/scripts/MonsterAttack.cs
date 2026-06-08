using PDollarGestureRecognizer;
using System.Collections;
using System.IO;
using UnityEngine;
using static UnityEngine.XR.OpenXR.Features.Interactions.PalmPoseInteraction;


public class MonsterAttack : MonoBehaviour
{

    public Animator animator;
    public MovementRecognizer recognizer;
    public GameObject[] bullets;
    public Transform firePoint, target;
    public HandRecorder handRecorder;
    string sessionFolder;
    public PlayerAttack playerAttack;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        string sessionTimestamp = System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
        sessionFolder = Path.Combine(
            Application.persistentDataPath,
            $"Session_{sessionTimestamp}"
        );

        Directory.CreateDirectory(sessionFolder);

        animator = GetComponent<Animator>();
        IEnumerator beginAttacking()
        {
            yield return new WaitForSeconds(5f);
            animator.SetTrigger("Attack");
            
        }
        StartCoroutine(beginAttacking());
    }



    public void initializeAttack()
    {
        GameObject bullet = bullets[Random.Range(0, bullets.Length)];
        GameObject spawnedBullet = null;
        if (bullet == null)
        {
            Debug.LogWarning("MonsterAttack: No bullet prefab assigned in the bullets array.");
            return;
        }
        spawnedBullet = Instantiate(bullet, firePoint.position, Quaternion.identity);
        BulletController bulletScript = spawnedBullet.GetComponent<BulletController>();
        if (bulletScript != null)
        {

            bulletScript.Attack(firePoint.position, target.position);
        }
        else
        {
            Debug.LogWarning("MonsterAttack: The bullet prefab does not have a BulletController script attached.");
        }
        Debug.Log("MonsterAttack: Launched attack, waiting for player response...");
        recognizer.StartMovment(1.6f, r => LaunchCounterAttack(r, spawnedBullet));
        handRecorder.StartRecording(Path.Combine(sessionFolder, "recording"));

    }

    void LaunchCounterAttack(Result? result, GameObject target)
    { 
        if (playerAttack == null) 
            Debug.LogWarning("MonsterAttack: Player does not have a PlayerAttack script attached.");
        if (result.HasValue) {
            BulletType wantedType;

            if (result.Value.GestureClass == "wave")
                wantedType = BulletType.wave;
            else if (result.Value.GestureClass == "circle")
                wantedType = BulletType.circle;
            else
                wantedType = BulletType.punch;

            foreach (GameObject bullet in bullets)
            {
                if (bullet.GetComponent<BulletController>().bulletType == wantedType)
                {
                    playerAttack.LaunchAttack(bullet, target.transform.position);
                    break;
                }
            }
        }
    }

    public void OnAttackFinished()
    {
        animator.SetTrigger("Idle");
        IEnumerator waitBetweenAttacks()
        {
            yield return new WaitForSeconds(1f);
            if (!GameManager.Instance.gameover)
                animator.SetTrigger("Attack");
        }
        StartCoroutine(waitBetweenAttacks());
    }
    public void OnAttackstarted()
    {

    }
}
