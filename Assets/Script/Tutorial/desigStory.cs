using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class desigStory : MonoBehaviour
{
    public GameObject dialogueCanvas;

    [Header("Danh sách các câu thoại")]
    public List<DialogueLine> dialogues; // Danh sách Hint (Stage 1 -> 5)
    public List<DialogueLine> result;    // Danh sách Result (Stage 1 -> 5)

    private int currentLevelIndex = 0;   // Level hiện tại lấy từ PlayerPrefs
    private bool isTyping = false;
    private bool isAfterBattle = false;
    private Coroutine typingCoroutine;

    void Start()
    {
        // 1. Lấy level hiện tại (0 đến 4)
        currentLevelIndex = PlayerPrefs.GetInt(keyForData.level_key)-1;
        //Debug.Log($"currentIndex= {currentLevelIndex}");
        // 2. Kiểm tra trạng thái: Vừa thắng trận quay về hay là bắt đầu màn mới
        // Bạn cần set PlayerPrefs.SetInt("IsAfterBattle", 1) sau khi thắng ở Scene chiến đấu
        isAfterBattle = PlayerPrefs.GetInt("IsAfterBattle", 0) == 1;

        // 3. Ẩn tất cả text để chuẩn bị chạy hiệu ứng
        PrepareUI();

        // 4. Tự động chạy dòng thoại tương ứng với Level khi vào Scene
        if (!isAfterBattle)
        {
            ShowNextLine(); // Hiện Hint của Level hiện tại
        }
        else
        {
            ShowNextLine();
            showResultLine(); // Hiện Result của Level hiện tại

        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            handleInputAction();   
        }
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                handleInputAction();
            }
        }
    }
    void handleInputAction()
    {
        if (isTyping)
        {
            // Nếu đang gõ mà bấm Space thì hiện hết chữ luôn cho nhanh
            FinishLineImmediately();
        }
        else if (!isAfterBattle)
        {
            // Sau khi xem Hint xong, bấm Space lần nữa để đi đánh nhau
          //  Debug.Log("Chuyển sang cảnh chọn súng/chiến đấu...");
            PlayerPrefs.SetInt("IsAfterBattle", 1); // Đánh dấu để khi quay lại sẽ hiện Result
            string map = PlayerPrefs.GetString(keyForData.map_key);
            SceneManager.LoadScene(map);
        }
        else
        {
            int level = PlayerPrefs.GetInt(keyForData.level_key);
            // Sau khi xem Result xong, bấm Space để chuyển sang Level tiếp theo
            //Debug.Log("Tiếp tục hành trình khám phá...");
            PlayerPrefs.SetInt("IsAfterBattle", 0); // Reset trạng thái
                                                    // Lưu ý: Việc tăng Level nên thực hiện ở đây hoặc sau khi hiện Result
                                                    // SceneManager.LoadScene("MainMap");
                                                    // 
           
            if (level == 5)
            {
                SceneManager.LoadScene("SendMail");
                level++;
                PlayerPrefs.SetInt(keyForData.level_key, level);
            }
            else
            {
                level++;
                PlayerPrefs.SetInt(keyForData.level_key, level);
                SceneManager.LoadScene("ChoseGun");
            }
                
        }
    }
    void ShowNextLine()
    {
        //Debug.Log(currentLevelIndex);
        if (isAfterBattle)
        {
            dialogues[currentLevelIndex].textUI.gameObject.SetActive(true);
            dialogues[currentLevelIndex].textUI.text = dialogues[currentLevelIndex].content;
            return;
        }
        if (currentLevelIndex < dialogues.Count)
        {
            dialogues[currentLevelIndex].textUI.gameObject.SetActive(true);
            typingCoroutine = StartCoroutine(TypeText(dialogues[currentLevelIndex]));

        }
       
    }

    void showResultLine()
    {
        if (currentLevelIndex < result.Count)
        {
            result[currentLevelIndex].textUI.gameObject.SetActive(true);
            // Sửa lỗi: Truyền result[currentLevelIndex] thay vì dialogues
            typingCoroutine = StartCoroutine(TypeText(result[currentLevelIndex]));
        }
    }

    IEnumerator TypeText(DialogueLine line)
    {
        isTyping = true;

        // Đảm bảo text đã được gán đầy đủ vào component
        line.textUI.text = line.content;
        line.textUI.maxVisibleCharacters = 0;

        int totalCharacters = line.content.Length;
        for (int i = 0; i <= totalCharacters; i++)
        {
            line.textUI.maxVisibleCharacters = i;
            yield return new WaitForSeconds(0.03f);
        }

        isTyping = false;
    }
    void FinishLineImmediately()
    {
        if (typingCoroutine != null) StopCoroutine(typingCoroutine);
        isTyping = false;

        if (!isAfterBattle)
        {
            dialogues[currentLevelIndex].textUI.maxVisibleCharacters = dialogues[currentLevelIndex].content.Length;
        }
        else
        {
            result[currentLevelIndex].textUI.maxVisibleCharacters = result[currentLevelIndex].content.Length;
        }
    }

    void PrepareUI()
    {
        foreach (var line in dialogues)
        {
            if (line.textUI == null) continue;
            line.textUI.text = line.content; // Gán trước để cố định kích thước
            line.textUI.maxVisibleCharacters = 0;
            line.textUI.gameObject.SetActive(false);
        }
        foreach (var line in result)
        {
            if (line.textUI == null) continue;
            line.textUI.text = line.content; // Gán trước để cố định kích thước
            line.textUI.maxVisibleCharacters = 0;
            line.textUI.gameObject.SetActive(false);
        }
    }
}