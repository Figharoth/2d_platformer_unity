using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossActivator : MonoBehaviour
{
    public BossController bossController;
    public GameObject door;
    // Start is called before the first frame update
    void Start()
    {
        if (bossController != null)
        {
            bossController.enabled = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && bossController != null)
        {
            bossController.enabled = true;
        }
        if (door != null)
        {
            DoorController doorController = door.GetComponent<DoorController>();
            if (doorController != null)
            {
                doorController.CloseDoor();
            }
        }
    }
}
