using UnityEngine;

[RequireComponent(typeof(TextMesh), typeof(MeshRenderer))]
public sealed class WorkshopSign : MonoBehaviour
{
    [SerializeField] private Shader shader;
    private Font font;
    private Material material;
    private static Font koreanFont;

    internal static Font KoreanFont
    {
        get
        {
            if (koreanFont == null)
                koreanFont = Font.CreateDynamicFontFromOSFont(
                    new[] { "Malgun Gothic", "맑은 고딕", "Noto Sans CJK KR", "Apple SD Gothic Neo" }, 16);
            return koreanFont;
        }
    }

    private void OnEnable()
    {
        font = KoreanFont;
        GetComponent<TextMesh>().font = font;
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
