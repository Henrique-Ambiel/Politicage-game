
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class PresidentNameTooltip : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Tooltip References")]
    [SerializeField] private GameObject tooltipPanel;
    [SerializeField] private TMP_Text tooltipText;

    private void Awake()
    {
        tooltipPanel.SetActive(false);
    }

    public void SetFullName(string fullName)
    {
        tooltipText.text = fullName;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        tooltipPanel.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        tooltipPanel.SetActive(false);
    }
}
