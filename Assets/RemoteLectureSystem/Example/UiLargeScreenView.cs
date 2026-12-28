using System;
using UnityEngine;
using UnityEngine.UI;

namespace RemoteLectureSystemExample
{
    public class UiLargeScreenView : MonoBehaviour
    {
        #region Editor
        public Button close;
        public RawImage rawImage;
        #endregion

        private void Awake()
        {
            close.onClick.AddListener(Close);
        }

        public void Open(Texture texture)
        {
            rawImage.texture = texture;

            gameObject.SetActive(true);
        }

        public void Close()
        {
            rawImage.texture = null;
            gameObject.SetActive(false);
        }
    }
}