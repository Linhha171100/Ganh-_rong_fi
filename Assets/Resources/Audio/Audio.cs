using UnityEngine;
using System.Collections.Generic;
using System.Linq;

[System.Serializable]
public class SoundItem
{
    [Tooltip("Tên duy nhất để gọi âm thanh này bằng code.")]
    public string name;

    [Tooltip("AudioClip sẽ được phát.")]
    public AudioClip clip;

    [Tooltip("Kênh âm thanh mà âm thanh này sẽ được phát trên đó (ví dụ: Music, SFX, UI).")]
    public string channelName = "SFX"; // Mặc định là kênh SFX

    [Tooltip("Âm lượng mặc định của âm thanh này (0.0 đến 1.0). Sẽ được nhân với âm lượng của kênh.")]
    [Range(0f, 1f)]
    public float defaultVolume = 1f;

    [Tooltip("Độ cao (pitch) mặc định của âm thanh này (ví dụ: 1 là bình thường).")]
    [Range(0.1f, 3f)]
    public float defaultPitch = 1f;

    [Tooltip("Âm thanh này có tự động lặp lại không? (Thường dùng cho nhạc nền, âm thanh môi trường).")]
    public bool loop = false;

    // Tuỳ chọn: AudioMixerGroup để điều hướng output
    // public UnityEngine.Audio.AudioMixerGroup outputMixerGroup;
}

// Lớp cấu hình một kênh âm thanh trong Inspector
[System.Serializable]
public class ChannelConfiguration
{
    [Tooltip("Tên duy nhất cho kênh này (ví dụ: Music, SFX_Player, UI_Sounds).")]
    public string name = "SFX";

    [Tooltip("AudioSource được sử dụng bởi kênh này. Nếu để trống, sẽ tự động tạo.")]
    public AudioSource source;

    [Tooltip("Âm lượng mặc định ban đầu cho kênh này khi game khởi chạy lần đầu (0.0 đến 1.0).")]
    [Range(0f, 1f)]
    public float initialChannelVolume = 1f;

    [Tooltip("Kênh này có bị tắt tiếng ban đầu không?")]
    public bool initiallyMuted = false;

    // Dùng nội bộ để lưu trữ âm lượng hiện tại của kênh (sau khi load từ PlayerPrefs)
    [HideInInspector] public float currentChannelVolume;
    [HideInInspector] public bool isMuted;

