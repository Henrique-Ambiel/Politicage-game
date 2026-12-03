
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class SplashManager : MonoBehaviour
{
    [Header("Video Settings")]
    [SerializeField] private VideoPlayer videoPlayer;
#if !UNITY_WEBGL || UNITY_EDITOR
    [SerializeField] private VideoClip videoClip;
#endif
    [SerializeField] private string webVideoFile = "splash.mp4";

    [Header("Scene Settings")]
    [SerializeField] private string nextScene = "MenuScene";

    [Header("Safety Settings")]
    [SerializeField] private float prepareTimeout = 15f;
    [SerializeField] private float playbackSafetyMargin = 10f;
    [SerializeField] private float fallbackPlaybackTimeout = 90f;

    private bool videoFinished;
    private bool videoFailed;

    private IEnumerator Start()
    {
        if (videoPlayer == null)
        {
            Debug.LogError("VideoPlayer não foi configurado!");
            yield return LoadNextScene();
            yield break;
        }

        videoPlayer.playOnAwake = false;
        videoPlayer.waitForFirstFrame = true;
        videoPlayer.skipOnDrop = true;
        videoPlayer.isLooping = false;

        // Configuração específica para WebGL
#if UNITY_WEBGL && !UNITY_EDITOR

        videoPlayer.source = VideoSource.Url;
        videoPlayer.url = Application.streamingAssetsPath
                          + "/" + webVideoFile;

#else

        // Windows e Android
        if (videoClip == null)
        {
            Debug.LogError("VideoClip não foi configurado!");
            yield return LoadNextScene();
            yield break;
        }

        videoPlayer.source = VideoSource.VideoClip;
        videoPlayer.clip = videoClip;

#endif

        videoPlayer.errorReceived += OnVideoError;
        videoPlayer.loopPointReached += OnVideoFinished;

        // Prepara o vídeo antes da reprodução
        videoPlayer.Prepare();

        float timer = 0f;

        while (!videoPlayer.isPrepared &&
               !videoFailed &&
               timer < prepareTimeout)
        {
            timer += Time.unscaledDeltaTime;
            yield return null;
        }

        if (videoFailed || !videoPlayer.isPrepared)
        {
            Debug.LogWarning("Falha ou timeout ao preparar o vídeo.");
            yield return LoadNextScene();
            yield break;
        }

        // Inicia a reprodução
        videoPlayer.Play();

        float playbackLimit = videoPlayer.length > 0
            ? (float)videoPlayer.length + playbackSafetyMargin
            : fallbackPlaybackTimeout;

        timer = 0f;

        // Aguarda o término real ou uma falha
        while (!videoFinished &&
               !videoFailed &&
               timer < playbackLimit)
        {
            timer += Time.unscaledDeltaTime;
            yield return null;
        }

        if (!videoFinished)
        {
            Debug.LogWarning("Vídeo não terminou normalmente.");
        }

        yield return LoadNextScene();
    }

    private void OnVideoFinished(VideoPlayer player)
    {
        videoFinished = true;
    }

    private void OnVideoError(VideoPlayer player, string message)
    {
        Debug.LogError("Erro na reprodução do vídeo: " + message);
        videoFailed = true;
    }

    private IEnumerator LoadNextScene()
    {
        if (videoPlayer != null)
        {
            videoPlayer.Stop();
            videoPlayer.errorReceived -= OnVideoError;
            videoPlayer.loopPointReached -= OnVideoFinished;
        }

        yield return SceneManager.LoadSceneAsync(nextScene);
    }
}
