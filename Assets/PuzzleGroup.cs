using System.Collections.Generic;
using UnityEngine;


public class PuzzleGroup
{
    private List<PuzzlePiece> pieces =
        new List<PuzzlePiece>();


    public int Count
    {
        get
        {
            return pieces.Count;
        }
    }



    public List<PuzzlePiece> GetPieces()
    {
        return pieces;
    }



    public void AddPiece(PuzzlePiece piece)
    {
        if (pieces.Contains(piece))
            return;


        pieces.Add(piece);

        piece.group = this;
    }



    public void AddGroup(PuzzleGroup other)
    {
        if (other == this)
            return;



        foreach (PuzzlePiece piece in other.pieces)
        {
            AddPiece(piece);
        }


        other.pieces.Clear();
    }



    public void Move(Vector2 delta)
    {
        foreach (PuzzlePiece piece in pieces)
        {
            RectTransform rt =
                piece.GetComponent<RectTransform>();

            rt.anchoredPosition += delta;
        }
    }



    public void MoveTo(Vector2 position)
    {
        if (pieces.Count == 0)
            return;


        Vector2 current =
            pieces[0]
            .GetComponent<RectTransform>()
            .anchoredPosition;



        Vector2 delta =
            position - current;



        Move(delta);
    }
}