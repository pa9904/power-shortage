using UnityEngine;
using static WorkshopSceneBuilder;
using Action = WorkshopDevice.Action;

internal static class CoolingStationBuilder
{
    internal static void Add(WorkshopStage stage, Material floor, Material steel, Material blue, Material green, Material amber, Material hot)
    {
        Set(stage, "intakeStart", Marker("Intake Start", 0, 4.04f, 711.5f));
        Set(stage, "reservoirStart", Marker("Reservoir Start", 0, 4.04f, 741.5f));
        HeatExchangeBuilder.Add(stage, floor, steel, blue, green, amber, hot);
        Build(false);
        Build(true);

        void Build(bool tank)
        {
            string id = tank ? "Reservoir" : "Intake";
            var station = new GameObject("Cooling " + id).AddComponent<CoolingStation>();
            var root = station.transform;
            Set(stage, tank ? "reservoir" : "intake", station);
            Set(station, "hot", hot);
            Set(station, "cold", blue);
            Set(station, "stable", green);
            GameObject Box(string name, float x, float y, float z, float w, float h, float d, Material mat)
            {
                var obj = Block(id + " " + name, x, y, z, w, h, d, mat);
                obj.transform.SetParent(root);
                return obj;
            }
            void Device(string name, string label, Action action, float x, float y, float z, string mount = null)
            {
                string key = id + " " + name;
                CreateDevice(key, x, y + 1.15f, z, mount == null ? green : blue, steel, action, label, y).transform.SetParent(root);
                GameObject.Find(key + " Stand").transform.SetParent(root);
                Label(root, floor, label, x, y + 1.92f, z, 0, 2.5f);
                if (mount != null) Set(station, mount, Marker(key + " Cell", x, y + 1.15f, z - .33f));
            }
            void Fan(float x, float y, float z)
            {
                Device("Fan", "냉각 팬", Action.CoolingFan, x, y, z, "fanMount");
                Set(station, "rotor", Rotor(root, x, y, z, floor, steel, blue, amber));
                Set(station, "gauge", Label(root, floor, "과열", x, y + 5.26f, z + 1, 0, 3.6f));
            }

            if (!tank)
            {
                Box("Floor", 0, 3.8f, 723, 12, .4f, 26, floor);
                foreach (int side in new[]{-1,1})
                {
                    Box("Side", 6 * side, 7, 723, .2f, 6, 26, steel);
                    Box("Wall", 0, 7, 723 + side * 13, 12, 6, .2f, steel);
                    foreach (int z in new[]{719,731})
                        Box("Partition", 4 * side, 6, z, 4, 4, .3f, steel);
                    Strip("Heat Line", side * 1.65f, 4.01f, 724, .14f, .02f, 13, amber).transform.SetParent(root);
                }
                Fan(-3, 4, 714.5f);
                Set(station, "heatGate", Box("Heat Gate", 0, 5.3f, 719, 4, 2.6f, .25f, hot));
                Set(station, "pipe", Box("Heat Pipe", 0, 7, 719, 4, .8f, .32f, hot).GetComponent<MeshRenderer>());
                Label(root, floor, "과열 통로", 0, 7.75f, 719, 0);
                Device("Pump", "순환 펌프", Action.CoolingPump, 2.8f, 4, 728.5f, "pumpMount");
                Set(station, "pressureDoor", Box("Pressure Door", 0, 5.5f, 731, 4, 3, .25f, blue));
                Label(root, floor, "압력 방벽", 0, 7.55f, 731, 0);
                Device("Terminal", "냉각수 회수조", Action.IntakeExit, 0, 4, 735);
                return;
            }

            Box("Upper Floor", 3, 3.82f, 744, 28, .36f, 8, floor);
            Box("Entry Wall", 3, 6.8f, 740, 28, 6, .2f, steel);
            Box("Terminal Wall", 17, 6.8f, 744, .2f, 6, 8, steel);
            Box("Exit Rail", 14, 5, 748, 6, 2, .2f, steel);
            Box("Bottom", 0, -.2f, 765, 22, .4f, 14, floor);
            Box("North Wall", 0, 4.7f, 772, 22, 10, .2f, steel);
            Box("Rear", 0, 2, 748, 10, 4, .2f, steel);
            Box("Lookout", 0, 4.54f, 748, 10, 1.08f, .18f, steel);
            Box("Exit Wing", 11, 6, 741, .24f, 4, 2, steel);
            Box("Exit Wing", 11, 6, 747, .24f, 4, 2, steel);
            Set(station, "pressureDoor", Box("Pressure Door", 11, 5.5f, 744, .25f, 3, 4, blue));
            Label(root, floor, "압력 방벽", 10.85f, 7.5f, 744, 90);
            Device("Terminal", "냉각수 열교환실", Action.ReservoirExit, 15, 4, 746);
            Device("Pump", "배수 · 순환 펌프", Action.CoolingPump, 5, 4, 744.5f, "pumpMount");
            foreach (int side in new[]{-1,1})
            {
                Box("Wall", side * 11, 4.6f, 760, .2f, 10, 24, steel);
                if (side < 0) Box("Wall", -11, 7, 744, .2f, 6, 8, steel);
                var ramp = Box("Slope", side * 8, 2, 753, 6, .2f, Mathf.Sqrt(116), floor).transform;
                ramp.rotation = Quaternion.Euler(Mathf.Atan(.4f) * Mathf.Rad2Deg, 0, 0);
                ramp.position -= ramp.up * .1f;
                Box("Rail", side * 5, 2.5f, 753, .16f, 1, Mathf.Sqrt(116), steel).transform.rotation = ramp.rotation;
                Box("Ramp Side", side * 5, 1.95f, 753, .15f, 4, 10, steel);
                Box("Baffle", side * 3, 1.55f, 763, 1, 3.1f, 9, steel);
            }
            Box("Pipe Bed", 0, -.2f, 753, 10, .4f, 10, steel);
            Set(station, "water", Strip("Cooling Water", 0, 3.55f, 760, 22, .12f, 24, blue).transform);
            Set(station, "drainGate", Box("Drain Gate", -8, 4.7f, 748, 6, 1.4f, .18f, blue));
            Set(station, "returnGate", Box("Return Gate", 8, 4.7f, 748, 6, 1.4f, .18f, amber));
            Label(root, floor, "점검로 · 배수", -8, 6.65f, 748, 0, 3);
            Set(station, "route", Label(root, floor, "복귀로", 8, 6.65f, 748, 0, 3));
            Fan(8, 0, 768);
            Device("Valve", "순환 밸브", Action.CoolingValve, -8, 0, 764, "valveMount");
            Set(station, "pipe", Box("Header", 0, 3.64f, 765, 8, .45f, .52f, hot).GetComponent<MeshRenderer>());
            Label(root, floor, "순환 밸브 · 냉각 후 개방", -8, 3, 764, 0, 4);
        }
    }

    internal static Transform Rotor(Transform root, float x, float y, float z, Material floor, Material steel, Material blue, Material amber)
    {
        var rotor = Marker(root.name + " Rotor", x, y + 3.4f, z + 1);
        rotor.SetParent(root);
        Strip("Housing", x, y + 3.4f, z + 1.26f, 3.1f, 3.1f, .26f, steel).transform.SetParent(root);
        for (int i = 0; i < 16; i++)
        {
            var rot = Quaternion.Euler(0, 0, i * 22.5f);
            Vector3 rim = rotor.position + rot * Vector3.up * 1.38f;
            var band = Strip("Fan Rim", rim.x, rim.y, rim.z, .56f, .12f, .12f, floor).transform;
            band.SetParent(root);
            band.rotation = rot;
            if (i % 2 != 0) continue;
            var center = rotor.position + rot * Vector3.up * .78f;
            var blade = Strip("Blade", center.x, center.y, center.z, .38f, .98f, .08f, blue).transform;
            blade.SetParent(rotor);
            blade.rotation = rot * Quaternion.Euler(0, 0, -19);
        }
        Block("Hub", x, y + 3.4f, z + .9f, .57f, .57f, .2f, amber).transform.SetParent(rotor);
        return rotor;
    }
}
