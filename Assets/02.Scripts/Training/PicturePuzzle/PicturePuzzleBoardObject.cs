using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PicturePuzzleBoardObject : MonoBehaviour
{
    #region Editor
    public List<PicturePuzzlePieceObject> pieceList = new List<PicturePuzzlePieceObject>();
    #endregion

    private PicturePuzzlePieceObject[] _slot;
    private Vector3[] _positions;
    private Bounds[] _boundsArray;

    public event System.Action onComplete;

    //private void OnDrawGizmos()
    //{
    //    if (_boundsArray != null)
    //    {
    //        foreach (var bounds in _boundsArray)
    //        {
    //            Gizmos.DrawCube(bounds.center, bounds.size);
    //        }
    //    }
    //}

    public void Init()
    {
        _slot = new PicturePuzzlePieceObject[pieceList.Count];
        _positions = new Vector3[pieceList.Count];
        _boundsArray = new Bounds[pieceList.Count];

        for (int i = 0; i < pieceList.Count; i++)
        {
            pieceList[i].Init(i);

            _positions[i] = pieceList[i].transform.position;
            _boundsArray[i] = pieceList[i].GetBounds();
            //Debug.Log("BB " + _boundsArray[i]);

            pieceList[i].onUnSelect += OnUnSelect;
        }
    }

    public void Shuffle()
    {
        List<int> indexList = new List<int>();
        for (int i = 0; i < pieceList.Count; i++)
        {
            indexList.Add(i);
        }

        Util.ShuffleList(indexList);

        for (int i = 0; i < pieceList.Count; i++)
        {
            int rndIndex;
            do
            {
                rndIndex = Util.GetRandomListItem(indexList);
            } while (rndIndex == pieceList[i].CorrectIndex && i != pieceList.Count - 1);

            indexList.Remove(rndIndex);

            SetSlot(pieceList[i], rndIndex);
        }
    }

    public void SetActivePieces(bool active)
    {
        foreach (var piece in pieceList)
        {
            piece.gameObject.SetActive(active);
        }
    }

    public void SetImage(Texture2D texture)
    {
        foreach (var piece in pieceList)
        {
            piece.SetImage(texture);
        }
    }

    public bool IsAllCorrect()
    {
        for (int i = 0; i < _slot.Length; i++)
        {
            if (_slot[i].CorrectIndex != i)
                return false;
        }

        return true;
    }

    public void SetGrabEnable(bool enable)
    {
        foreach (var piece in pieceList)
        {
            piece.SetGrabEnable(enable);
        }
    }

    private void SetSlot(PicturePuzzlePieceObject piece, int slotNum)
    {
        _slot[slotNum] = piece;
        piece.SlotIndex = slotNum;
        piece.transform.position = _positions[slotNum];
        piece.transform.localRotation = Quaternion.identity;
    }

    private void OnUnSelect(GrabObjectBase grabObject)
    {
        var piece = grabObject as PicturePuzzlePieceObject;
        if (piece == null)
            return;

        int boundIndex = BoundPointIndex(piece);

        if (boundIndex == -1)
        {
            SetSlot(piece, piece.SlotIndex);
        }
        else
        {
            SetSlot(_slot[boundIndex], piece.SlotIndex);
            SetSlot(piece, boundIndex);
        }

        if (IsAllCorrect())
        {
            onComplete?.Invoke();
        }
    }

    private int BoundPointIndex(PicturePuzzlePieceObject piece)
    {
        for (int i = 0; i < _boundsArray.Length; i++)
        {
            if (_boundsArray[i].Contains(piece.transform.position))
            {
                return i;
            }
        }

        return -1;
    }
}