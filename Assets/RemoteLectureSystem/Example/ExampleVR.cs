using System.Collections;
using UnityEngine;

namespace RemoteLectureSystemExample
{
    public class ExampleVR : MonoBehaviour
    {
        public void Start()
        {
            StartCoroutine(ConnectCoroutine());
        }

        private IEnumerator ConnectCoroutine()
        {
            yield return new WaitForSeconds(3f);
            var client = FindObjectOfType<ExampleClient>();
            client.StartClient(client.captureCamera, 0, "192.168.1.214");
        }
    }
}

