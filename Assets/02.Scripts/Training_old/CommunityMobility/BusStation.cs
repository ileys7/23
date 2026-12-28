using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BusStation : MonoBehaviour
{
    public UI_RouteMap[] routeMaps;

    private void Start()
    {
        for (int i = 0; i < routeMaps.Length; i++)
            routeMaps[i].gameObject.SetActive(false);
    }

    public void SetRouteMap(List<BusInfoData> dataList)
    {
        int startIndex = 0;
        if (dataList.Count == 2)
        {
            startIndex = 1;
        }

        for (int i = 0; i < routeMaps.Length; i++)
        {
            routeMaps[i].gameObject.SetActive(false);
        }

        for (int i = 0; i < dataList.Count; i++)
        {
            routeMaps[i + startIndex].gameObject.SetActive(true);
            routeMaps[i + startIndex].SetData(dataList[i]);
        }
    }
}
