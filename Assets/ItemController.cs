using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemController : MonoBehaviour
{
    public float dropSpeed = -0.03f;
    float xSpeed = 0;

    bool check = false;

    void Update()
    {
        transform.Translate(xSpeed, this.dropSpeed, 0);

        if (check == false && transform.position.y < 2.0f)
        {
            check = true;

            int dice = Random.Range(1, 11);
            if (dice <= 2)
            {
                dropSpeed = dropSpeed * 10;
            } 
            else if(dice >=3 && dice <=4)
            {
                dropSpeed = -dropSpeed;
            }
            else if (dice >= 5 && dice <= 6)
            {
                xSpeed = dropSpeed;
            }

        }


        if (transform.position.y < -1.0f || transform.position.y > 6.0f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("트리거 아이템");
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("콜리션 아이템");
    }
}
