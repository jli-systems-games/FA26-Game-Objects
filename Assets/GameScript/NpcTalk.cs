using System.Collections.Generic;
using UnityEngine;

public class NpcTalk : MonoBehaviour
{
    [TextArea(2, 4)]
    public string line;

    public string speakerName
    {
        get
        {
            Transform npc = transform;

            while (npc != null)
            {
                if (npc.CompareTag("Npc"))
                    return npc.name.Trim().ToUpperInvariant();

                npc = npc.parent;
            }

            return "";
        }
    }

    private Story player;
    private readonly HashSet<Collider2D> contacts = new HashSet<Collider2D>();

    void OnTriggerEnter2D(Collider2D other)
    {
        Story story = other.GetComponentInParent<Story>();

        if (story == null || !story.CompareTag("Player"))
            return;

        if (speakerName == "")
            return;

        player = story;

        if (contacts.Add(other) && contacts.Count == 1)
            player.EnterRange(this);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (contacts.Remove(other) && contacts.Count == 0)
            LeavePlayer();
    }

    void OnDisable()
    {
        contacts.Clear();
        LeavePlayer();
    }

    void LeavePlayer()
    {
        if (player != null)
            player.LeaveRange(this);

        player = null;
    }
}