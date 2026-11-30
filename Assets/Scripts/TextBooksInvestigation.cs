using UnityEngine;

public class TextBooksInvestigation : MonoBehaviour
{
    [TextArea(3, 8)]
    [SerializeField] private string investigationText;

    [SerializeField] private TypewriterText typewriterText;

    public void Investigate()
    {
        typewriterText.ShowText(investigationText);
    }
}