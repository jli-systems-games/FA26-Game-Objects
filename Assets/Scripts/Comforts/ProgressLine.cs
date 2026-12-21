using UnityEngine;
using UnityEngine.UI;

public class ProgressLine : MonoBehaviour
{
    public PullMotion motion;
    public Attachment attachment;
    public EffortCounter effort;
    public Image done;
    public Image potential;

    void Update()
    {
        float extra;
        if (effort.zone != 0 && motion.side != effort.zone) extra = effort.pending;
        else extra = effort.Value(attachment.Ratio(effort.zone));
        done.fillAmount = effort.effort / effort.needed;
        potential.fillAmount = (effort.effort + extra) / effort.needed;
    }
}