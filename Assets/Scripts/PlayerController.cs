using System.Numerics;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public Rigidbody rig; //physics system for movement
    public float moveSpeed;
    public float jumpForce;
    private bool isOnGround;
    public int score;

    public TextMeshProUGUI ScoreText;



    // Update is called once per frame
    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal") * moveSpeed; //left and right arrow keys
        float z = Input.GetAxisRaw("Vertical") * moveSpeed; //up and down arrow keys
        

        rig.linearVelocity = new UnityEngine.Vector3(x, rig.linearVelocity.y, z); //movement along x and z plane. y is only tied to rigidbody/physics system.


        UnityEngine.Vector3 vel = rig.linearVelocity;
        vel.y = 0;
        if (vel.x != 0 || vel.z != 0) //is player moving?
        {
        transform.forward = vel; 
        }
        //makes sure the player character is facing and set to respective directions when moving
        //except for when jumping which would make the player face upwards (hence why vel.y = 0)



        if (Input.GetKeyDown(KeyCode.Space) && isOnGround == true) 
        {
            isOnGround = false;
            rig.AddForce(UnityEngine.Vector3.up * jumpForce,ForceMode.Impulse);
        }

        if (transform.position.y < -5)
        {
            GameOver();
        }

    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.GetContact(0).normal == UnityEngine.Vector3.up) //detects if player gameObject is on the ground
        {
            isOnGround = true; 
        }
    }

    public void GameOver ()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void AddScore(int amount)
    {
        score += amount; //update score UI
        ScoreText.text = "Score: " + score.ToString();
    }

}

