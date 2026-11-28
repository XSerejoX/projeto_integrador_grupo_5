using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelMenu : MonoBehaviour
{
    private const string OpenLevelSelectKey = "OpenLevelSelect";

    private AllManager _gerenciadorTotal;
    public Button[] buttons;
    public GameObject levelButtons;
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject levelPanel;
    [SerializeField] private LevelLoader levelLoader;
    public Image[] _estrelasImagens;
    public Sprite[] _spriteEstrelas = new Sprite[3];

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void RegisterSceneLoadedHandler()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }


    private void Start()
    {
        _gerenciadorTotal = FindAnyObjectByType<AllManager>();
        AtualizarEstrelas();
    }

    void AtualizarEstrelas()
    {
        int nivelAtual = 0;

        foreach(Image imagem in _estrelasImagens)
        {
            imagem.sprite = _spriteEstrelas[_gerenciadorTotal._estrelasQuantia[nivelAtual] -1];
            nivelAtual++;
        }

    }
    private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (PlayerPrefs.GetInt(OpenLevelSelectKey, 0) != 1)
            return;

        foreach (LevelMenu levelMenu in Resources.FindObjectsOfTypeAll<LevelMenu>())
        {
            if (levelMenu.gameObject.scene != scene)
                continue;

            levelMenu.OpenLevelSelect();
            return;
        }

        Debug.LogError($"Could not find a LevelMenu in scene '{scene.name}'.");
    }

    private void Awake()
    {
        ButtonsToArray();
        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].interactable = false;
        }
        for (int i = 0; i < unlockedLevel; i++)
        {
            buttons[i].interactable = true;
        }
    }

    private void OpenLevelSelect()
    {
        if (mainMenu == null || levelPanel == null)
        {
            Debug.LogError("Assign Main Menu and Level Panel on the LevelMenu component.", this);
            return;
        }

        mainMenu.SetActive(false);
        levelPanel.SetActive(true);
        PlayerPrefs.DeleteKey(OpenLevelSelectKey);
        PlayerPrefs.Save();
    }

    public void Load(int levelid)
    {
        levelLoader.OpenLevel(levelid);
    }

    void ButtonsToArray()
    {
        int childCount = levelButtons.transform.childCount;
        buttons = new Button[childCount];
        for (int i = 0; i < childCount; i++)
        {
            buttons[i] = levelButtons.transform.GetChild(i).gameObject.GetComponent<Button>();
        }
    }

}
