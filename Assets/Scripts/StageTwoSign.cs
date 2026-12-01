using UnityEngine;

[RequireComponent(typeof(TextMesh), typeof(MeshRenderer))]
public sealed class StageTwoSign : MonoBehaviour
{
    [SerializeField] private Shader textShader;
    private TextMesh text;
    private Material signMaterial;

    private void OnEnable()
    {
        text = GetComponent<TextMesh>();
        signMaterial = new Material(textShader);
        GetComponent<MeshRenderer>().sharedMaterial = signMaterial;
        RefreshAtlas(text.font);
        Font.textureRebuilt += RefreshAtlas;
    }

    private void OnDisable()
    {
        Font.textureRebuilt -= RefreshAtlas;
        Destroy(signMaterial);
    }

    private void RefreshAtlas(Font font)
    {
        if (font == text.font)
            signMaterial.mainTexture = font.material.mainTexture;
    }
}
