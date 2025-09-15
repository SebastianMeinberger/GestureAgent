using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using i5.Toolkit.Core.OpenAI;
 public class Test : MonoBehaviour
{
    void Start()
    {
        Request req = new Request();
        StartCoroutine(co(req));
    }

    IEnumerator co(Request req)
    {
        yield return RequestHandler.Upload(req);
        Debug.Log(req.answer);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
