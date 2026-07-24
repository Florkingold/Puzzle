using UnityEngine;
using UnityEngine.EventSystems;


public class PuzzlePiece : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    public int id;

    public int column;
    public int row;

    public Vector2 correctPosition;

    public float width;
    public float height;


    public PuzzleGroup group;


    private RectTransform rect;

    private Canvas canvas;


    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
    }



    public void Setup(
        int _id,
        int _column,
        int _row,
        Vector2 _correctPosition,
        float _width,
        float _height)
    {
        id = _id;

        column = _column;
        row = _row;

        correctPosition = _correctPosition;

        width = _width;
        height = _height;


        group = new PuzzleGroup();

        group.AddPiece(this);
    }



    private Vector2 lastMousePosition;



    public void OnBeginDrag(PointerEventData eventData)
    {
        lastMousePosition = eventData.position;


       
        transform.SetAsLastSibling();
    }



    public void OnDrag(PointerEventData eventData)
    {
        Vector2 delta =
            eventData.position -
            lastMousePosition;


        lastMousePosition =
            eventData.position;



        delta /= canvas.scaleFactor;



        if (group != null)
        {
            group.Move(delta);
        }
        else
        {
            rect.anchoredPosition += delta;
        }
    }



    public void OnEndDrag(PointerEventData eventData)
    {
        PuzzleSnapManager.Instance.CheckPiece(this);
    }
}