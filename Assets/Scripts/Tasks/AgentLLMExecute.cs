using System;
using System.Collections.Generic;
using i5.VirtualAgents.BehaviourTrees;
using UnityEngine;

namespace i5.VirtualAgents.AgentTasks
{
    public class AgentLLMExecute : AgentBaseTask, ISerializable
    {
        public string callID;
        private List<ITask> globalTasks;
        private int callNumber;

        public override void StartExecution(Agent executingAgent)
        {
            base.StartExecution(executingAgent);
            globalTasks = executingAgent.GetComponent<BehaviourTreeRunner>().globalTasks;
            callNumber = Convert.ToInt32(callID) - 1;
        }


        public override TaskState EvaluateTaskState()
        {
            return globalTasks[callNumber].Tick(executingAgent);
        }

        public override void StopExecution()
        {
            globalTasks[callNumber].Reset();
        }

        public void Serialize(SerializationDataContainer serializer)
        {
            serializer.AddSerializedData("Call ID", callID);
        }

        public void Deserialize(SerializationDataContainer serializer)
        {
            callID = serializer.GetSerializedString("Call ID");
        }
    }
}