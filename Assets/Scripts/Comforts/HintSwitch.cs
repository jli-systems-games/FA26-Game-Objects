using UnityEngine;

public class HintSwitch : MonoBehaviour
{
    public PullMotion motion;
    public EffortCounter effort;
    public GameObject startHint;
    public GameObject holdHint;
    public GameObject stayHint;
    public float stayHintTime = 4f;

    void Update()
    {
        bool playing = !effort.ended;
        bool start = playing && motion.side == 0;
        bool hold = playing && motion.leaving && motion.strain > 0.2f;
        bool stay = playing && !hold && effort.lastGain < 0.05f && effort.time - effort.arriveTime < stayHintTime;
        startHint.SetActive(start);
        holdHint.SetActive(hold);
        stayHint.SetActive(stay);
    }
}