using System.Collections;
using UnityEngine;

public class OVRHandRenderSwitcher : MonoBehaviour
{
    private bool _init;
    private bool _shouldRender;

    private OVRMeshRenderer.IOVRMeshRendererDataProvider _dataProvider;
    private GameObject _handObject;
    
    private void Update()
    {
        if (!_init)
        {
            Init();
        }

        if (_dataProvider != null)
        {
            var data = _dataProvider.GetMeshRendererData();
            _shouldRender = data.IsDataValid && data.IsDataHighConfidence;
        }

        if (_handObject.activeSelf)
        {
            if (!_shouldRender)
                _handObject.SetActive(false);
        }
        else
        {
            if (_shouldRender)
                _handObject.SetActive(true);
        }
    }

    private void Init()
    {
        _dataProvider = GetComponent<OVRMeshRenderer.IOVRMeshRendererDataProvider>();
        _handObject = transform.GetChild(0).gameObject;
        _init = true;
    }
}
