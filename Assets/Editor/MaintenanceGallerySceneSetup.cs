using UnityEngine;
using static MaintenanceSceneSetup;

internal static class MaintenanceGallerySceneSetup
{
    internal static void Configure(Material concrete, Material steel, Material green)
    {
        var bay = GameObject.Find("Lift Bay").transform;
        var gallery = new GameObject("Workshop Inspection Gallery").transform;
        var terminal = bay.Find("Upper Exit Panel").GetComponent<MaintenanceExit>();

        Resize(bay.Find("East Bay Wall"), new Vector3(4, 3, 10.75f), new Vector3(.3f, 6, 7.5f));
        Piece("East Bay Wall North", new Vector3(4, 3, 17.45f), new Vector3(.3f, 6, 1.1f), steel);
        Piece("Inspection Gallery Sill", new Vector3(4, 1.6f, 15.7f), new Vector3(.3f, 3.2f, 2.4f), steel);
        Piece("Inspection Gallery Header", new Vector3(4, 5.8f, 15.7f), new Vector3(.3f, .4f, 2.4f), steel);
        var upperGate = Piece("Upper Inspection Gallery Gate", new Vector3(4, 4.4f, 15.7f), new Vector3(.28f, 2.4f, 2.4f), steel);
        var upperLatch = Latch("Upper Gallery Release", new Vector3(3.59f, 4.48f, 16.53f), upperGate, -90f);
        AssignText(upperLatch, "openedMessage", "Inspection gallery open. Follow it down to the first workshop and release logistics.");
        Sign("INSPECTION GALLERY", new Vector3(3.82f, 5.77f, 15.7f), 2.18f, 90f);

        Piece("Inspection Upper Deck", new Vector3(5.25f, 3.05f, 11.5f), new Vector3(2.5f, .3f, 10.8f), concrete);
        Piece("Inspection Lower Deck", new Vector3(5.25f, -.15f, -.1f), new Vector3(2.5f, .3f, 2.8f), concrete);
        Piece("Inspection Exterior Wall", new Vector3(6.5f, 3, 7.7f), new Vector3(.28f, 6, 18.4f), steel);
        Piece("Inspection South Cap", new Vector3(5.25f, 3, -1.5f), new Vector3(2.5f, 6, .26f), steel);
        Piece("Inspection North Cap", new Vector3(5.25f, 3, 16.9f), new Vector3(2.5f, 6, .26f), steel);
        for (int i = 0; i < 16; i++)
        {
            float top = (15 - i) * .20f;
            Piece($"Inspection Return Step {i + 1:00}", new Vector3(5.25f, top / 2f - .15f, 5.95f - i * .30f),
                new Vector3(2.5f, top + .30f, .30f), concrete);
        }

        Resize(GameObject.Find("Right Wall").transform, new Vector3(4, 1.6f, -4.1f), new Vector3(.3f, 3.2f, 5.8f));
        Piece("Workshop East Wall North", new Vector3(4, 1.6f, 4.075f), new Vector3(.3f, 3.2f, 5.85f), steel);
        Piece("Workshop Service Hatch Header", new Vector3(4, 2.8f, -.025f), new Vector3(.3f, .8f, 2.35f), steel);
        var hatch = Piece("Workshop Service Hatch", new Vector3(4, 1.2f, -.025f), new Vector3(.28f, 2.4f, 2.35f), steel);
        var release = Latch("Workshop Logistics Release", new Vector3(4.40f, 1.31f, 1.23f), hatch, 90f);
        Sign("LOGISTICS SERVICE HATCH", new Vector3(3.81f, 2.81f, -.025f), 2.28f, 90f);
        Sign("LOGISTICS RELEASE", new Vector3(4.48f, 1.82f, .15f), 1.86f, -90f);
        var logisticsGate = Piece("Logistics Clearance Gate", new Vector3(0f, 4.4f, 18.38f), new Vector3(2.24f, 2.4f, .24f), steel);
        Piece("Clearance Gate Left Jamb", new Vector3(-2.56f, 4.4f, 18.38f), new Vector3(2.88f, 2.4f, .24f), steel);
        Piece("Clearance Gate Right Jamb", new Vector3(2.56f, 4.4f, 18.38f), new Vector3(2.88f, 2.4f, .24f), steel);
        var puzzle = release.gameObject.AddComponent<MaintenanceGallery>();
        Assign(puzzle, "upperLatch", upperLatch);
        Assign(puzzle, "workshopHatch", release);
        Assign(puzzle, "logisticsGate", logisticsGate);
        Assign(terminal, "requiredMachine", puzzle);
        AssignText(terminal, "incompleteMessage", "Park the lift below, release logistics from the workshop gallery, and bring the cell here.");
        AssignText(bay.Find("Emergency Stair Latch").GetComponent<ManualLatch>(), "openedMessage",
            "Emergency stairs open. Check the inspection gallery on this landing before taking the cell to logistics.");

        GameObject Piece(string name, Vector3 position, Vector3 size, Material material)
        {
            var piece = Box(name, position, size, material);
            piece.transform.SetParent(gallery, true);
            return piece;
        }

        ManualLatch Latch(string name, Vector3 position, GameObject gate, float yaw)
        {
            var latch = AddLatch(name, position, gate, steel, green);
            latch.transform.SetParent(gallery, true);
            latch.transform.rotation = Quaternion.Euler(0, yaw, 0);
            return latch;
        }

        void Sign(string label, Vector3 position, float width, float yaw) =>
            PuzzleSceneControls.Sign(gallery, concrete, label, position, width).Rotate(0, yaw, 0);

        static void Resize(Transform piece, Vector3 position, Vector3 size)
        {
            piece.position = position;
            piece.localScale = size;
        }
    }
}
