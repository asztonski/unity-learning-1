// save as LightSpawner.cs
using UnityEngine;

public class LightSpawner : MonoBehaviour
{
    public Color lightColor = Color.red;
    public float intensity = 1f;

    void Start()
    {
        GameObject lightGameObject = new GameObject("The Light");

        // add the Unity Light component
        var lightComp = lightGameObject.AddComponent<UnityEngine.Light>();
        lightComp.type = LightType.Directional;   // set it to directional
        lightComp.color = lightColor;
        lightComp.intensity = intensity;

        // position doesn't affect Directional lights — rotation controls direction
        lightGameObject.transform.position = new Vector3(1.5f, 0.5f, -2.5f);
        lightGameObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
    }
}
