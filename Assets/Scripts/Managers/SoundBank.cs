using UnityEngine;

// One clip for each entry of Sound, in the same order. Filled by the virus asset builder.
public sealed class SoundBank : ScriptableObject
{
    public AudioClip[] Clips;
    public AudioClip Clip(Sound sound) => Clips != null && (int)sound < Clips.Length ? Clips[(int)sound] : null;
}
