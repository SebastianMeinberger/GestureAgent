using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using Unity.VisualScripting;

namespace i5.VirtualAgents.AgentTasks
{
	/// <summary>
	/// Spawns a billboard speech bubble and prints the specified text.
	/// If a blackbox address is supplied, text is taken from blackbox
	/// </summary>/
    public class WriteToChat : AgentBaseTask, ISerializable
    {
		public string text;
        public bool agent;
		public float letterPerSec;
		public bool stopCall;
		public string currFunctionCallID;
		private ChatManager chatManager;
		private DateTime lastLetter;
		private Queue<char> remainingText;

        public override void StartExecution(Agent executingAgent)
		{
			chatManager = UnityEngine.Object.FindAnyObjectByType<ChatManager>();
			if (text == "")
			{
				StopAsSucceeded();
				return;
			}
			if (letterPerSec < 0.01)
			{
				chatManager.WriteMessage(text, agent);
				StopAsSucceeded();
			}
			else
			{
				remainingText = new Queue<char>(text.ToCharArray());
				if (parse())
				{
					StopAsFailed();
					return;
				}
				chatManager.WriteMessage(remainingText.Dequeue().ToString(), agent);
				lastLetter = DateTime.Now;
			}
		}

		public override TaskState EvaluateTaskState()
		{
			if (letterPerSec < 0.01 || remainingText.Count == 0)
			{
				return TaskState.Success;
			}

			if (parse())
			{
				return TaskState.Failure;
			}			

			if ((DateTime.Now - lastLetter).Seconds >= 1 / letterPerSec)
				{
					chatManager.UpdateLastText(remainingText.Dequeue().ToString());
				}


			return TaskState.Running;
        }

		private bool parse()
		{
			if (remainingText.Peek() == '<')
			{
				remainingText.Dequeue();
				if (remainingText.Peek() == '\\')
				{
					remainingText.Dequeue();
					stopCall = true;
				}
				else
				{
					stopCall = false;
				}
				currFunctionCallID = "";
				for (char c = remainingText.Dequeue(); c != '>'; c = remainingText.Dequeue())
				{
					currFunctionCallID += c;
				}
				text = new string(remainingText.ToArray());
				return true;
			}
			return false;
		}


		public void Serialize(SerializationDataContainer serializer)
		{
			serializer.AddSerializedData("Text", text);
			serializer.AddSerializedData("Agent", agent);
			serializer.AddSerializedData("Speed", letterPerSec);
			serializer.AddSerializedData("Stop Call", stopCall);
			serializer.AddSerializedData("Current Function Call ID", currFunctionCallID);
		}

		public void Deserialize(SerializationDataContainer serializer)
		{
			text = serializer.GetSerializedString("Text");
			agent = serializer.GetSerializedBool("Agent");
			letterPerSec = serializer.GetSerializedFloat("Speed");
		}
    }
}
