using UnityEngine;
using UnityEngine.UI; 
using TMPro;        

public class DialogueSystem : MonoBehaviour
{
    public TextMeshProUGUI dialogueBox;
    public GameObject fence;        
    public GameObject choicePanel;     
    public GameObject dialoguePanel;  


    public void SelectChoiceYes()
    {

        if (choicePanel != null) choicePanel.SetActive(true); 
        choicePanel.SetActive(false); 

        if (dialogueBox != null) 
        {
            dialogueBox.text = "NPC: Trông cậy vào cậu đấy!";
            Debug.Log("Da doi chu thanh cong!"); // Kiểm tra ở bảng Console
        }

        // 3. Hạ hàng rào
        if (fence != null) fence.SetActive(false);

        CancelInvoke("EndDialogue"); // Xóa các lệnh chờ cũ
        Invoke("EndDialogue", 2.5f); 
    }
    void EndDialogue()
    {
        dialoguePanel.SetActive(false);
    }
}