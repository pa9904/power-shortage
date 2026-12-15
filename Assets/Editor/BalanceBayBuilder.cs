using UnityEngine;
using static WorkshopSceneBuilder;

internal static class BalanceBayBuilder
{
    internal static void Add(FreightMaintenance annex, Material floor, Material steel, Material blue, Material green, Material amber)
    {
        var bay = new GameObject("Balance Bay").AddComponent<BalanceBay>();
        Set(annex, "bay", bay);
        Transform root = bay.transform;
        GameObject Part(string name, float x, float y, float z, float w, float h, float d, Material material)
        {
            var part = Block(name, x, y, z, w, h, d, material);
            part.transform.SetParent(root);
            return part;
        }
        TextMesh Sign(string text, float x, float y, float z, float yaw = 0) =>
            Label(root, floor, text, x, y, z, yaw);

        Part("Bay South", 12, 2, 52, 14, 4, .25f, steel);
        Part("Bay North", 12, 2, 72, 14, 4, .25f, steel);
        Part("Bay East", 19, 2, 62, .25f, 4, 20, steel);
        Part("Bay Access", 5.75f, -.15f, 61.2f, 1.5f, .3f, 6.4f, floor);
        Part("Bay Access Rail", 6.48f, .5f, 61.2f, .12f, 1, 6.4f, steel);
        Part("Bay Access End", 5.75f, .5f, 64.4f, 1.5f, 1, .12f, steel);
        Part("Bay South Deck", 12, -.15f, 55, 14, .3f, 6, floor);
        Part("Bay North Deck", 12, -.15f, 69, 14, .3f, 6, floor);
        Part("Bay Pit", 12, -3.6f, 62, 14, .3f, 8, steel);
        Set(bay, "entry", Part("Bay Entry", 5, 1.3f, 62.8f, .2f, 2.6f, 3, blue));
        Set(bay, "shortcut", Part("Bay Shortcut", 5, 1.3f, 69, .2f, 2.6f, 3, blue));
        var span = new GameObject("Balance Lift").transform;
        span.SetParent(root);
        Set(bay, "span", span);
        Part("Balance Deck", 8, -.15f, 62, 3, .3f, 8, blue).transform.SetParent(span, true);
        foreach (float x in new[] { 6.6f, 9.4f })
            Part("Balance Rail", x, .48f, 62, .14f, .96f, 8, steel).transform.SetParent(span, true);
        foreach (float z in new[] { 57.9f, 66.1f })
        {
            if (z > 62) Part("Bay Guard West", 5.75f, .5f, z, 1.5f, 1, .12f, steel);
            Part("Bay Guard East", 14.25f, .5f, z, 9.5f, 1, .12f, steel);
            Set(bay, z < 62 ? "southStop" : "northStop", Part("Lift Stop", 8, .5f, z, 3, 1, .13f, amber));
        }
        var serialized = new UnityEditor.SerializedObject(bay);
        var weights = serialized.FindProperty("weights");
        weights.arraySize = 4;
        for (int i = 0; i < 4; i++)
        {
            int tons = i + 1;
            float z = 59 + i * 2;
            bool north = i % 2 == 0;
            float x = north ? 12 : 17;
            float panelX = i < 2 ? 12 : 16;
            float panelZ = north ? 67.35f : 56.65f;
            Part("Weight Track " + tons, 14.5f, .08f, z, 7, .16f, .35f, steel);
            var weight = Part("Weight " + tons, x, .83f, z, 1.65f, 1.34f, 1.05f, north ? amber : blue);
            weights.GetArrayElementAtIndex(i).objectReferenceValue = weight.transform;
            foreach (float side in new[] { -1f, 1f })
            {
                Label(weight.transform, floor, tons + " t", x, 1.58f, z + side * .55f, side < 0 ? 0 : 180);
            }
            CreateDevice("Shift " + tons, panelX, 1.2f, panelZ, north ? amber : blue, steel,
                (WorkshopDevice.Action)((int)WorkshopDevice.Action.WeightOne + i), tons + "톤 추 반대편으로 이동");
            Sign(tons + "톤 이동", panelX, 1.87f, panelZ, north ? 180 : 0);
        }
        serialized.ApplyModifiedPropertiesWithoutUndo();
        Set(bay, "southDisplay", Sign("서 4t   동 6t", 14, 2.65f, 57.7f));
        Set(bay, "northDisplay", Sign("서 4t   동 6t", 14, 2.65f, 66.3f, 180));
        Sign("서쪽 하중 5t 이상", 8, 2.65f, 58);
        Sign("균형 조정실", 4.8f, 2.96f, 62.8f, 90);
        Sign("균형 조정실", 4.8f, 2.96f, 69, 90);
        Sign("5t + 5t 개방", 5.2f, 2.96f, 69, -90);
        Sign("입고장", 5.2f, 2.96f, 62.8f, -90);
        Strip("Bay Return Line", 7.5f, .014f, 69, 5, .02f, .16f, green);
    }
}
