using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public GameObject otherPlayer;

    private Rigidbody otherRb;
    private Player otherPlayerScript;
    private Player myPlayerScript;
    private Rigidbody myRb;

    void Start()
    {
        myPlayerScript = GetComponent<Player>();
        myRb = GetComponent<Rigidbody>();

        otherPlayerScript = otherPlayer.GetComponent<Player>();
        otherRb = otherPlayer.GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            Debug.Log("C pressed!");      
            otherPlayerScript.enabled = false;
            
            otherRb.linearVelocity = Vector3.zero;
            otherRb.angularVelocity = Vector3.zero;
            
            myPlayerScript.enabled = true;

            myRb.linearVelocity = Vector3.zero;
            myRb.angularVelocity = Vector3.zero;
        }
    }
}