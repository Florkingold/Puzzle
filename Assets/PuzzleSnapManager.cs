using UnityEngine;


public class PuzzleSnapManager : MonoBehaviour
{
    public static PuzzleSnapManager Instance;


    public float snapDistance = 40f;



    private void Awake()
    {
        Instance = this;
    }



    public void CheckPiece(PuzzlePiece current)
    {
        foreach (PuzzlePiece other in PuzzleManager.Instance.pieces)
        {
            if (other == current)
                continue;


            if (current.group == other.group)
                continue;


            TryConnect(current, other);
        }
    }



    private void TryConnect(
        PuzzlePiece a,
        PuzzlePiece b)
    {

        if (!IsNeighbour(a, b))
            return;



        RectTransform ra =
            a.GetComponent<RectTransform>();

        RectTransform rb =
            b.GetComponent<RectTransform>();



        Vector2 correctOffset =
            b.correctPosition -
            a.correctPosition;



        Vector2 currentOffset =
            rb.anchoredPosition -
            ra.anchoredPosition;



        float distance =
            Vector2.Distance(
                correctOffset,
                currentOffset);



        if (distance > snapDistance)
            return;



        // куда надо сдвинуть группу B
        Vector2 move =
            correctOffset -
            currentOffset;



        b.group.Move(move);



        // теперь соединяем группы
        PuzzleGroup groupA = a.group;
        PuzzleGroup groupB = b.group;



        groupA.AddGroup(groupB);



        // ставим точно на место
        SnapGroupToPosition(
            groupA,
            a);



        PuzzleManager.Instance.CheckWin();
    }





    private void SnapGroupToPosition(
        PuzzleGroup group,
        PuzzlePiece piece)
    {
        RectTransform rt =
            piece.GetComponent<RectTransform>();


        Vector2 delta =
            piece.correctPosition -
            rt.anchoredPosition;


        group.Move(delta);
    }





    private bool IsNeighbour(
        PuzzlePiece a,
        PuzzlePiece b)
    {

        int dx =
            Mathf.Abs(
                a.column -
                b.column);


        int dy =
            Mathf.Abs(
                a.row -
                b.row);



        return dx + dy == 1;
    }
}