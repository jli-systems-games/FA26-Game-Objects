using UnityEngine;
using System.Collections;

public static class AnimPlayer
{
    public static IEnumerator PlayAnimation(
        Animator animator, string animationName, bool checkState = false)
    {
        int state = Animator.StringToHash(
            animator.GetLayerName(0) + "." + animationName);

        if (checkState && !animator.HasState(0, state))
            yield break;

        animator.Play(state, 0, 0f);

        yield return null;

        yield return new WaitUntil(() =>
            animator.GetCurrentAnimatorStateInfo(0).fullPathHash == state &&
            animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f);
    }
}