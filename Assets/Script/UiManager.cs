using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UiManager : MonoBehaviour
{
    public static UiManager Instance { get; private set; }

    [SerializeField] private Button inGameButton;
    [SerializeField] private GameObject inGameButtonObject;
    [Header("Cấu hình Menu ui ")]
    [SerializeField] private GameObject menuObject;
    [SerializeField] private Button resetButton;

    private PlayerInteract interactObject;
    private MovePlayer player;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        inGameButton.onClick.AddListener(OnTouchButton);
        resetButton.onClick.AddListener(OnClickReset);
        SceneManager.sceneLoaded += OnSceneLoaded;

        BindPlayer();
    }

    private void OnDisable()
    {
        inGameButton.onClick.RemoveListener(OnTouchButton);
        resetButton.onClick.RemoveListener(OnClickReset);
        SceneManager.sceneLoaded -= OnSceneLoaded;

        UnbindPlayer();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        HideMenuUi();
        HideInteractButton();
        BindPlayer();
    }

    private void BindPlayer()
    {
        UnbindPlayer();
        player = FindFirstObjectByType<MovePlayer>();
        if (player != null)
        {
            player.OnChangePlayerState += GetOnDeathState;
        }
    }

    private void UnbindPlayer()
    {
        if (player != null)
        {
            player.OnChangePlayerState -= GetOnDeathState;
            player = null;
        }
    }

    private void Start()
    {
        
        SetInteractButtonVisible(false);
        SetMenuUiVisible(false);
    }

    private void OnTouchButton()
    {
        interactObject.HandleInteract();
    }

    private void OnClickReset()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ReloadScene();
        }
    }

    private void GetOnDeathState(PlayerState state)
    {
        if (state != PlayerState.Death) return;
        ShowMenuUi();
        

    }

    public void ShowInteractButton()
    {
        SetInteractButtonVisible(true);
    }

    public void HideInteractButton()
    {
        SetInteractButtonVisible(false);
    }

    public void ShowMenuUi()
    {
        SetMenuUiVisible(true);
    }

    public void HideMenuUi()
    {
        SetMenuUiVisible(false);
    }

    public void GetInteractObjectInstance(PlayerInteract instance)
    {
        interactObject = instance;
    }

    public void SetInteractButtonVisible(bool isVisible)
    {
        if (inGameButtonObject != null)
        {
            inGameButtonObject.SetActive(isVisible);
        }
    }

    public void SetMenuUiVisible(bool isVisible)
    {
        if (menuObject != null)
        {
            menuObject.SetActive(isVisible);
        }
    }
}