using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class ShowcaseMenu : MonoBehaviour
{
    [SerializeField] private CanvasGroup _menu;
    [SerializeField] private Button _playButton, _quitButton;
    [SerializeField] private string _gameScene;
    [SerializeField] private PlayableDirector _playTimeline;

    private void Start()
    {
        _playButton.onClick.AddListener(Play);
        _quitButton.onClick.AddListener(Quit);
        _playTimeline.stopped += LoadGameScene;
    }

    private void Play()
    {
        _menu.interactable = false;
        _playTimeline.Play();
    }

    private void LoadGameScene(PlayableDirector _) => SceneManager.LoadScene(_gameScene);

    private void Quit() => Application.Quit();

    private void OnDestroy() => _playTimeline.stopped -= LoadGameScene;
}
