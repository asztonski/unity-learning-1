using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

public class CubesSpawner : MonoBehaviour
{
    Color color = Color.white;
    Material material;
    int width = 1;
    int height = 1;
    int depth = 1;
    int rows = 4;
    int cols = 3;
    int scale = 1;

    // DECLARE, do not initialize here
    Material metal;
    Material wood;
    Material rock;
    Material[] mats;

    void Start()
    {
        // Move Resources.Load into Start (instance initialization allowed here)
        metal = Resources.Load<Material>("Metal 3");
        wood = Resources.Load<Material>("Wooden Boards 3");
        rock = Resources.Load<Material>("Rock 3");

        // fallback if any failed to load
        if (metal == null) metal = new Material(Shader.Find("Standard"));
        if (wood == null) wood = new Material(Shader.Find("Standard"));
        if (rock == null) rock = new Material(Shader.Find("Standard"));

        mats = new Material[] { metal, wood, rock };

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                int spawnIndex = i * cols + j;                                  // row-major index
                Material chosen = mats[spawnIndex % mats.Length];               // cycles 0,1,2,0,1,2,...

                // instance material so per-cube tweaks don't affect the asset or other cubes
                Material matInstance = new Material(chosen);

                // optionally tint if the shader supports it
                if (matInstance.HasProperty("_Color"))
                    matInstance.color = color;
                else if (matInstance.HasProperty("_BaseColor"))
                    matInstance.SetColor("_BaseColor", color);

                Vector3 pos = new Vector3(i * width, j * height, 0);
                Cube.CreateCube(pos, new Vector3(scale, scale, scale), height, width, depth, color, matInstance);
            }
        }
    }
}
