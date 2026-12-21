using UnityEngine;
using UnityEngine.UI;

public class AttachRing : MonoBehaviour
{
    public PullMotion motion;
    public Attachment attachment;
    public Image ring;
    public Color colorA = new Color32(0xBD, 0x92, 0xCF, 255);
    public Color colorB = new Color32(0xDF, 0x55, 0x45, 255);

    void Update()
    {
        ring.fillAmount = attachment.Ratio(motion.side);
        if (motion.side < 0) ring.color = colorA;
        if (motion.side > 0) ring.color = colorB;
    }
}