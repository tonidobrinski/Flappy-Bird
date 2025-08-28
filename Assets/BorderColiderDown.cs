using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class drugscript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Bird")
        {
            PauseGame();

        }
    }
    // Update is called once per frame
    void Update()
    {

    }
    void PauseGame()
    {
        Time.timeScale = 0;
    }
}
