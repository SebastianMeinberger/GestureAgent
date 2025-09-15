using i5.VirtualAgents.BehaviourTrees;
using i5.VirtualAgents.AgentTasks;
using UnityEngine;

namespace i5.VirtualAgents.AgentTasks
{

    public class InitialiseBlackboard : AgentBaseTask, ISerializable
    {
        string currFunctionCallID;
        bool stop;
        string message;
        string messageID;
        public override void StartExecution(Agent executingAgent)
        {
            StopAsSucceeded();
        }
        public void Deserialize(SerializationDataContainer serializer)
        {
            //currFunctionCallID = serializer.GetSerializedString("Current Function Call ID");
            stop = serializer.GetSerializedBool("Stop");
            message = serializer.GetSerializedString("Message");
            //messageID = serializer.GetSerializedString("Message ID");
        }

        public void Serialize(SerializationDataContainer serializer)
        {
            //serializer.AddSerializedData("Current Function Call ID", currFunctionCallID);
            serializer.AddSerializedData("Stop", stop);
            serializer.AddSerializedData("Message", message);
            //serializer.AddSerializedData("Message ID", messageID);
        }
    }
}
