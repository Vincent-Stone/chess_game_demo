using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class FineTile : MonoBehaviour
{
    public Tilemap[] tilemaps;
    [SerializeField] int level = 0;
    [SerializeField]float alphaStep = 0.3f;
    int maxLevel => tilemaps.Length;
    Vector3 mousePos;
    [SerializeField]Transform mouse;
    [Header("ÍßÆ¬")]
    public Tile tile;
    [SerializeField] Vector3Int cellPos;
    
    // Start is called before the first frame update
    void Start()
    {
        tilemaps = transform.GetComponentsInChildren<Tilemap>(false);
        foreach(var tilemap in tilemaps)
        {
            tilemap.transform.GetComponent<TilemapRenderer>().sortingOrder = Array.IndexOf(tilemaps, tilemap);
        }
    }

    // Update is called once per frame
    void Update()
    {
        mousePos= Camera.main.ScreenToWorldPoint(Input.mousePosition);
        cellPos = tilemaps[level].WorldToCell(mousePos);
        tile = tilemaps[level].GetTile<Tile>(cellPos);
        if (tile != null)
        {
            mouse.position = tilemaps[level].CellToWorld(cellPos) + new Vector3(0.5f, 0.5f, 0);
        }
        if (Input.mouseScrollDelta.y > 0)
        {
            level = Math.Min(level + 1, maxLevel-1);
        }
        else if (Input.mouseScrollDelta.y < 0)
        {
            level = Math.Max(level - 1, 0);
        }
        int i=maxLevel-1;
        for(i = maxLevel - 1; i > level; i--)
        {
            tilemaps[i].color=new Color(1, 1, 1, 0);
        }
        tilemaps[level].color = new Color(1, 1, 1, 1);
        for (i = level-1; i >=0; i--)
        {
            tilemaps[i].color = new Color(tilemaps[i + 1].color.a - alphaStep, tilemaps[i + 1].color.a - alphaStep, tilemaps[i + 1].color.a - alphaStep, tilemaps[i + 1].color.a - alphaStep);
        }
    }
}
