using UnityEngine;

[RequireComponent(typeof(TextMesh), typeof(MeshRenderer))]
public sealed class WorkshopSign : MonoBehaviour
{
    [SerializeField] private Shader shader;
    private Font font;
    private Material material;

    private void OnEnable()
    {
        font = GetComponent<TextMesh>().font;
        material = new Material(shader);
        GetComponent<MeshRenderer>().sharedMaterial = material;
        UpdateAtlas(font);
        Font.textureRebuilt += UpdateAtlas;
    }

    private void OnDisable()
    {
        Font.textureRebuilt -= UpdateAtlas;
        Destroy(material);
    }

    private void UpdateAtlas(Font changedFont)
    {
        if (changedFont == font)
            material.mainTexture = font.material.mainTexture;
    }
}
