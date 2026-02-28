using UnityEngine;

public class PlayerSwitcher : MonoBehaviour
{
    public GameObject otherPlayer; 

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
           //switching the cameras and disabling the movement didnt work, so maybe making the pkayers itself dissapear would work
            SetPlayerVisible(otherPlayer, false);
            SetPlayerVisible(gameObject, true);
        }
    }

    void SetPlayerVisible(GameObject player, bool visible)
    {
        Renderer[] renderers = player.GetComponentsInChildren<Renderer>();
        foreach (Renderer r in renderers)
        {
            r.enabled = visible;
        }
    }
}