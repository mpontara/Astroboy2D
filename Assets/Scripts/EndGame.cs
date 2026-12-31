using UnityEngine;

public class EndGame : MonoBehaviour
{
    public string tagToCompare = "Player";
    public GameObject uiEndGame;
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.transform.CompareTag(tagToCompare))
        {
            CallEndGame();
        }
    }

     private void CallEndGame()
    {

    }
}
