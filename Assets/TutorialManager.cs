using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    [System.Serializable]
    public class TutorialStep
    {
        [TextArea] public string description; // Nội dung hướng dẫn
        public GameObject highlightObject;    // Object cần highlight (nếu có)
    }

    public TutorialStep[] steps;
    public TMP_Text tutorialText;
    public Button nextButton;
    public GameObject highlightEffectPrefab;

    private int currentStep = 0;
    private GameObject currentHighlight;

    void Start()
    {
        ShowStep(0);
        nextButton.onClick.AddListener(NextStep);
    }

    void ShowStep(int index)
    {
        if (index >= steps.Length) 
        {
            EndTutorial();
            return;
        }

        tutorialText.text = steps[index].description;

        // Xoá highlight cũ
        if (currentHighlight != null) Destroy(currentHighlight);

        // Nếu có object cần highlight thì tạo hiệu ứng
        if (steps[index].highlightObject != null && highlightEffectPrefab != null)
        {
            currentHighlight = Instantiate(
                highlightEffectPrefab, 
                steps[index].highlightObject.transform.position, 
                Quaternion.identity
            );
            currentHighlight.transform.SetParent(steps[index].highlightObject.transform, true);
        }
    }

    void NextStep()
    {
        currentStep++;
        ShowStep(currentStep);
    }

    void EndTutorial()
    {
        tutorialText.text = "Chạy Text Tutorial xong!";
        if (currentHighlight != null) Destroy(currentHighlight);
        this.gameObject.SetActive(false); // Ẩn UI tutorial
    }
}
