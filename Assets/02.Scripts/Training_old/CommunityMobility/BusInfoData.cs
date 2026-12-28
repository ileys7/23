using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class BusInfoData
{
    public int busNum;
    public List<StationInfoData> stationInfoList = new List<StationInfoData>();
    public string firstStationName;
    public string lastStationName;
}

[System.Serializable]
public class StationInfoData
{
    public string stationName;
    public AudioClip infoVoice;
}
