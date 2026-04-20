using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneMove : MonoBehaviour
{
    public AudioSource audioPl;
    // 延迟加载时间（可在面板调整，默认0.3秒）
    public float loadDelay = 0.3f;

    public void SC(int index)
    {
        // 播放音频
        if (audioPl != null) audioPl.Play();
        // 开启协程延迟加载场景
        StartCoroutine(LoadSceneWithDelay(index));
    }

    // 协程：延迟指定时间后加载场景
    IEnumerator LoadSceneWithDelay(int sceneIndex)
    {
        yield return new WaitForSeconds(loadDelay);
        SceneManager.LoadScene(sceneIndex);
    }

    public void Exit()
    {
        // 兼容Unity编辑器和真机退出
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void Start() { }
    void Update() { }
}