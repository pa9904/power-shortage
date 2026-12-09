using UnityEditor;
using UnityEngine;
using static MaintenanceSceneSetup;

internal static class EmergencyReserveSceneSetup
{
    internal static void Configure(Material concrete, Material steel, Material blue, Material green)
    {
        var room = GameObject.Find("Emergency Exit Room").transform;
        var service = room.Find("Surface Hatch Lever").GetComponent<ManualLatch>();
        var exit = room.Find("Surface Exit Terminal").GetComponent<MaintenanceExit>();
        Resize("Surface Landing", new Vector3(0, 4.25f, 102.7f), new Vector3(8f, .3f, 23.6f));
        Resize("Surface Left Guard", new Vector3(-3.88f, 6f, 100.05f), new Vector3(.24f, 3.2f, 8f));
        Resize("Surface Right Guard", new Vector3(3.88f, 6f, 100.05f), new Vector3(.24f, 3.2f, 8f));
        Resize("Surface End Guard", new Vector3(0f, 5f, 114.45f), new Vector3(8f, 1.2f, .24f));
        room.Find("Surface Terminal Stand").position = new Vector3(0f, 4.9f, 112.55f);
        exit.transform.position = new Vector3(0f, 5.62f, 112.55f);
        Piece("Reserve Vestibule Ceiling", new Vector3(0f, 7.72f, 100.05f), new Vector3(8f, .24f, 8f), steel);
        Piece("Outer Left Guard", new Vector3(-3.88f, 5f, 109.225f), new Vector3(.24f, 1.2f, 10.45f), steel);
        Piece("Outer Right Guard", new Vector3(3.88f, 5f, 109.225f), new Vector3(.24f, 1.2f, 10.45f), steel);
        Piece("Outer Hatch Left", new Vector3(-2.56f, 6f, 104.05f), new Vector3(2.88f, 3.2f, .3f), steel);
        Piece("Outer Hatch Right", new Vector3(2.56f, 6f, 104.05f), new Vector3(2.88f, 3.2f, .3f), steel);
        Piece("Outer Hatch Header", new Vector3(0f, 7.2f, 104.05f), new Vector3(2.24f, .8f, .3f), steel);
        var outerGate = Piece("Outer Surface Hatch", new Vector3(0f, 5.6f, 104.05f), new Vector3(2.24f, 2.4f, .28f), concrete);
        var outer = AddLatch("Outer Hatch Release", new Vector3(1.55f, 5.66f, 103.81f), outerGate, steel, green);
        outer.transform.SetParent(room, true);
        outer.transform.rotation = Quaternion.Euler(0, 180, 0);
        var input = PuzzleSceneControls.Socket(room, blue, steel, concrete, "Reserve Socket", "Reserve",
            new Vector3(-1.65f, 4.4f, 92.8f));
        var charge = Piece("Charge Reserve", new Vector3(.1f, 5.63f, 93.0f), new Vector3(.55f, .40f, .30f), green);
        Piece("Charge Reserve Post", new Vector3(.1f, 4.92f, 93.0f), new Vector3(.23f, 1.04f, .23f), steel);
        var vent = Piece("Equalize Vestibule", new Vector3(-2.65f, 5.65f, 100.18f), new Vector3(.55f, .42f, .31f), green);
        Piece("Equalizer Post", new Vector3(-2.65f, 4.92f, 100.18f), new Vector3(.23f, 1.04f, .23f), steel);

        var reserve = Child(room, "Emergency Reserve", Vector3.zero).gameObject.AddComponent<EmergencyReserve>();
        Assign(reserve, "socket", input);
        Assign(reserve, "innerHatch", service);
        Assign(reserve, "outerHatch", outer);
        Assign(reserve, "chargeIndicator", Indicator("Reserve Full", new Vector3(.10f, 6.38f, 93.02f)));
        Assign(reserve, "ventIndicator", Indicator("Vestibule Equalized", new Vector3(-2.65f, 6.40f, 100.2f)));
        Assign(exit, "machine", reserve);
        Assign(exit, "inspectionLatch", null);
        AssignText(exit, "incompleteMessage", "Release the outer hatch and bring the cell to this terminal.");
        Control(charge, EmergencyReserveControl.Action.Charge);
        Control(service.gameObject, EmergencyReserveControl.Action.ServiceHatch);
        Control(vent, EmergencyReserveControl.Action.Equalize);
        Control(outer.gameObject, EmergencyReserveControl.Action.OuterHatch);
        Sign("CHARGE", new Vector3(.1f, 6.03f, 93.0f), 1.1f);
        Sign("SERVICE HATCH", new Vector3(0, 7.15f, 95.87f), 1.9f);
        Sign("EQUALIZE", new Vector3(-2.65f, 6.03f, 100.18f), 1.3f);
        Sign("OUTER HATCH", new Vector3(0, 7.15f, 103.87f), 1.82f);
        Sign("SURFACE TERMINAL", new Vector3(0, 6.08f, 112.55f), 2.38f);

        void Control(GameObject target, EmergencyReserveControl.Action action)
        {
            var control = target.AddComponent<EmergencyReserveControl>();
            Assign(control, "reserve", reserve);
            var serialized = new SerializedObject(control);
            serialized.FindProperty("action").enumValueIndex = (int)action;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        GameObject Indicator(string name, Vector3 position)
        {
            var housing = Piece(name + " Housing", position + Vector3.forward * .045f, new Vector3(.52f, .16f, .12f), steel);
            var led = Piece(name, position, new Vector3(.43f, .10f, .1f), green);
            Object.DestroyImmediate(housing.GetComponent<Collider>());
            Object.DestroyImmediate(led.GetComponent<Collider>());
            led.SetActive(false);
            return led;
        }

        GameObject Piece(string name, Vector3 position, Vector3 size, Material material)
        {
            var piece = Box(name, position, size, material);
            piece.transform.SetParent(room, true);
            return piece;
        }

        void Resize(string name, Vector3 position, Vector3 size)
        {
            var block = room.Find(name);
            block.position = position;
            block.localScale = size;
        }

        void Sign(string label, Vector3 position, float width) => PuzzleSceneControls.Sign(room, concrete, label, position, width);
    }
}
