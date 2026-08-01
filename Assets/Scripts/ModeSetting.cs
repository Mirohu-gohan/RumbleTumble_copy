using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ModeSetting : MonoBehaviour
{
    public enum GameMode { Survival, Score}
    public GameMode currentMode = GameMode.Survival;

    public static GameMode SelectMode = GameMode.Survival;

    public TMP_Text modeName;
    public TMP_Text modeDescription;

    public StageSetting Ss;

    public void Awake()
    {
        currentMode = SelectMode;
        UpdateModeText();

        SoundManager.Instance.PlayBGM(SoundManager.Instance.selectBGM);
    }

    public void NextMode()
    {
        currentMode = (GameMode)(((int)currentMode + 1) % 2);
        ApplyChange();
    }

    public void PreviousMode()
    {
        int totalModes = System.Enum.GetValues(typeof(GameMode)).Length;
        currentMode = (GameMode)(((int)currentMode - 1 + totalModes) % totalModes);
        ApplyChange();
    }


    private void ApplyChange()
    {
        SelectMode = currentMode;

        GameManager_M.selectedGameMode=(currentMode == GameMode.Survival)? GameManager_M.Mode.Survival : GameManager_M.Mode.ScoreMode;

        UpdateModeText();

    }

    public void UpdateModeText()
    {
        switch(currentMode)
        {
            case GameMode.Survival:
                //Survaival
                modeName.text = "Survival";
                modeDescription.text = "落下・場外送りで即退場！\n先に3回勝ち抜けば優勝！";
                
                break;

            case GameMode.Score:    
                modeName.text = "Score";
                modeDescription.text = "3分間、削り合いの得点バトル！\n落とされるとスコアもピンチ！";

                break;
        }

        if (Ss != null)
        {
            int newLength = (currentMode == GameMode.Survival) ? Ss.Survive_stages.Length : Ss.Score_stages.Length;
            Ss.currentIndex = Mathf.Min(Ss.currentIndex, newLength - 1);
            Ss.UpdatePreview();
        }
    }
    public void OnConfirmSettings()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Start");
    }
}
