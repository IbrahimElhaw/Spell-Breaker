using UnityEngine;

public class VRPlayerStatus : MonoBehaviour
{

    private bool isDead = false;

    public void HandlePlayerHit()
    {
        if (isDead) return;
        isDead = true;
        GameManager.Instance.LoseGame();
    }
    
}
