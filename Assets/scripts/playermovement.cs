using UnityEngine;

public class PlayerMovement : MonoBehaviour {
    public float speed = 5f;
    public Animator myAnim;
    private Rigidbody rb;

    void Start() {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate() {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 move = new Vector3(h, 0, v) * speed;
        rb.linearVelocity = new Vector3(move.x, rb.linearVelocity.y, move.z);
        myAnim.SetFloat("speed", rb.linearVelocity.magnitude);
    } void Update() {
        float mouseX = Input.GetAxis("Mouse X"); // how much we move from left to right
        transform.Rotate(0, mouseX * 5f, 0);// playyer will move based on the mouse
        //position
    }
}
