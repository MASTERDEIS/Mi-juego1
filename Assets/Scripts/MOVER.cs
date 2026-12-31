using UnityEngine;

public class MOVER : MonoBehaviour
{
    [SerializeField] private float movesSpeed = 10f;
    void Start()
    {
        PrintInstruction();
    }

    // Update is called once per frame
    void Update()
    {
        MovePlayer();
    }
    

    void PrintInstruction()
    {
        Debug.Log("Welcome to the game!");
        Debug.Log("Move the player using the arrow keys or WASD.");
        Debug.Log("Dont bump into the walls or obstacles!");
    }

   void MovePlayer()
    {
        float Xvalue = Input.GetAxis("Horizontal") * Time.deltaTime * movesSpeed;

        float Yvalue = 0f;

        float Zvalue = Input.GetAxis("Vertical") * Time.deltaTime * movesSpeed;

        transform.Translate(Xvalue, Yvalue, Zvalue);
    }

}
