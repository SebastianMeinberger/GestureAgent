using System.Collections;
using i5.Toolkit.Core.OpenAI;
using i5.VirtualAgents.BehaviourTrees;
using UnityEngine;
namespace i5.VirtualAgents.AgentTasks
{
    public class SchedulePoint : LLMPoint, ISerializable
    {
        public Vector3 pointPosition;
        private bool prepared;

        public override void StartExecution(Agent agent)
        {
            StartPointing();
        }

        // Override, to prevent the animation from starting once the request is answered
        public override IEnumerator WaitForRequest(Request request)
        {
            var coordinates = new LLMImageCoordinates();
            yield return RequestHandler.Upload(request, new ILLMFunction[] { coordinates }, false);
            var whiteboardManager = Object.FindFirstObjectByType<WhiteboardManager>();
            Sprite oldSprite = whiteboardManager.GetSprite();
            whiteboardManager.ChangeSprite(imageName);
            pointPosition = ImagePosToSpritePos(coordinates.x, coordinates.y);
            position = pointPosition;
            whiteboardManager.ChangeSprite(oldSprite);
            prepared = true;
        }

        public override void StartPrepare(Agent executingAgent)
        {
            base.StartExecution(executingAgent);
        }

        public override TaskState EvaluatePrepare()
        {
            return prepared ? TaskState.Ready : TaskState.Fetching;
        }

    }
}