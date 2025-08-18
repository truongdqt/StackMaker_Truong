using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : Singleton<LevelManager>
{
    public List<Level> levels = new List<Level>();
    Level currentLevel;
    public Player player;

    int level = 1;

    private void Start()
    {
        UIManager.Instance.OpenMainMenuUI();
        LoadLevel();
    }

    public void LoadLevel()
    {
        LoadLevel(1);
        OnInit();
    }

    public void LoadLevel(int indexLevel)
    {
        if (currentLevel != null)
        {
            Destroy(currentLevel.gameObject);
        }

        if (indexLevel > levels.Count)
        {
            indexLevel = 1;
            level = indexLevel;
        }

        currentLevel = Instantiate(levels[indexLevel - 1]);

        OnInit();
    }

    public void OnInit()
    {
        player.transform.position = currentLevel.startPoint.position;
        player.OnInit();
    }

    public void OnStart()
    {
        GameManager.Instance.ChangeState(GameState.Gameplay);
    }

    public void OnFinish()
    {
        UIManager.Instance.OpenFinishUI();
        GameManager.Instance.ChangeState(GameState.Finish);
    }

    public void NextLevel()
    {
        level++;
        LoadLevel(level);
    }

    public void RetryLevel()
    {
        LoadLevel(level); // chơi lại level hiện tại
        UIManager.Instance.OpenMainMenuUI(); // mở UI retry hoặc menu
    }
}
