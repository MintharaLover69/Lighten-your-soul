using UnityEngine;

public class directorTrigger : MonoBehaviour
{
    public GameObject directorStarter;
    private DirectorStarter directorStarterScript;

    public void Start()
    {
        directorStarterScript = directorStarter.GetComponent<DirectorStarter>();
    }
    
   void OnTriggerEnter2D(Collider2D collision)
    {
        if(!collision.CompareTag("Player")) return;
        directorStarterScript._shouldContinue = true;
        Debug.Log("Trigger activated, shouldContinue set to true");
        Destroy(gameObject); // Destroy the trigger object after activation
    }
}
