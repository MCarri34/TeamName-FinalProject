using UnityEngine;

public class KillAreaScript : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        var manager = SpawnScript.Instance;
        if (manager != null && manager.IsPlayer(other)) manager.KillPlayer();
    }
}
