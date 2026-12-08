using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeScene : MonoBehaviour
{
    public void TaskChangeScene(int sceneID)
    {
        SceneManager.LoadSceneAsync(sceneID);
        Time.timeScale = 1;
    }
}
