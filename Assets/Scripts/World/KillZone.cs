using UnityEngine;

/// <summary>
/// Invisible trigger volume placed under the level. If the player falls
/// into it, the death is logged and a life is lost.
/// </summary>
public class KillZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(GameConstants.PlayerTag))
        {
            return;
        }

        Debug.Log("Player killed!");
        GameManager.Instance.LoseLife();
    }
}
