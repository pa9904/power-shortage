using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class RailControlBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel,
        Material blue, Material green, Material amber)
    {
        const float deck = TransferYard.Deck;
        var rail = new GameObject("Rail Control").AddComponent<RailControl>();
        var root = rail.transform;
        Set(stage, "rail", rail);
        Set(stage, "railStart", Marker("Rail Entry", 0, deck + .04f, 386.5f));
        Set(stage, "logisticsFinish", Marker("Logistics Finish", 0, deck + .04f, 433));

        GameObject Part(string name, float x, float y, float z, float w, float h, float d, Material mat)
        {
            var obj = Block(name, x, y, z, w, h, d, mat);
            obj.transform.SetParent(root);
            return obj;
        }
        void Switch(string name, float x, float z, Action action, string label, Material mat)
        {
            CreateDevice(name, x, deck + 1.15f, z, mat, steel, action, label, deck).transform.SetParent(root);
            GameObject.Find(name + " Stand").transform.SetParent(root);
            Label(root, floor, label, x, deck + 1.94f, z, 0, 1.94f);
        }

        Part("Rail South", 0, 4, 385, 23, 8, .25f, steel);
        Part("Rail North", 0, 4, 435, 23, 8, .25f, steel);
        foreach (float x in new[] { -11.5f, 11.5f })
            Part("Rail Wall", x, 4, 410, .24f, 8, 50, steel);
        Part("Rail Gallery", 9.9f, deck - .15f, 410, 3, .3f, 50, floor);
        Part("Rail First Dock", 0, deck - .15f, 389, 16.8f, .3f, 8, floor);
        Part("Rail Middle Dock", 0, deck - .15f, 409, 16.8f, .3f, 8, floor);
        Part("Rail End Dock", 0, deck - .15f, 431.2f, 16.8f, .3f, 7.6f, floor);
        Part("Rail Track Bed", 0, 1.15f, 410, 17, .25f, 35, steel);
        Part("Rail Gallery Mark", 9.9f, deck + .012f, 410, .16f, .02f, 42, green);
        foreach (float z in new[] { 393f, 405f, 413f, 427.4f })
            Part("Rail Guard", 0, deck + .48f, z, 16.8f, .96f, .12f, steel);
        foreach (float z in new[] { 389f, 409f, 431.2f })
            Part("West Guard", -8.4f, deck + .48f, z, .12f, .96f, 8, steel);
        Part("First Pit Guard", 8.4f, deck + .48f, 399, .12f, .96f, 12, steel);
        Part("Second Pit Guard", 8.4f, deck + .48f, 420.2f, .12f, .96f, 14.4f, steel);
        Set(rail, "firstFence", Part("Rail Gate 1", 9.9f, deck + 1.25f, 393, 3, 2.5f, .25f, blue));
        Set(rail, "secondFence", Part("Rail Gate 2", 9.9f, deck + 1.25f, 413, 3, 2.5f, .25f, blue));
        Label(root, floor, "2번 관제대 ↑", 9.9f, deck + 2.85f, 393, 0);
        Label(root, floor, "셀 회수 ↑", 9.9f, deck + 2.85f, 413, 0);
        Label(root, floor, "화차 관제실", 0, deck + 2.92f, 392, 0);
        Switch("Rail Socket", -2.4f, 391, Action.RailFeed, "화차 셀 장착", blue);
        Switch("Rail Console 1", 0, 391, Action.RailFirst, "1번 관제대", green);
        Switch("Rail Console 2", 0, 411, Action.RailSecond, "2번 관제대", green);
        Switch("Rail Collect", 0, 429, Action.RailCollect, "화차 셀 회수", blue);
        Label(root, floor, "셀 회수", 0, deck + 1.94f, 429.15f, 180);
        Switch("Rail Terminal", 0, 434.1f, Action.RailExit, "물류 출구", green);

        for (int t = 0; t < 2; t++)
        {
            int n = RailControl.Size(t);
            for (int i = 0; i < n*n; i++)
            {
                char tile = RailControl.Tile(t, i);
                Vector3 p = RailControl.Position(t, i);
                var mat = tile == 'X' ? amber : tile == 'E' ? green : char.IsDigit(tile) ? blue : floor;
                Part("Track " + t + "-" + i, p.x, p.y - .1f, p.z, 2.29f, .2f, 2.29f, mat);
                if (tile == '#' || tile == 'A' || tile == 'B')
                {
                    var stop = Part("Rail Stop " + tile, p.x, p.y + .68f, p.z, 2.29f, 1.36f, 2.29f,
                        tile == '#' ? steel : amber);
                    if (tile != '#') Set(rail, tile == 'A' ? "gateA" : "gateB", stop);
                }
                else
                {
                    foreach (float shift in new[] { -.54f, .54f })
                    {
                        Strip("Rail", p.x + shift, p.y + .016f, p.z, .065f, .024f, 2.29f, steel).transform.SetParent(root);
                        Strip("Rail", p.x, p.y + .016f, p.z + shift, 2.29f, .024f, .065f, steel).transform.SetParent(root);
                    }
                }
            }
        }
        var start = RailControl.Position(0, 22);
        var cart = Marker("Rail Cart", start.x, start.y, start.z);
        cart.SetParent(root);
        Set(rail, "cart", cart);
        Part("Rail Bogie", start.x, start.y + .24f, start.z, 1.9f, .44f, 1.9f, amber).transform.SetParent(cart);
        Part("Rail Cradle", start.x, start.y + .52f, start.z, 1.22f, .16f, 1.22f, steel).transform.SetParent(cart);
        var mount = Marker("Rail Mount", start.x, start.y + .82f, start.z);
        mount.SetParent(cart);
        Set(rail, "mount", mount);
        Set(rail, "delivery", Marker("Rail Destination", 0, 1.5f, 428.9f));
    }
}