    // Tuỳ chọn: AudioMixerGroup mặc định cho kênh này
    // public UnityEngine.Audio.AudioMixerGroup outputMixerGroup;
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Tooltip("Danh sách tất cả các âm thanh trong game của bạn.")]
    public List<SoundItem> soundItems = new List<SoundItem>();

    [Tooltip("Danh sách cấu hình các kênh âm thanh.")]
    public List<ChannelConfiguration> channelConfigurations = new List<ChannelConfiguration>();

    private Dictionary<string, SoundItem> _soundMap = new Dictionary<string, SoundItem>();
    private Dictionary<string, ChannelConfiguration> _channelMap = new Dictionary<string, ChannelConfiguration>();
    // Lưu trữ tên SoundItem đang phát lặp lại trên một kênh (Key: channelName, Value: soundItemName)
    private Dictionary<string, string> _currentlyLoopingSoundOnChannel = new Dictionary<string, string>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeManager();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeManager()
    {
        // 1. Khởi tạo các kênh âm thanh
        foreach (var config in channelConfigurations)
        {
            if (string.IsNullOrEmpty(config.name))
            {
                Debug.LogError("[AudioManager] Một ChannelConfiguration có tên rỗng!");
                continue;
            }

            if (_channelMap.ContainsKey(config.name))
            {
                Debug.LogWarning($"[AudioManager] Tên kênh bị trùng: {config.name}. Bỏ qua kênh trùng lặp.");
                continue;
            }

            if (config.source == null)
            {
                GameObject channelGO = new GameObject($"AudioChannel_{config.name}");
                channelGO.transform.SetParent(transform);
                config.source = channelGO.AddComponent<AudioSource>();
            }

            config.source.playOnAwake = false;
            // if (config.outputMixerGroup != null) // Dành cho AudioMixer
            // {
            //    config.source.outputAudioMixerGroup = config.outputMixerGroup;
            // }

            // Load cài đặt volume và mute cho kênh từ PlayerPrefs
            config.currentChannelVolume = PlayerPrefs.GetFloat(GetChannelVolumeKey(config.name), config.initialChannelVolume);
            config.isMuted = PlayerPrefs.GetInt(GetChannelMuteKey(config.name), config.initiallyMuted ? 1 : 0) == 1;

            config.source.volume = config.currentChannelVolume; // Âm lượng nguồn ban đầu dựa trên cài đặt kênh
            config.source.mute = config.isMuted;

            _channelMap[config.name] = config;
            // Debug.Log($"[AudioManager] Initialized channel: {config.name} with volume {config.currentChannelVolume}, muted: {config.isMuted}");
        }

        // 2. Khởi tạo danh sách âm thanh
        foreach (var item in soundItems)
        {
            if (string.IsNullOrEmpty(item.name))
            {
                Debug.LogError("[AudioManager] Một SoundItem có tên rỗng!");
                continue;
            }
            if (item.clip == null)
            {
                Debug.LogWarning($"[AudioManager] SoundItem '{item.name}' không có AudioClip được gán.");
                continue;
            }
            if (!_channelMap.ContainsKey(item.channelName))
            {
                Debug.LogWarning($"[AudioManager] SoundItem '{item.name}' tham chiếu đến kênh không tồn tại: '{item.channelName}'. Âm thanh này sẽ không thể phát.");
                continue;
            }
            if (_soundMap.ContainsKey(item.name))
            {
                Debug.LogWarning($"[AudioManager] Tên SoundItem bị trùng: {item.name}. Âm thanh trước đó sẽ bị ghi đè trong map.");
            }
            _soundMap[item.name] = item;
        }
    }

    /// <summary>
    /// Phát một âm thanh dựa theo tên đã định nghĩa.
    /// </summary>
    /// <param name="soundName">Tên của SoundItem.</param>
    /// <param name="volumeScale">Tỷ lệ âm lượng (0.0 đến 1.0+) so với (defaultVolume * channelVolume). 1.0 là không thay đổi.</param>
    /// <param name="pitchScale">Tỷ lệ pitch (0.1 đến 3.0+) so với defaultPitch. 1.0 là không thay đổi.</param>
    public void Play(string soundName, float volumeScale = 1.0f, float? pitchScale = null)
    {
        if (!_soundMap.TryGetValue(soundName, out SoundItem soundItem))
        {
            Debug.LogError($"[AudioManager] Không tìm thấy âm thanh với tên: {soundName}");
            return;
        }

        if (soundItem.clip == null)
        {
            Debug.LogError($"[AudioManager] AudioClip của '{soundName}' là null.");
            return;
        }

        if (!_channelMap.TryGetValue(soundItem.channelName, out ChannelConfiguration channelConfig))
        {
            Debug.LogError($"[AudioManager] Không tìm thấy kênh '{soundItem.channelName}' cho âm thanh '{soundName}'.");
            return;
        }

        if (channelConfig.source == null)
        {
            Debug.LogError($"[AudioManager] AudioSource của kênh '{channelConfig.name}' là null.");
            return;
        }

        if (channelConfig.isMuted) return; // Không phát nếu kênh bị mute

        AudioSource targetSource = channelConfig.source;
        float finalBaseVolume = channelConfig.currentChannelVolume * soundItem.defaultVolume;
        float finalPlaybackVolume = finalBaseVolume * volumeScale;
        float finalPitch = soundItem.defaultPitch * (pitchScale ?? 1.0f);

        if (soundItem.loop)
        {
            // Dừng âm thanh đang lặp trên kênh này (nếu có)
            if (_currentlyLoopingSoundOnChannel.TryGetValue(channelConfig.name, out string playingSound) && playingSound != soundName)
            {
                // Chỉ dừng nếu đó là một âm thanh khác
                // targetSource.Stop(); // Không cần thiết nếu clip thay đổi sẽ tự dừng
            }
            else if (targetSource.isPlaying && targetSource.clip == soundItem.clip)
            {
                // Nếu âm thanh này đã đang phát và lặp lại, có thể không cần làm gì hoặc restart
                // Để đơn giản, chúng ta sẽ luôn thiết lập lại và phát
            }


            targetSource.clip = soundItem.clip;
            targetSource.loop = true;
            targetSource.volume = finalPlaybackVolume; // Âm lượng cho âm thanh lặp sẽ dùng trực tiếp giá trị này
            targetSource.pitch = finalPitch;
            // if (soundItem.outputMixerGroup != null) targetSource.outputAudioMixerGroup = soundItem.outputMixerGroup;
            // else if (channelConfig.outputMixerGroup != null) targetSource.outputAudioMixerGroup = channelConfig.outputMixerGroup;

            targetSource.Play();
            _currentlyLoopingSoundOnChannel[channelConfig.name] = soundName;
        }
        else // SFX (không lặp)
        {
            // Đối với PlayOneShot, volumeScale của nó sẽ nhân với AudioSource.volume hiện tại.
            // AudioSource.volume của kênh đã là channelConfig.currentChannelVolume.
            // Vậy, scale cho PlayOneShot cần là soundItem.defaultVolume * volumeScale (runtime).
            float oneShotScale = soundItem.defaultVolume * volumeScale;

            // Pitch cho PlayOneShot phức tạp hơn nếu muốn thay đổi mỗi lần gọi mà không ảnh hưởng source chính.
            // Giải pháp đơn giản: SFX phát với pitch mặc định của SoundItem.
            // Hoặc thay đổi pitch của source tạm thời (có thể ảnh hưởng SFX khác nếu phát chồng chéo).
            // Để an toàn, tạm thời không thay đổi pitch của source cho PlayOneShot, hoặc chấp nhận nó dùng pitch của source.
            // Nếu muốn pitch riêng cho từng SFX one-shot, cần pool AudioSource.
            // Ở đây, ta sẽ đặt pitch của source, nhưng nó sẽ ảnh hưởng các âm thanh one-shot khác trên cùng source nếu chúng phát quá nhanh.
            float originalPitch = targetSource.pitch;
            targetSource.pitch = finalPitch; // Đặt pitch cho lần phát này

            // if (soundItem.outputMixerGroup != null) targetSource.outputAudioMixerGroup = soundItem.outputMixerGroup;
            // else if (channelConfig.outputMixerGroup != null) targetSource.outputAudioMixerGroup = channelConfig.outputMixerGroup;

            targetSource.PlayOneShot(soundItem.clip, oneShotScale);

            targetSource.pitch = originalPitch; // Khôi phục pitch (có thể không lý tưởng cho các SFX chồng chéo)
                                                // Một giải pháp tốt hơn là SFX có pitch riêng sẽ cần một AudioSource riêng từ một pool.
                                                // Hoặc đơn giản là SFX dùng pitch cố định của kênh.
                                                // Trong ví dụ này, chúng ta chấp nhận việc thay đổi pitch của source.
        }
    }

    /// <summary>
    /// Dừng một âm thanh đang lặp cụ thể bằng tên của nó.
    /// </summary>
    public void Stop(string soundName)
    {
        if (!_soundMap.TryGetValue(soundName, out SoundItem soundItem))
        {
            Debug.LogWarning($"[AudioManager] Không tìm thấy âm thanh để dừng: {soundName}");
            return;
        }

        if (!soundItem.loop) // Chỉ dừng các âm thanh được đánh dấu là lặp
        {
            // Debug.LogWarning($"[AudioManager] Âm thanh '{soundName}' không phải là âm thanh lặp, không thể 'Stop' theo cách này. SFX tự dừng.");
            return;
        }

        if (_channelMap.TryGetValue(soundItem.channelName, out ChannelConfiguration channelConfig))
        {
            if (_currentlyLoopingSoundOnChannel.TryGetValue(channelConfig.name, out string playingSoundName) && playingSoundName == soundName)
            {
                if (channelConfig.source != null && channelConfig.source.clip == soundItem.clip)
                {
                    channelConfig.source.Stop();
                    _currentlyLoopingSoundOnChannel.Remove(channelConfig.name);
                    // Debug.Log($"[AudioManager] Đã dừng âm thanh lặp '{soundName}' trên kênh '{channelConfig.name}'.");
                }
            }
        }
    }

    /// <summary>
    /// Dừng tất cả âm thanh đang phát trên một kênh cụ thể.
    /// </summary>
    public void StopChannel(string channelName)
    {
        if (_channelMap.TryGetValue(channelName, out ChannelConfiguration channelConfig))
        {
            if (channelConfig.source != null)
            {
                channelConfig.source.Stop();
                // Debug.Log($"[AudioManager] Đã dừng kênh '{channelName}'.");
            }
            if (_currentlyLoopingSoundOnChannel.ContainsKey(channelName))
            {
                _currentlyLoopingSoundOnChannel.Remove(channelName);
            }
        }
        else
        {
            Debug.LogWarning($"[AudioManager] Không tìm thấy kênh để dừng: {channelName}");
        }
    }


    /// <summary>
    /// Đặt âm lượng cho một kênh cụ thể. Thay đổi này sẽ được lưu.
    /// </summary>
    public void SetChannelVolume(string channelName, float volume)
    {
        if (_channelMap.TryGetValue(channelName, out ChannelConfiguration channelConfig))
        {
            volume = Mathf.Clamp01(volume);
            channelConfig.currentChannelVolume = volume; // Cập nhật giá trị lưu trữ nội bộ
            PlayerPrefs.SetFloat(GetChannelVolumeKey(channelName), volume);
            PlayerPrefs.Save();

            // Nếu có âm thanh lặp đang phát trên kênh này, cập nhật volume của nó
            if (_currentlyLoopingSoundOnChannel.TryGetValue(channelName, out string playingSoundName))
            {
                if (_soundMap.TryGetValue(playingSoundName, out SoundItem playingSoundItem))
                {
                    // Âm lượng của AudioSource là kết hợp của âm lượng kênh và âm lượng mặc định của sound item
                    channelConfig.source.volume = channelConfig.currentChannelVolume * playingSoundItem.defaultVolume;
                }
            }
            else // Nếu không có âm thanh lặp, chỉ cần đặt âm lượng của AudioSource thành âm lượng kênh
            {
                 channelConfig.source.volume = volume;
            }
            // Debug.Log($"[AudioManager] Âm lượng kênh '{channelName}' được đặt thành: {volume}. Âm lượng AudioSource: {channelConfig.source.volume}");
        }
        else
        {
            Debug.LogWarning($"[AudioManager] Không tìm thấy kênh '{channelName}' để đặt âm lượng.");
        }
    }

    /// <summary>
    /// Lấy âm lượng hiện tại của một kênh.
    /// </summary>
    public float GetChannelVolume(string channelName)
    {
        if (_channelMap.TryGetValue(channelName, out ChannelConfiguration channelConfig))
        {
            return channelConfig.currentChannelVolume;
        }
        Debug.LogWarning($"[AudioManager] Không tìm thấy kênh '{channelName}' để lấy âm lượng.");
        return 0f;
    }

    /// <summary>
    /// Mute hoặc Unmute một kênh cụ thể. Thay đổi này sẽ được lưu.
    /// </summary>
    public void SetChannelMute(string channelName, bool isMuted)
    {
        if (_channelMap.TryGetValue(channelName, out ChannelConfiguration channelConfig))
        {
            channelConfig.isMuted = isMuted;
            if (channelConfig.source != null)
            {
                channelConfig.source.mute = isMuted;
            }
            PlayerPrefs.SetInt(GetChannelMuteKey(channelName), isMuted ? 1 : 0);
            PlayerPrefs.Save();
            // Debug.Log($"[AudioManager] Kênh '{channelName}' muted: {isMuted}");
        }
        else
        {
            Debug.LogWarning($"[AudioManager] Không tìm thấy kênh '{channelName}' để mute/unmute.");
        }
    }

    /// <summary>
    /// Kiểm tra xem một kênh có đang bị mute không.
    /// </summary>
    public bool IsChannelMuted(string channelName)
    {
        if (_channelMap.TryGetValue(channelName, out ChannelConfiguration channelConfig))
        {
            return channelConfig.isMuted;
        }
        Debug.LogWarning($"[AudioManager] Không tìm thấy kênh '{channelName}' để kiểm tra trạng thái mute.");
        return false;
    }

    // Helper methods cho PlayerPrefs keys để tránh lỗi gõ nhầm
    private string GetChannelVolumeKey(string channelName) => $"AudioManager_{channelName}_Volume";
    private string GetChannelMuteKey(string channelName) => $"AudioManager_{channelName}_Mute";


    // Các hàm tiện ích khác có thể thêm:
    // public void PlayMusic(string musicName, float volumeScale = 1.0f) => Play(musicName, volumeScale);
    // public void PlaySFX(string sfxName, float volumeScale = 1.0f) => Play(sfxName, volumeScale);
    // public void StopMusic(string musicName) => Stop(musicName);
    // public void MuteAllSFXChannels(bool mute) { /* duyệt qua các kênh được tag là SFX */ }
    // public void SetMasterVolume(float masterVolume) { /* Điều chỉnh tất cả các kênh dựa trên master */ }
}