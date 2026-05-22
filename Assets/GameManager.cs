using UnityEngine;
using TMPro;
using UnityEngine.UI; 
using UnityEngine.SceneManagement; 
using System.Collections.Generic; 
using System.Collections; 

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Cấu hình Hội thoại")]
    public GameObject dialoguePanel;
    public TextMeshProUGUI questionText, btnAText, btnBText; 
    private bool isOptionATruth, isStoryMode;

    [Header("Sanity & Máu")]
    public TextMeshProUGUI sanityText;
    public int sanity = 100, currentHP = 20; 
    public Image[] hearts; 
    public Sprite fullHeartSprite, halfHeartSprite, emptyHeartSprite;

    [Header("Cấu hình Quái vật & Game Over")]
    public GameObject enemyPrefab, gameOverPanel;
    public Transform dautruong; 
    public GameObject Fence; // ĐÃ THÊM: Biến chứa Hàng rào
    [HideInInspector] public int nutVuaBam = 0;
    [HideInInspector] public Vector3 vitricu;

    [Header("Hệ thống Túi đồ & Thông báo")]
    public List<ItemData> inventory = new List<ItemData>(); 
    public Image[] slotIcons; 
    public TextMeshProUGUI thongBaoText; 

    private GameObject currentInteractObj; 

    void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        UpdateSanityUI(); UpdateHeartsUI(); UpdateInventoryUI(); 
        dialoguePanel?.SetActive(false);
        gameOverPanel?.SetActive(false); 
        thongBaoText?.gameObject.SetActive(false); 
    }

    // Thông báo
    public void HienThongBao(string noiDung)
    {
        if (!thongBaoText) return;
        thongBaoText.text = noiDung;
        thongBaoText.gameObject.SetActive(true);
        StopAllCoroutines(); 
        StartCoroutine(TatThongBao()); 
    }
    
    private IEnumerator TatThongBao()
    {
        yield return new WaitForSeconds(2f); 
        thongBaoText?.gameObject.SetActive(false); 
    }

    // Hội thoại
    public void ShowDialogue(GameObject interactObj, string question, string ansA, string ansB, bool isA_Truth)
    {
        isStoryMode = false; currentInteractObj = interactObj; isOptionATruth = isA_Truth; 
        SetupDialogueUI(question, ansA, ansB);
    }

    public void ShowStoryDialogue(string question, string ansA, string ansB)
    {
        isStoryMode = true; SetupDialogueUI(question, ansA, ansB);
    }

    private void SetupDialogueUI(string question, string ansA, string ansB)
    {
        if (questionText) questionText.text = question;
        if (btnAText) btnAText.text = ansA;
        if (btnBText) btnBText.text = ansB;
        dialoguePanel?.SetActive(true);
        Time.timeScale = 0f; 
    }

    public void NhanNutA() { nutVuaBam = 1; XuLyChung(isOptionATruth); }
    public void NhanNutB() { nutVuaBam = 2; XuLyChung(!isOptionATruth); }
    
    private void XuLyChung(bool chonDung)
    {
        if (isStoryMode) { DongThoaiCotTruyen(); return; }
        if (chonDung) DongThoaiCotTruyen(); 
        else XuLySai();
        
        if (currentInteractObj) Destroy(currentInteractObj);
    }

    public void NhanNutX()
    {
        nutVuaBam = 3; DongThoaiCotTruyen();
        if (currentInteractObj && GameObject.FindGameObjectWithTag("Player") is GameObject p)
            p.transform.position += (p.transform.position - currentInteractObj.transform.position).normalized * 1.5f;
    }

    private void DongThoaiCotTruyen()
    {
        isStoryMode = false; Time.timeScale = 1f; 
        dialoguePanel?.SetActive(false);
    }

    private void XuLySai()
    {
        TruSanity(10);
        currentInteractObj?.GetComponent<ChestEvent>()?.TrieuHoiQuaiVat();
        DongThoaiCotTruyen();
    }

    // Sanity & HP
    public void TruSanity(int amount) { sanity -= amount; UpdateSanityUI(); }

    private void UpdateSanityUI()
    {
        if (!sanityText) return;
        sanityText.text = $"Sanity: {sanity}%";
        sanityText.color = sanity <= 30 ? Color.red : Color.white; 
    }

    public void TakeDamage(int damage)
    {
        currentHP = Mathf.Max(0, currentHP - damage); UpdateHeartsUI(); 
        if (currentHP <= 0) Die();
    }

    private void Die() { gameOverPanel?.SetActive(true); Time.timeScale = 0f; }
    
    public void TryAgain() { Time.timeScale = 1f; SceneManager.LoadScene(SceneManager.GetActiveScene().name); }

    public void UpdateHeartsUI()
    {
        for (int i = 0; i < hearts.Length; i++)
            hearts[i].sprite = currentHP >= (i + 1) * 2 ? fullHeartSprite : (currentHP == (i + 1) * 2 - 1 ? halfHeartSprite : emptyHeartSprite);
    }

    // item 
    public void AddItem(ItemData newItem)
    {
        if (inventory.Count < slotIcons.Length) { inventory.Add(newItem); UpdateInventoryUI(); }
        else HienThongBao("! Túi đồ đã đầy !");
    }

    public void RemoveItem(string name) { inventory.Remove(inventory.Find(i => i.itemName == name)); UpdateInventoryUI(); }

    public bool CheckHasItem(string name) => inventory.Exists(i => i.itemName == name);

    public void UpdateInventoryUI()
    {
        for (int i = 0; i < slotIcons.Length; i++)
        {
            bool hasItem = i < inventory.Count;
            slotIcons[i].sprite = hasItem ? inventory[i].itemIcon : null;
            slotIcons[i].color = hasItem ? Color.white : new Color(0, 0, 0, 0); 
        }
    }

    public void ChienThangVeLang()
    {
        if (GameObject.FindGameObjectWithTag("Player") is GameObject p) p.transform.position = vitricu; 
        if (Fence) Fence.SetActive(false); // Mở rào trong im lặng!
    }
}