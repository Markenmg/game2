using UnityEngine;

public class ProceduralTerrain : MonoBehaviour
{
    public int width = 256;
    public int depth = 256;
    public int height = 8;       // LOW vertical scale
    public float scale = 100f;   // HIGH scale for smooth wide terrain

    void Start()
    {
        Terrain terrain = GetComponent<Terrain>();
        terrain.terrainData = GenerateTerrain(terrain.terrainData);
    }

    TerrainData GenerateTerrain(TerrainData terrainData)
    {
        terrainData.heightmapResolution = width + 1;
        terrainData.size = new Vector3(width, height, depth);
        terrainData.SetHeights(0, 0, GenerateHeights());
        return terrainData;
    }

    float[,] GenerateHeights()
    {
        float[,] heights = new float[width, depth];

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < depth; z++)
            {
                float xCoord = (float)x / width * scale;
                float zCoord = (float)z / depth * scale;

                // Gentle hills only
                float noise = Mathf.PerlinNoise(xCoord, zCoord) * 0.5f;  // Reduce bumpiness
                heights[x, z] = noise;
            }
        }

        return heights;
    }
}
