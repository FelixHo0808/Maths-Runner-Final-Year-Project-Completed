using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonTextShift : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Tooltip("Drag your Text (TMP) object here")]
    public RectTransform textTransform;

    [Tooltip("How far down the text should move (negative numbers move it down)")]
    public float shiftAmountY = -8f;

    private Vector3 originalPosition;

    void Start()
    {
        if (textTransform != null)
        {
            originalPosition = textTransform.localPosition;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (textTransform != null)
        {
            // Move the text down when pressed
            textTransform.localPosition = originalPosition + new Vector3(0, shiftAmountY, 0);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (textTransform != null)
        {
            // Snap the text back to normal when released
            textTransform.localPosition = originalPosition;
        }
    }
}