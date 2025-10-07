using UnityEngine;
using UnityEngine.Rendering;

public class Cube : MonoBehaviour
{
    public static GameObject CreateCube(Vector3 position, Vector3 scale, int height, int width, int depth, Color color, Material material)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.transform.position = position;
        cube.transform.localScale = scale;
        var rend = cube.GetComponent<Renderer>();
        rend.material = material;
        rend.material.color = color;
        // rend.material.color = color;
        return cube;
    }
}
