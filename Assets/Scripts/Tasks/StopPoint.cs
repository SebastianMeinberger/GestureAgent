using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
namespace i5.VirtualAgents.AgentTasks
{
    public class StopPoint : Point
    {
        public override void StartExecution(Agent agent)
        {
            playTime = 1;
            aimTarget = new GameObject();
            aimScript = agent.GetComponent<RightArmPreset>();
            startTrigger = "PointingRight";
            animator = agent.GetComponent<Animator>();
            StopAsSucceeded();
        }

        public override void StopExecution()
        {
            base.StopExecution();
            Object.Destroy(aimTarget);
        }
    }
}
