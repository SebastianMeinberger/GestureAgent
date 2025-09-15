using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using Unity.VisualScripting;

public class ChatManager : MonoBehaviour
{
    public GameObject SpeechbubbleAgentPrefab;
    public GameObject SpeechbubbleUserPrefab;
    public GameObject MessageContainer;
    public GameObject Spacer;

    private float contentHeight = 0;
    private float lastMassageHeight = 0;
    private GameObject lastMessageObj;

    //List<GameObject> Messages = new();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void WriteMessage(string message, bool agent)
    {
        lastMessageObj = Instantiate(agent ? SpeechbubbleAgentPrefab : SpeechbubbleUserPrefab, MessageContainer.transform);
        Spacer.transform.SetSiblingIndex(lastMessageObj.transform.GetSiblingIndex());
        var text = lastMessageObj.GetComponentInChildren<TMP_Text>();
        text.text = message;
        StartCoroutine(DelayedRebuild(lastMessageObj));
    }

    public IEnumerator DelayedRebuild(GameObject textObject)
    {
        yield return null;
        // Rebuilds automatically, but only after the next message is written. So this causes a rebuild after one frame instead.
        LayoutRebuilder.MarkLayoutForRebuild(MessageContainer.GetComponent<RectTransform>());

        // Adjust container height
        lastMassageHeight = (textObject.transform as RectTransform).sizeDelta.y + 5;
        var containerTransform = (MessageContainer.transform as RectTransform);
        contentHeight += lastMassageHeight;
        if (contentHeight > containerTransform.sizeDelta.y)
        {
            containerTransform.sizeDelta += new Vector2(0, lastMassageHeight);
            containerTransform.position += new Vector3(0, lastMassageHeight, 0);
        }
    }

    public void UpdateLastText(string message)
    {
        var text = lastMessageObj.GetComponentInChildren<TMP_Text>();
        text.text += message;
        StartCoroutine(DelayedResize(lastMessageObj));
    }

        public IEnumerator DelayedResize(GameObject textObject)
    {
        yield return null;
        // Rebuilds automatically, but only after the next message is written. So this causes a rebuild after one frame instead.
        LayoutRebuilder.MarkLayoutForRebuild(MessageContainer.GetComponent<RectTransform>());

        // Adjust container height
        float textHeight = (textObject.transform as RectTransform).sizeDelta.y + 5;
        float textHeigtDelta = textHeight - lastMassageHeight;
        if (textHeigtDelta > 0.01)
        {
            lastMassageHeight = textHeight;
            var containerTransform = (MessageContainer.transform as RectTransform);
            contentHeight += textHeigtDelta;
            if (contentHeight > containerTransform.sizeDelta.y)
            {
                containerTransform.sizeDelta += new Vector2(0, textHeigtDelta);
                containerTransform.position += new Vector3(0, textHeigtDelta, 0);
            }
        }
    }
}
