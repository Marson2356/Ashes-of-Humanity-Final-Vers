using NUnit.Framework;
using UnityEngine;

public class DrawVisualGrid : MonoBehaviour
{
    [SerializeField] private GameObject plane; 
    [SerializeField] private LineRenderer linePrefab;

    private LineRenderer[] gridLines;
    private int gridSizeX, gridSizeZ;

    private void Start()
    {
        SetGridSize();
        GenerateGrid();
        SetGridVisible(false);
    }

    private void SetGridSize()
    {
        if (plane == null)
            return;
        
        Renderer planeRenderer = plane.GetComponent<Renderer>();
        if (planeRenderer == null)
        {
            Debug.LogError("Plane does not have a Renderer!");
            return;
        }

        gridSizeX = Mathf.RoundToInt(planeRenderer.bounds.size.x / Scripts.GlobalSettings.CellSize);
        gridSizeZ = Mathf.RoundToInt(planeRenderer.bounds.size.z / Scripts.GlobalSettings.CellSize);
    }

    private void GenerateGrid()
    {
        int totalLines = (gridSizeX + 1) + (gridSizeZ + 1);
        gridLines = new LineRenderer[totalLines];

        int index = 0;
        
        if (plane == null)
            return;
        
        Vector3 planePos = plane.transform.position;

        for (int x = 0; x <= gridSizeX; x++)
        {
            gridLines[index] = Instantiate(linePrefab, transform);
            float xPos = planePos.x - (gridSizeX * Scripts.GlobalSettings.CellSize / 2) + x * Scripts.GlobalSettings.CellSize;
            gridLines[index].SetPosition(0, new Vector3(xPos, planePos.y, planePos.z - gridSizeZ * Scripts.GlobalSettings.CellSize / 2));
            gridLines[index].SetPosition(1, new Vector3(xPos, planePos.y, planePos.z + gridSizeZ * Scripts.GlobalSettings.CellSize / 2));
            index++;
        }

        for (int z = 0; z <= gridSizeZ; z++)
        {
            gridLines[index] = Instantiate(linePrefab, transform);
            float zPos = planePos.z - (gridSizeZ * Scripts.GlobalSettings.CellSize / 2) + z * Scripts.GlobalSettings.CellSize;
            gridLines[index].SetPosition(0, new Vector3(planePos.x - gridSizeX * Scripts.GlobalSettings.CellSize / 2, planePos.y, zPos));
            gridLines[index].SetPosition(1, new Vector3(planePos.x + gridSizeX * Scripts.GlobalSettings.CellSize / 2, planePos.y, zPos));
            index++;
        }
    }

    public void SetGridVisible(bool isVisible)
    {
        if (gridLines == null) return;
        foreach (var line in gridLines)
        {
            if (line != null) line.enabled = isVisible;
        }
    }
}
