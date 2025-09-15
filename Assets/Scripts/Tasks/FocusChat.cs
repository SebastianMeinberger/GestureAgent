using i5.VirtualAgents;
using i5.VirtualAgents.AgentTasks;
using UnityEngine;
using TMPro;

public class FocusChat : AgentBaseTask, ISerializable
{
    public string input;
    private ChatManager chatManager;
    private TMP_InputField inputField;
    public override void StartExecution(Agent executingAgent)
    {
        chatManager = Object.FindAnyObjectByType<ChatManager>();
        inputField = chatManager.gameObject.GetComponentInChildren<TMP_InputField>();
        inputField.onSubmit.AddListener(OnSubmit);
        inputField.Select();
    }

    public override void StopExecution()
    {
        inputField.onSubmit.RemoveListener(OnSubmit);
        inputField.text = "";
    }

    public void OnSubmit(string text)
    {
        input = text;
        chatManager.WriteMessage(text, false);
        StopAsSucceeded();
    }

    public void Deserialize(SerializationDataContainer serializer)
    {
    }

    public void Serialize(SerializationDataContainer serializer)
    {
        serializer.AddSerializedData("Input",input);
    }
}
