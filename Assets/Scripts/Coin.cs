using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class Coin : MonoBehaviour
{

    public float rotateSpeed = 180.0f;




    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter(Collider other) //sends sphere collider to this function
    {
        if(other.CompareTag("Player")) //if collider matches with player...
        {
            
            other.GetComponent<PlayerController>().AddScore(1);
            Destroy(gameObject);
        }
    }
}
