using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_RouteMap : MonoBehaviour
{
    public Text text_BusNum;
    public Text text_FirstStation;
    public Text text_LastStation;
    public Text[] text_StationNames;

    public void SetData(BusInfoData data)
    {
        text_BusNum.text = data.busNum.ToString();
        text_FirstStation.text = data.firstStationName;
        text_LastStation.text = data.lastStationName;

        for (int i = 0; i < text_StationNames.Length; i++)
        {
            text_StationNames[i].text = data.stationInfoList[i].stationName;
        }
    }
}