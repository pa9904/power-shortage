using System.Collections.Generic;
using UnityEngine;
using Command = WorkshopDevice.Action;

public sealed partial class FacilityVisuals
{
    private void DressConsoles(Material housing, Material sign)
    {
        var hub = FindAnyObjectByType<WorkshopHub>(FindObjectsInactive.Include);
        var yard = FindAnyObjectByType<SortingYard>(FindObjectsInactive.Include);
        if (!hub || !yard) return;
        var frame = Finish("Console graphite", 5, new Color(.075f,.115f,.15f));
        var blue = Finish("Dispatch blue", 5, new Color(.06f,.52f,.9f));
        var mint = Finish("Start green", 5, new Color(.09f,.92f,.6f));
        var amber = Finish("Grip enamel", 5, new Color(1f,.58f,.065f));
        var white = Finish("Key legend", 5, Color.white);
        var drum = Resources.GetBuiltinResource<Mesh>("Cylinder.fbx");

        // The hub and sorting yard have hand-placed brackets and overhead signs.
        var labels = new Dictionary<string,TextMesh>();
        var routes = new List<TextMesh>();
        foreach (var room in new Transform[] { hub.transform, yard.transform })
        foreach (var label in room.GetComponentsInChildren<TextMesh>(true))
        {
            labels[label.name] = label;
            if (label.transform.position.y > 2.25f) routes.Add(label);
        }

        void Plate(TextMesh label, Transform parent, Vector3 center, float width, float height, float font)
        {
            var t = label.transform;
            if (t.GetSiblingIndex() == 0) return;
            var plate = t.parent.GetChild(t.GetSiblingIndex()-1);
            if (!plate.name.EndsWith(" Panel")) return;
            var p = parent.TransformPoint(center);
            plate.SetPositionAndRotation(p, parent.rotation);
            plate.localScale = new Vector3(width,height,.04f);
            plate.GetComponent<MeshRenderer>().sharedMaterial = sign;
            t.SetPositionAndRotation(p + parent.up * .019f - parent.forward * .027f, parent.rotation);
            label.characterSize = font;
            Detail("Nameplate rim", parent, center + Vector3.forward * .058f,
                new Vector3(width+.064f,height+.06f,.09f), frame);
        }

        Transform Assembly(string title, Transform parent, Vector3 position, Quaternion rotation)
        {
            var root = new GameObject(title).transform;
            root.SetParent(parent,false);
            root.SetPositionAndRotation(position,rotation);
            return root;
        }

        // Preserve the original hit box. The raised grip and push buttons sit on its face.
        void Console(WorkshopDevice device, string caption, float width, bool reverse = false)
        {
            var action = device.Command;
            bool crane = action is Command.CraneWest or Command.CraneBuffer or Command.CraneEast;
            var root = Assembly(device.name+" console",device.transform.parent,device.transform.position,
                Quaternion.Euler(0,reverse ? 180 : 0,0));
            device.GetComponent<MeshRenderer>().enabled = false;
            Transform Box(string name,float x,float y,float z,float w,float h,float d,Material mat)
                => Detail(name,root,new Vector3(x,y,z),new Vector3(w,h,d),mat);

            Box("Control cabinet",0,0,.048f,.75f,.47f,.3f,housing);
            Box("Inset",0,0,-.116f,.59f,.38f,.04f,frame);
            Box("Column sheath",0,-.47f,0,.43f,.57f,.28f,housing);
            if (action == Command.HubLock) Box("Lamp socket",0,.337f,.066f,.69f,.2f,.103f,frame);
            if (caption != null && labels.TryGetValue(caption+" Sign",out var label))
            {
                // On the crane deck the pad labels sit below the keys to keep the cargo visible.
                float y = crane ? -.4f : action is Command.HubLock or Command.WorkshopExit ? .56f : .405f;
                Plate(label,root,new Vector3(0,y,-.226f),width,.26f,.036f);
                foreach (int side in new[]{-1,1})
                    Box("Mount",side*.335f,y*.65f,-.095f,.072f,Mathf.Abs(y)+.04f,.14f,frame);
            }

            var kind=ControlFor(action,device.GetComponent<MeshRenderer>().sharedMaterial.name);
            Face(root,kind);
            if (action is Command.HubFeed or Command.HubRoute or Command.HubLock or Command.HubReturn or Command.WorkshopExit)
                hubControls.Add(action,root);
            else
            {
                foreach (var part in root.GetComponentsInChildren<Transform>())
                    if (part.parent==root) MountJoint(part,JointFor(part));
                RegisterFace(device,root,kind);
            }
        }

        void Face(Transform root, Control kind)
        {
            Transform Box(string name,float x,float y,float z,float w,float h,float d,Material mat)
                => Detail(name,root,new Vector3(x,y,z),new Vector3(w,h,d),mat);
            if (kind==Control.Socket)
            {
                foreach (int side in new[]{-1,1})
                {
                    Box("Socket jaw",side*.248f,0,-.222f,.083f,.42f,.255f,blue);
                    Box("Contact",side*.248f,0,-.355f,.036f,.29f,.015f,white);
                }
                Box("Cell tray",0,-.212f,-.25f,.57f,.05f,.32f,frame);
            }
            else if (kind==Control.Lever)
            {
                foreach (int side in new[]{-1,1})
                    Box("Guard",side*.238f,0,-.174f,.065f,.32f,.16f,amber);
                Box("Toggle",0,0,-.193f,.09f,.21f,.1f,frame);
                Box("Grip",0,.035f,-.257f,.35f,.104f,.092f,amber);
                Box("Grip index",0,.035f,-.306f,.14f,.024f,.01f,white);
            }
            else if (kind is Control.Left or Control.Right)
            {
                Box("Send key",0,0,-.163f,.46f,.29f,.09f,blue);
                int direction = kind==Control.Left ? -1 : 1;
                Box("Shaft",0,0,-.215f,.25f,.04f,.016f,white);
                foreach (int side in new[]{-1,1})
                    Box("Arrow",direction*.083f,side*.045f,-.215f,.13f,.04f,.016f,white)
                        .localRotation = Quaternion.Euler(0,0,-direction*side*45);
            }
            else
            {
                void Disk(string name,float radius,float z,Material mat)
                {
                    var disk = Box(name,0,0,z,radius,.023f,radius,mat);
                    disk.GetComponent<MeshFilter>().sharedMesh = drum;
                    disk.localRotation = Quaternion.Euler(90,0,0);
                }
                Disk("Steel rim",.186f,-.155f,white);
                Disk("Retainer",.163f,-.187f,frame);
                Disk("Push button",.133f,-.218f,kind==Control.Blue ? blue : mint);
                Box("Key index",0,0,-.245f,.028f,.115f,.012f,white);
            }
        }

        var standard = new List<WorkshopDevice>();
        foreach (var device in FindObjectsByType<WorkshopDevice>(FindObjectsInactive.Include))
        {
            switch (device.Command)
            {
                case Command.HubFeed: Console(device,"전력 소켓",1.05f,true); break;
                case Command.HubRoute: Console(device,"다리 / 화물문",1.32f); break;
                case Command.HubReturn: Console(device,"복귀로 개방",1.15f,true); break;
                case Command.HubLock: Console(device,"화물문 고정",1.15f); break;
                case Command.WorkshopExit: Console(device,"검사실 진입",1.15f); break;
                case Command.SortWest: Console(device,"서쪽 발송",1.04f); break;
                case Command.SortEast: Console(device,"동쪽 발송",1.04f); break;
                case Command.SortRecall: Console(device,"반송",.79f); break;
                case Command.SortLink: Console(device,"서쪽 연결기",1.14f); break;
                case Command.SortRelease: Console(device,"동쪽 출고대",1.14f); break;
                case Command.SortExit: Console(device,null,0); break;
                case Command.CraneWest: Console(device,"서쪽",.74f); break;
                case Command.CraneBuffer: Console(device,"임시",.74f); break;
                case Command.CraneEast: Console(device,"동쪽",.74f); break;
                default: standard.Add(device); break;
            }
        }

        WireWorkshop(hub,frame);
        DressStations(standard,hub.transform,yard.transform,housing,frame,sign,Face);

        // Route signs hang from the underside of the gallery, not from the switches.
        foreach (var label in routes)
        {
            bool west = label.name == "서쪽 셀 → 크레인 Sign";
            if (west || label.name == "동쪽 셀 → 출고 Sign")
            {
                var rail = Assembly("Dispatch header",yard.transform,
                    new Vector3(west ? -2.1f : 2.1f,2.66f,180.3f),Quaternion.identity);
                Plate(label,rail,Vector3.zero,2.35f,.35f,.041f);
                foreach (int side in new[]{-1,1})
                    Detail("Hanger",rail,new Vector3(side*.87f,.41f,.05f),new Vector3(.068f,.52f,.074f),housing);
                continue;
            }

            // Hang directions from a fixed beam or ceiling, never from a retracting bridge.
            var t = label.transform;
            Vector3 pos = t.position;
            float ceiling;
            switch (label.name)
            {
                case "중앙 정비동 Sign" when Mathf.Abs(pos.x)<1:
                    Detail("Bridge fascia",hub.transform,new Vector3(0,2.94f,8.36f),new Vector3(10.3f,.27f,.22f),housing);
                    pos.z = 8.18f;
                    ceiling = pos.y;
                    break;
                case "중앙 정비동 Sign":
                case "서쪽 전력실 Sign":
                case "동쪽 복귀로 Sign":
                case "상층 진입 Sign":
                    ceiling = 3.24f;
                    break;
                case "복귀로 Sign":
                    Detail("Return lintel",hub.transform,new Vector3(9,2.43f,19.6f),new Vector3(4.25f,.22f,.18f),housing);
                    ceiling = pos.y;
                    break;
                case "크레인 상행 Sign":
                    Detail("Gate lintel",yard.transform,new Vector3(-5,2.9f,193),new Vector3(.26f,.27f,4.2f),housing);
                    ceiling = pos.y;
                    break;
                case "동쪽 제어실 Sign":
                case "발송대 하행 Sign":
                    ceiling = 10.94f;
                    break;
                case "작은 화물만 위에 놓기 Sign":
                    pos.z = 189.66f;
                    ceiling = pos.y;
                    break;
                case "화물 분류장 Sign":
                    pos.z = 174.79f;
                    ceiling = pos.y;
                    break;
                default: continue;
            }
            var header = Assembly("Direction bracket",t.parent,pos,t.rotation);
            bool rule = label.name == "작은 화물만 위에 놓기 Sign";
            Plate(label,header,Vector3.zero,rule ? 3.55f : 2.05f,.34f,rule ? .047f : .04f);
            if (ceiling <= pos.y) continue;
            float length = ceiling - pos.y;
            if (ceiling < 4)
                Detail("Gallery anchor",header,new Vector3(0,length-.1f,.075f),new Vector3(1.72f,.13f,.56f),frame);
            foreach (int side in new[]{-1,1})
                Detail("Suspension rod",header,new Vector3(side*.74f,length/2,.055f),new Vector3(.055f,length,.055f),frame);
        }
    }
}
