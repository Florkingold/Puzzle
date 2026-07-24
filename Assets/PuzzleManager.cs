using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PuzzleManager : MonoBehaviour
{
    public static PuzzleManager Instance;

    public Sprite sourceImage;
    public GameObject piecePrefab;
    public RectTransform puzzlePanel;
    public GameObject winPanel;

    public int columns = 4;
    public int rows = 3;

    public List<PuzzlePiece> pieces = new List<PuzzlePiece>();

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        CreatePuzzle();

        if (winPanel != null)
            winPanel.SetActive(false);
    }


    private void CreatePuzzle()
    {
        Texture2D texture = sourceImage.texture;

        float scale = 0.2f; //сподіваюся це пофіксить розмір

        float width = (sourceImage.rect.width / columns) * scale;
        float height = (sourceImage.rect.height / rows) * scale;

        int id = 0;


        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {

                Rect rect = new Rect(
                    sourceImage.rect.x + x * width,
                    sourceImage.rect.y + (rows - y - 1) * height,
                    width,
                    height);


                Sprite sprite = Sprite.Create(
                    texture,
                    rect,
                    new Vector2(0.5f, 0.5f),
                    sourceImage.pixelsPerUnit);



                GameObject obj = Instantiate(
                    piecePrefab,
                    puzzlePanel);



                Image img = obj.GetComponent<Image>();
                img.sprite = sprite;



                RectTransform rt =
                    obj.GetComponent<RectTransform>();


                rt.sizeDelta =
                    new Vector2(width, height);



                Vector2 correctPosition =
                    new Vector2(
                        -puzzlePanel.rect.width / 2 +
                        width / 2 +
                        x * width,

                        puzzlePanel.rect.height / 2 -
                        height / 2 -
                        y * height);



                rt.anchoredPosition =
                    new Vector2(
                        Random.Range(
                        -puzzlePanel.rect.width / 2,
                        puzzlePanel.rect.width / 2),

                        Random.Range(
                        -puzzlePanel.rect.height / 2,
                        puzzlePanel.rect.height / 2));



                PuzzlePiece piece =
                    obj.GetComponent<PuzzlePiece>();


                piece.Setup(
                    id,
                    x,
                    y,
                    correctPosition,
                    width,
                    height);


                pieces.Add(piece);

                id++;
            }
        }
    }



    public void CheckWin()
    {
        PuzzleGroup group =
            pieces[0].group;


        foreach (PuzzlePiece p in pieces)
        {
            if (p.group != group)
                return;
        }


        if (WinManager.Instance != null)
            WinManager.Instance.Victory();
    }
}