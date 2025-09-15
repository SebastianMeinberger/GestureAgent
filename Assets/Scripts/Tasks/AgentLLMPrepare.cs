using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using i5.Toolkit.Core.OpenAI;
using i5.VirtualAgents.BehaviourTrees;
using Newtonsoft.Json.Linq;

namespace i5.VirtualAgents.AgentTasks
{
	public class AgentLLMPrepare : AgentLLMTask, ISerializable
	{
		// Only execute the prepare part
		public override TaskState EvaluateTaskState()
		{
			TaskState childState = TaskState.Success;
			foreach (BehaviourTreeTask child in executingChildren)
			{
				if (child.TickPrepare(executingAgent) == TaskState.Fetching)
				{
					childState = TaskState.Running;
				}
			}
			if (!requestAnswered)
			{
				return TaskState.Running;
			}
			return childState;
		}

		public override void StopExecution()
		{
			// Write the child tasks to the blackboard
			List<ITask> globalTask = executingAgent.GetComponent<BehaviourTreeRunner>().globalTasks;
			foreach (KeyValuePair<string, BehaviourTreeTask> child in behaviourTreeTasks)
			{
				globalTask.Add(child.Value);
			}
        }
	}
}
