using UnityEngine;

public class OnTriggerDeath : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            MovePlayer player = other.gameObject.GetComponent<MovePlayer>();
            player.TriggerDeathState();
        }
    }
}
