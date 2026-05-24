using UnityEngine;

public class PortalTeleport : MonoBehaviour
{
    public Transform destination;
    public Transform playerRig;

    public LevelManager levelManager;

    private bool canTeleport = true;

    private CharacterController cc;

    private void Start()
    {
        cc = playerRig.GetComponent<CharacterController>();
    }

    // ADD DEBUGGER HERE
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Triggered by: " + other.name);

        if (!canTeleport)
            return;

        if (!levelManager.AreAllSocketsCorrect())
        {
            Debug.Log("Puzzle not solved");
            return;
        }

        Debug.Log("Teleporting!");

        StartCoroutine(Teleport());
    }

    private System.Collections.IEnumerator Teleport()
    {
        canTeleport = false;

        if (cc != null)
            cc.enabled = false;

        playerRig.SetPositionAndRotation(
            destination.position,
            destination.rotation
        );

        yield return null;

        if (cc != null)
            cc.enabled = true;

        yield return new WaitForSeconds(1f);

        canTeleport = true;
    }
}