using UnityEngine;

// UI clicks stay live while device sounds are paused. Nothing here owns puzzle state.
internal sealed class FacilityAudio
{
    private const string Setting = "Workshop.SoundEnabled";
    private readonly AudioSource devices, menu, motor;
    private readonly AudioClip insert = Load("impactMetal_002");
    private readonly AudioClip collect = Load("impactMetal_004");
    private readonly AudioClip door = Load("doorOpen_000");
    private readonly AudioClip toggle = Load("impactMetal_000");
    private readonly AudioClip reject = Load("laserRetro_000");
    private readonly AudioClip click = Load("laserSmall_000");
    private readonly AudioClip idleMotor = Load("spaceEngineLow_002");
    private readonly AudioClip close = Load("doorClose_000");
    private readonly AudioClip clutch = Load("engineCircular_000");
    private readonly AudioClip ignition = Load("spaceEngineLarge_000");
    private float nextReject;
    internal bool Enabled { get; private set; }

    internal FacilityAudio(GameObject owner)
    {
        var camera = Camera.main;
        if (camera != null && !camera.TryGetComponent<AudioListener>(out _))
            camera.gameObject.AddComponent<AudioListener>();

        Enabled = PlayerPrefs.GetInt(Setting, 1) != 0;
        devices = Source(owner);
        menu = Source(owner);
        motor = Source(owner);
        motor.loop = true;
        motor.clip = idleMotor;
        motor.volume = 0;
    }

    private static AudioClip Load(string name) => Resources.Load<AudioClip>("Facility/Audio/" + name);

    private static AudioSource Source(GameObject owner)
    {
        var source = owner.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0;
        return source;
    }

    private void Play(AudioClip clip, float level)
    {
        if (Enabled && clip != null) devices.PlayOneShot(clip, level);
    }

    internal void CloseDoor() => Play(close, .26f);

    internal void Insert() => Play(insert, .34f);
    internal void Collect() => Play(collect, .28f);
    internal void Switch() => Play(toggle, .19f);
    internal void OpenDoor() => Play(door, .34f);

    internal void Reject()
    {
        if (Time.unscaledTime < nextReject) return;
        nextReject = Time.unscaledTime + .22f;
        Play(reject, .17f);
    }

    internal void Click()
    {
        if (Enabled && click != null) menu.PlayOneShot(click, .14f);
    }

    internal void Toggle()
    {
        Enabled = !Enabled;
        PlayerPrefs.SetInt(Setting, Enabled ? 1 : 0);
        PlayerPrefs.Save();
        if (Enabled) Click();
        else
        {
            menu.Stop();
            StopDevices();
        }
    }

    internal enum Drive { Standard, Coupling, MainPower }

    internal void SetMotor(bool moving, Drive drive)
    {
        if (!Enabled) return;
        if (moving)
        {
            var selected = drive switch
            {
                Drive.Coupling => clutch,
                Drive.MainPower => ignition,
                _ => idleMotor
            };
            if (motor.clip != selected)
            {
                motor.Stop();
                motor.volume = 0;
                motor.clip = selected;
            }
        }
        if (motor.clip == null) return;
        if (!motor.isPlaying)
        {
            if (!moving) return;
            motor.Play();
        }
        motor.volume = Mathf.MoveTowards(motor.volume, moving ? .13f : 0, Time.deltaTime);
        if (!moving && motor.volume == 0) motor.Stop();
    }

    // Keep UI and hand sounds centred. Each physical mechanism has its own emitter.
    private readonly System.Collections.Generic.List<AudioSource> spatial = new();

    internal AudioSource Mechanism(Transform parent, Vector3 position)
    {
        var point = new GameObject("Machine sound").transform;
        point.SetParent(parent, false);
        point.position = position;
        var source = Source(point.gameObject);
        source.spatialBlend = 1;
        source.dopplerLevel = 0;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.minDistance = 2;
        source.maxDistance = 24;
        source.clip = idleMotor;
        source.volume = .19f;
        source.loop = true;
        spatial.Add(source);
        return source;
    }

    internal void DriveAt(AudioSource source)
    {
        if (!Enabled || source.isPlaying) return;
        source.Play();
    }

    internal void DockAt(AudioSource source)
    {
        source.Stop();
        if (Enabled && collect) source.PlayOneShot(collect, 1.7f);
    }

    internal void Pause()
    {
        devices.Pause();
        motor.Pause();
        foreach (var source in spatial) source.Pause();
    }

    internal void Resume()
    {
        devices.UnPause();
        motor.UnPause();
        foreach (var source in spatial) source.UnPause();
    }

    internal void StopDevices()
    {
        // Room objects may have been destroyed before the stage on scene unload.
        foreach (var source in spatial) if (source) source.Stop();
        if (devices) devices.Stop();
        if (!motor) return;
        motor.Stop();
        motor.volume = 0;
    }
}
