using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb2d;
    [SerializeField] private float speed;


    public float GetStat(int id)
    {
        switch (id)
        {
            case 0:
                return speed;
            default:
                return -1;
        }
    }

    private void Start() {
        rb2d = transform.GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate() {
        Vector2 move = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));

        if (move != Vector2.zero)
        {
            move = (move.normalized * Time.fixedDeltaTime * speed) + rb2d.position;
            rb2d.MovePosition(move);
        }
    }
}
