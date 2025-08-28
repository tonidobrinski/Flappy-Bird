using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BorderColider : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Bird")
        {
            PauseGame();

        }
    }

    void PauseGame()
    {
        Time.timeScale = 0;
    }
}
