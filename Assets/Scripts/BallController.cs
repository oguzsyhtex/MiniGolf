using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BallController : MonoBehaviour
{
    public float force = 10f;
    public float maxDrag = 5f;
    public Text speedText;

    Rigidbody2D rb;
    LineRenderer lr;

    Vector3 dragStartPos;
    Touch touch;

    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        lr = gameObject.GetComponent<LineRenderer>();
    }

    void Update()
    {
        speedText.text = rb.velocity.magnitude.ToString();

        if (Input.touchCount > 0)
        {
            touch = Input.GetTouch(0);
            if (touch.phase==TouchPhase.Began)
            {
                DragStart();
            } if (touch.phase==TouchPhase.Moved)
            {
                Dragging();
            } if (touch.phase==TouchPhase.Ended)
            {
                DragRelease();
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Hole"))
        {
            if (rb.velocity.magnitude<50f)
            {
                gameObject.SetActive(false);
                Debug.Log("You Win!");
            }
        }

        if (collision.gameObject.CompareTag("Spike"))
        {
            gameObject.SetActive(false);
            Debug.Log("You Lose!");
        }
    }

    


    void DragStart()
    {
        dragStartPos = Camera.main.ScreenToWorldPoint(touch.position);
        dragStartPos.z = 0;
        lr.positionCount = 1;
        lr.SetPosition(0, dragStartPos);
    }
    
    void Dragging()
    {
        Vector3 draggingPos = Camera.main.ScreenToWorldPoint(touch.position);
        draggingPos.z = 0;
        lr.positionCount = 2;
        lr.SetPosition(1, draggingPos);
    }

    void DragRelease()
    {
        lr.positionCount = 0;
        Vector3 dragReleasePos = Camera.main.ScreenToWorldPoint(touch.position);
        dragReleasePos.z = 0;

        Vector3 forceVek = dragStartPos - dragReleasePos;
        rb.AddForce(forceVek * force);
    }

}
