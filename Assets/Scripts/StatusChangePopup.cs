using System.Collections;
using UnityEngine;
using TMPro;

public class StatusChangePopup : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text popupText;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Animation")]
    [SerializeField] private float duration = 1f;
    [SerializeField] private float moveDistance = 50f;


    public void Play(int amount)
    {
        if (amount == 0)
        {
            Destroy(gameObject);
            return;
        }

        popupText.text = amount > 0
            ? $"+ {amount}"
            : amount.ToString();

        popupText.color = amount > 0
            ? Color.green
            : Color.red;

        StartCoroutine(AnimatePopup());
    }

    private IEnumerator AnimatePopup()
    {
        Vector3 startPosition = transform.localPosition;
        Vector3 endPosition = startPosition + Vector3.up * moveDistance;

        float elapsed = 0f;

        while(elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsed / duration);

            transform.localPosition = Vector3.Lerp(
                startPosition,
                endPosition,
                progress
                );

            canvasGroup.alpha = 1f - progress;

            yield return null;
        }

        Destroy(gameObject);
    
    }
}
