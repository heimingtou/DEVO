using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[System.Serializable]
public class DialogueLine
{
    public string content;            // Nội dung chữ
    public TMPro.TextMeshProUGUI textUI; // Cái Object Text nào sẽ hiển thị chữ này
}
public class StoryControll : MonoBehaviour
{

    public UnityEngine.Video.VideoPlayer videoPlayer;
    public GameObject videoUI;
    public GameObject dialogueCanvas; // Nhóm chứa tất cả các Text hội thoại

    [Header("Danh sách các câu thoại")]
    public List<DialogueLine> dialogues;

    private int currentLineIndex = 0;
    private bool isVideoFinished = false;
    private bool isTyping = false;
    private Coroutine typingCoroutine;
    // Start is called before the first frame update
    void Start()
    {
        videoUI.SetActive(true);
        dialogueCanvas.SetActive(false);
        videoPlayer.loopPointReached += (vp) => SwitchToDialogue();

        // Ẩn tất cả các Text lúc đầu
        foreach (var line in dialogues)
        {
           
            line.textUI.text = line.content;
            line.textUI.maxVisibleCharacters = 0;
            line.textUI.gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
            if (Input.GetKeyDown(KeyCode.Space))
            {
            handleChange();
            }
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                handleChange();
            }
        }
    }
    void handleChange()
    {
        if (!isVideoFinished)
        {
            SwitchToDialogue();
        }
        else if (isTyping)
        {
            FinishLineImmediately();
        }
        else
        {
            ShowNextLine();
        }
    }
    void SwitchToDialogue()
        {
            if (isVideoFinished) return;
            isVideoFinished = true;
            videoPlayer.Stop();
            videoUI.SetActive(false);
            dialogueCanvas.SetActive(true);
            ShowNextLine();
        }
    void ShowNextLine()
        {
            if (currentLineIndex < dialogues.Count)
            {
                // Bật Object Text tương ứng lên
                dialogues[currentLineIndex].textUI.gameObject.SetActive(true);
                typingCoroutine = StartCoroutine(TypeText(dialogues[currentLineIndex]));
            }
            else
            {
               // Debug.Log("Hết cốt truyện! Chuyển cảnh...");
                UnityEngine.SceneManagement.SceneManager.LoadScene("ChoseGun");
            }
        }

    IEnumerator TypeText(DialogueLine line)
    {
        isTyping = true;
        
        line.textUI.text = line.content;
        int totalCharacters = line.content.Length;

        for (int i = 0; i <= totalCharacters; i++)
        {
            
            line.textUI.maxVisibleCharacters = i;

            yield return new WaitForSeconds(0.02f);
        }

        isTyping = false;
        currentLineIndex++;
    }

    void FinishLineImmediately()
    {
        if (typingCoroutine != null) StopCoroutine(typingCoroutine);

        // CHỖ SỬA 4: Khi nhấn bỏ qua (skip), chỉ cần hiện toàn bộ ký tự đã dàn trang.
        dialogues[currentLineIndex].textUI.maxVisibleCharacters = dialogues[currentLineIndex].content.Length;

        isTyping = false;
        currentLineIndex++;
    }



}
