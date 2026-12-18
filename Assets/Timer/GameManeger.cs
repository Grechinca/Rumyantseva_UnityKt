using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Ссылки на UI")]
    public Image clockImage;
    public Button startButton;
    public TextMeshProUGUI counterText;   
    public Image lineTimerImage;
    public TextMeshProUGUI resourceText;       

    [Header("Круглый таймер")]
    public float timerDuration = 5f; 
    private bool isTimerRunning = false;
    private int launchCount = 0;     

    [Header("Полоска")]
    public float lineTimerSpeed = 0.5f; 
    private int resourceCount = 0;      

    void Start()
    {
        clockImage.fillAmount = 1f;
        counterText.text = "0";
        resourceCount = 0;
        UpdateResourceUI();

        startButton.onClick.AddListener(OnStartButtonClick);
    }

    void Update()
    {
        
        if (isTimerRunning)
        {
            
            clockImage.fillAmount -= Time.deltaTime / timerDuration;

            if (clockImage.fillAmount <= 0)
            {
               
                clockImage.fillAmount = 0;
                isTimerRunning = false;

               
                launchCount++;
                counterText.text = launchCount.ToString();

               
                clockImage.fillAmount = 1f;

                
                CheckButtonInteractable();
            }
        }

        
        lineTimerImage.fillAmount += Time.deltaTime * lineTimerSpeed;

        if (lineTimerImage.fillAmount >= 1f)
        {
            
            lineTimerImage.fillAmount = 0f;

            
            resourceCount += 3;
            UpdateResourceUI();
        }
    }

    
    public void OnStartButtonClick()
    {
        
        if (resourceCount >= 5 && !isTimerRunning)
        {
            
            resourceCount -= 5;
            UpdateResourceUI();

            
            isTimerRunning = true;
        }
    }

   
    void UpdateResourceUI()
    {
        resourceText.text = resourceCount.ToString();
        CheckButtonInteractable();
    }

    void CheckButtonInteractable()
    {
        
        startButton.interactable = (resourceCount >= 5) && (!isTimerRunning);
    }
}