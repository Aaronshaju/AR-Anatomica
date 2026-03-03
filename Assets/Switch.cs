using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class Switch : MonoBehaviour
{
    public void Scene1()
    {
        SceneManager.LoadScene("Main menu");
    }
    public void Scene2()
    {
        SceneManager.LoadScene("Second menu");
    }
    public void Scene3()
    {
        SceneManager.LoadScene("Heart");
    }
}