using UnityEngine;
using TMPro;

// Short contextual lines above the thread. Each line has a limit on how often it may appear,
// so they fade away once the player understands.
public class ComfortsHints : MonoBehaviour
{
    [Header("Hints")]
    public bool showHints = true;

    [Header("Parts (drag in)")]
    public TMP_Text text;
    public CanvasGroup group;

    ComfortsChapter c;
    string key = "";
    float alpha;
    int stayShown, longerShown, pullShown, pageShown;

    public void Init(ComfortsChapter chapter)
    {
        c = chapter;
        group.alpha = 0f;
    }

    string Want()
    {
        ComfortsPhysics p = c.physics;
        ComfortsProgress pr = c.progress;
        if (!showHints || !p.started || c.ending) return "";
        if (pr.backupTime - p.playTime < 5f) return "page";
        if (p.zone == 0) return "";
        float age = p.playTime - pr.arrivalTime;
        if (!pr.across && pr.done < 1f && pr.potential >= 1f) return "last";
        if (pr.weakInARow >= 2 && age < 5f) return "longer";
        if (pr.across || p.leaving || p.side != p.zone) return "";
        if (pr.ratio >= 0.6f && pr.effort < 0.05f) return "pull";
        if (pr.effort < 0.05f && pr.ratio < 0.6f && age < 8f) return "stay";
        return "";
    }

    bool UseOne(string k)
    {
        if (k == "stay") { if (stayShown >= 2) return false; stayShown++; }
        if (k == "longer") { if (longerShown >= 2) return false; longerShown++; }
        if (k == "pull") { if (pullShown >= 2) return false; pullShown++; }
        if (k == "page") { if (pageShown >= 1) return false; pageShown++; }
        return true;
    }

    string Line(string k)
    {
        if (k == "stay") return "Stay a little.\nWatch the line grow.";
        if (k == "longer") return "Stay a little longer.";
        if (k == "pull") return c.physics.zone < 0 ? "Hold D to pull away." : "Hold A to pull away.";
        if (k == "last") return "One last pull.";
        if (k == "page") return "The page is about to turn.";
        return "";
    }

    public void Tick(float dt)
    {
        string want = Want();
        if (want != key)
        {
            if (alpha > 0.02f)
            {
                alpha = Mathf.Max(0f, alpha - dt * 3f);
            }
            else
            {
                if (want != "" && !UseOne(want)) want = "";
                key = want;
                text.text = Line(key);
            }
        }
        else if (key != "") alpha = Mathf.Min(1f, alpha + dt * 2f);
        group.alpha = alpha;
    }
}
