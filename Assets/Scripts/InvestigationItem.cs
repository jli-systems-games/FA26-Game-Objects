using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class InvestigationItem : MonoBehaviour
{
    [Header("Displayed when this object is clicked")]
    [TextArea(3, 8)]
    [SerializeField] private string investigationText;

    private TypewriterText typewriterText;
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        typewriterText = FindObjectOfType<TypewriterText>();

        button.onClick.AddListener(Investigate);
    }

    private void Investigate()
    {
        if (typewriterText != null)
        {
            typewriterText.ShowText(investigationText);
        }
    }
}