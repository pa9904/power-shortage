using UnityEngine;

public sealed class BypassDeck : MonoBehaviour
{
    public const float Height = 4.2f;
    [SerializeField] private Transform deck;
    [SerializeField] private GameObject westReturn;
    [SerializeField] private GameObject bottomEntry;
    [SerializeField] private GameObject bottomExit;
    [SerializeField] private GameObject upperGates;
    [SerializeField] private GameObject releaseLamp;
    [SerializeField] private GameObject lockLamp;

    private float destination;
    public bool Moving => deck.localPosition.y != destination;
    internal bool Locked { get; private set; }
    internal bool Unlocked { get; private set; }

    internal void Restore(bool completed)
    {
        Locked = Unlocked = completed;
        destination = completed ? 0 : Height;
        deck.localPosition = Vector3.up * destination;
        Refresh();
    }

    internal (bool, string) Unlock(bool exitPowered)
    {
        if (Unlocked) return (false, "잠금 해제 완료. 서쪽 경사로로 돌아가세요.");
        if (!exitPowered || Moving) return (false, "에어록을 출구 쪽으로 전환하세요.");
        Unlocked = true;
        Refresh();
        return (true, "상층 잠금 해제. 서쪽 경사로로 내려가 에어록을 입구 쪽으로 전환하세요.");
    }

    internal void SetFeed(bool powered, bool exitSide)
    {
        // Only the airlock controls can move the deck. Both are outside the shaft.
        destination = Locked || (Unlocked && powered && !exitSide) ? 0 : Height;
        Refresh();
    }

    internal (bool, string) Lock()
    {
        if (Locked) return (false, "우회로가 이미 고정됐습니다.");
        if (Moving || deck.localPosition.y != 0)
            return (false, "발판이 아래층에 도착해야 고정할 수 있습니다.");
        Locked = true;
        Refresh();
        return (true, "우회로 고정 완료. 입구 쪽으로 돌아가 셀을 회수하세요.");
    }

    private void Update()
    {
        if (!Moving) return;
        deck.localPosition = Vector3.MoveTowards(deck.localPosition, Vector3.up * destination, 2.8f * Time.deltaTime);
        if (!Moving) Refresh();
    }

    private void Refresh()
    {
        westReturn.SetActive(!Unlocked);
        bottomEntry.SetActive(Moving || destination != 0);
        bottomExit.SetActive(!Locked);
        upperGates.SetActive(Moving || destination != Height);
        releaseLamp.SetActive(Unlocked);
        lockLamp.SetActive(Locked);
    }

    internal void BindMotion(RoomMachinery room)
    {
        room.Gate(westReturn, bottomEntry, bottomExit, upperGates);
        room.FollowDeck(deck);
    }
}
