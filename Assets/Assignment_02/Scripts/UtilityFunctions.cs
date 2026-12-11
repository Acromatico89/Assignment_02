using UnityEngine;

public class UtilityFunctions : MonoBehaviour
{
   public static bool IsAnimationFinished(Animator animator, string animationName)
   {
      if (animator ==  null) return true;

      // get current state
      AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

      if (stateInfo.IsName(animationName))
      {
         // check if state finished
         return stateInfo.normalizedTime >= 1.0f;
      }

      return true;
   }

   // plays the animation only if it's not already playing, so it won't restart every frame
   public static void PlayAnimation(Animator animator, string animationName)
   {
      if (animator == null) return;

      if (!animator.GetCurrentAnimatorStateInfo(0).IsName(animationName))
         animator.Play(animationName);
   }

   public static void FaceDirection(Transform target, float directionX, float originalScaleX)
   {
      if (target == null || directionX == 0) return;

      float scaleX = directionX < 0 ? -originalScaleX : originalScaleX;
      target.localScale = new Vector3(scaleX, target.localScale.y, target.localScale.z);
   }
}
