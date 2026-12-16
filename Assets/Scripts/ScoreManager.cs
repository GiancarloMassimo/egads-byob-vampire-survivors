using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText;
    public static ScoreManager instance;

    private int totalScore;

    void Awake(){
        if (instance == null){
            instance = this;
        }
        else{
            Destroy(this);
        }
    }

    public void IncreaseScore(int scoreIncrement){
        totalScore += scoreIncrement;
        scoreText.text = $"Score: {totalScore}";
    }
}
