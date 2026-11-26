using UnityEngine;

/// <summary>
/// Keeps the minimap camera centred above the player (XZ follow,
/// fixed height). If no target is assigned it finds the Player by tag.
/// </summary>
public class MinimapFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float height = 20f;

    private void LateUpdate()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag(GameConstants.PlayerTag);
            if (player == null)
            {
                return;
            }
            target = player.transform;
        }

        transform.position = new Vector3(target.position.x, height, target.position.z);
    }
}
