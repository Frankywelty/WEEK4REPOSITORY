using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == other.gameObject.CompareTag("Player"))
        {
            other.GetComponent<Playermovement>().health -= 10;
            Destroy(this.gameObject);
        }
    }
}

