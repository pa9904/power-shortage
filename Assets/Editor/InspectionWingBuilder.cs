using UnityEngine;
using static WorkshopSceneBuilder;

internal static class InspectionWingBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue, Material mint, Material amber)
    {
        var root = new GameObject("Inspection Control Wing").transform;
        const float height = 3.4f;
        GameObject Part(string name, float x, float y, float z, float w, float h, float d, Material material)
        {
            var part = Block(name, x, y, z, w, h, d, material);
            part.transform.SetParent(root);
            return part;
        }
        void Sign(string text, float x, float y, float z, float yaw = 0) =>
            Label(root, floor, text, x, y, z, yaw);

        // Open the north end of the hub return corridor and the inspection side of the pit.
        Part("East Hall South", 5, 1.9f, 19.35f, .25f, 3.8f, 14.7f, steel);
        Part("East Hall North", 5, 1.9f, 31.85f, .25f, 3.8f, 4.7f, steel);
        Part("East Hall Header", 5, 3.2f, 28.1f, .25f, 1.2f, 2.8f, steel);
        Part("Control Entry West", 6.25f, 3.5f, 24, 2.5f, 7, .25f, steel);
        Part("Control Entry East", 14.25f, 3.5f, 24, 7.5f, 7, .25f, steel);
        Part("Control Entry Header", 9, 4.8f, 24, 3, 4.4f, .25f, steel);
        Set(stage, "inspectionEntry", Part("Control Entry Gate", 9, 1.3f, 24, 3, 2.6f, .22f, blue));
        Part("Control East Wall", 18, 3.5f, 33, .25f, 7, 18, steel);
        Part("Control North Wall", 11.5f, 3.5f, 42, 13, 7, .25f, steel);
        Part("Control Overlook Rail", 5.12f, 4.1f, 36, .2f, 1.4f, 12, steel);
        Part("Control Floor", 11.5f, -.15f, 33, 13, .3f, 18, floor);
        Part("Control Return Divider", 8.25f, 1.65f, 26.3f, 6.5f, 3.3f, .18f, steel);
        Part("Control Ramp Divider", 11.5f, 2.25f, 32.15f, .2f, 4.5f, 11.9f, steel);
        Part("Control East Landing", 14.75f, height - .15f, 39, 6.5f, .3f, 6, floor);
        Part("Control West Landing", 8.25f, height - .15f, 40, 6.5f, .3f, 4, floor);
        Ramp("Control Ascent", 14.75f, 32);
        Ramp("Control Descent", 8.25f, 34);
        void Ramp(string name, float x, float z)
        {
            var ramp = Part(name, x, height / 2, z, 6.5f, .2f, Mathf.Sqrt(64 + height * height), blue);
            ramp.transform.rotation = Quaternion.Euler(-Mathf.Atan2(height, 8) * Mathf.Rad2Deg, 0, 0);
            ramp.transform.position -= ramp.transform.up * .1f;
        }
        Set(stage, "inspectionDescent", Part("Control Descent Gate", 8.25f, height + 1.2f, 38.18f, 6.5f, 2.4f, .2f, steel));
        Set(stage, "inspectionSignal", Strip("Control Signal", 8.25f, height + 2.46f, 38.18f, 6.5f, .12f, .22f, mint));
        Set(stage, "inspectionShortcut", Part("Inspection Catwalk Gate", 3.45f, 1.22f, 23.75f, 2.06f, 2.44f, .2f, steel));
        CreateDevice("Control Switch", 13, height + 1.25f, 41.2f, mint, steel, WorkshopDevice.Action.Route, "적재장과 연동된 분기기 전환", height);
        CreateDevice("Catwalk Release", 1.55f, 1.24f, 27.15f, amber, steel, WorkshopDevice.Action.CargoShortcut, "인도교 고정");
        Sign("동쪽 관제동", 9, 2.95f, 23.82f);
        Sign("관제실 상행", 14.7f, 2.6f, 28);
        Sign("레일 전환", 13, height + 1.93f, 41.2f);
        Sign("검사대 하행", 8.25f, height + 2.85f, 38.18f, 180);
        Sign("인도교 고정", 1.55f, 1.94f, 27.15f, -120);
        Sign("인도교", 3.45f, 2.72f, 23.75f);
        Sign("반송대", -4, 1.94f, 20);
        Sign("레일 전환", .15f, 2.04f, 17.1f);
        Sign("중앙 정비동", 0, 2.95f, 14.05f, 180);
        Sign("관제동", 4.78f, 2.93f, 10, 90);
        Strip("Control Approach", 9, .012f, 23.61f, .14f, .018f, 3.22f, mint);
        Strip("Control Turn", 11.9f, .012f, 25.2f, 5.94f, .018f, .14f, mint);
        Strip("Control Ascent Line", 14.8f, .012f, 26.6f, .14f, .018f, 2.8f, mint);
        Strip("Control Upper Line", 11.5f, height + .012f, 39.8f, 6.5f, .018f, .14f, mint);
        Strip("Control Return Line", 5.85f, .012f, 28.14f, 4.9f, .018f, .14f, mint);
    }
}
