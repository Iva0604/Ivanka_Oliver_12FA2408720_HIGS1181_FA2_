using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{

    public int score = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(tag: "Player"))
        {
            score++;
            Debug.Log("Coin collected " + "Score is:" + score);
            Destroy(gameObject);
        }
    }





    //private void OnTriggerEnter(Collider other)
    //  {
    //      Debug.Log("Has entered: " + other.name); 
    //  }


    //  private void OnTriggerExit(Collider other)
    //  {
    //      Debug.Log("Has left: " + other.name);
    //  }



    //private void OnCollisionEnter(Collision collision)
    //{
    //    Debug.Log("Collision detected with " + collision.gameObject.name);
    //}
}
