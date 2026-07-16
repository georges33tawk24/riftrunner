using System;
using System.Collections.Generic;
using UnityEngine;

namespace RiftRunner.Presentation
{
[DisallowMultipleComponent]
public sealed class SpriteSequenceAnimator : MonoBehaviour
{
    [Serializable]
    private sealed class SequenceDefinition
    {
        public string name = string.Empty;
        public Sprite[] frames = Array.Empty<Sprite>();
        public float framesPerSecond = 12f;
        public bool loop = true;
    }

    private sealed class RuntimeSequence
    {
        public RuntimeSequence(Sprite[] frames, float framesPerSecond, bool loop)
        {
            Frames = frames;
            FrameDuration = 1f / framesPerSecond;
            Loop = loop;
        }

        public Sprite[] Frames { get; }
        public float FrameDuration { get; }
        public bool Loop { get; }
    }

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private List<SequenceDefinition> sequences = new List<SequenceDefinition>();

    private readonly Dictionary<string, RuntimeSequence> runtimeSequences =
        new Dictionary<string, RuntimeSequence>(StringComparer.Ordinal);
    private RuntimeSequence currentSequence;
    private int frameIndex;
    private float frameTime;

    public string CurrentState { get; private set; }

    public void Configure(SpriteRenderer configuredRenderer)
    {
        spriteRenderer = configuredRenderer != null
            ? configuredRenderer
            : throw new ArgumentNullException(nameof(configuredRenderer));
        RebuildSerializedSequences();
    }

    public void RegisterSequence(
        string stateName,
        Sprite[] frames,
        float framesPerSecond,
        bool loop)
    {
        ValidateSequence(stateName, frames, framesPerSecond);
        runtimeSequences[stateName] = new RuntimeSequence(
            (Sprite[])frames.Clone(),
            framesPerSecond,
            loop);
    }

    public bool Play(string stateName)
    {
        if (string.IsNullOrWhiteSpace(stateName))
        {
            throw new ArgumentException("Animation state name is required.", nameof(stateName));
        }

        EnsureConfigured();
        CurrentState = stateName;
        if (!runtimeSequences.TryGetValue(stateName, out RuntimeSequence sequence))
        {
            currentSequence = null;
            return false;
        }

        if (ReferenceEquals(currentSequence, sequence))
        {
            return true;
        }

        currentSequence = sequence;
        frameIndex = 0;
        frameTime = 0f;
        spriteRenderer.sprite = currentSequence.Frames[0];
        return true;
    }

    public void Tick(float deltaTime)
    {
        if (deltaTime < 0f || float.IsNaN(deltaTime) || float.IsInfinity(deltaTime))
        {
            throw new ArgumentOutOfRangeException(nameof(deltaTime));
        }

        if (currentSequence == null || currentSequence.Frames.Length <= 1)
        {
            return;
        }

        frameTime += deltaTime;
        while (frameTime >= currentSequence.FrameDuration)
        {
            frameTime -= currentSequence.FrameDuration;
            if (frameIndex + 1 < currentSequence.Frames.Length)
            {
                frameIndex++;
            }
            else if (currentSequence.Loop)
            {
                frameIndex = 0;
            }
            else
            {
                frameIndex = currentSequence.Frames.Length - 1;
                frameTime = 0f;
                break;
            }

            spriteRenderer.sprite = currentSequence.Frames[frameIndex];
        }
    }

    private void Update()
    {
        Tick(Time.deltaTime);
    }

    private void RebuildSerializedSequences()
    {
        runtimeSequences.Clear();
        for (int index = 0; index < sequences.Count; index++)
        {
            SequenceDefinition sequence = sequences[index];
            if (sequence == null || string.IsNullOrWhiteSpace(sequence.name) ||
                sequence.frames == null || sequence.frames.Length == 0 ||
                sequence.framesPerSecond <= 0f)
            {
                continue;
            }

            RegisterSequence(
                sequence.name,
                sequence.frames,
                sequence.framesPerSecond,
                sequence.loop);
        }
    }

    private void EnsureConfigured()
    {
        if (spriteRenderer == null)
        {
            throw new InvalidOperationException(
                "SpriteSequenceAnimator requires an explicitly configured SpriteRenderer.");
        }
    }

    private static void ValidateSequence(
        string stateName,
        Sprite[] frames,
        float framesPerSecond)
    {
        if (string.IsNullOrWhiteSpace(stateName))
        {
            throw new ArgumentException("Animation state name is required.", nameof(stateName));
        }

        if (frames == null || frames.Length == 0)
        {
            throw new ArgumentException("At least one sprite frame is required.", nameof(frames));
        }

        for (int index = 0; index < frames.Length; index++)
        {
            if (frames[index] == null)
            {
                throw new ArgumentException("Sprite frames cannot contain null.", nameof(frames));
            }
        }

        if (framesPerSecond <= 0f || float.IsNaN(framesPerSecond) || float.IsInfinity(framesPerSecond))
        {
            throw new ArgumentOutOfRangeException(nameof(framesPerSecond));
        }
    }
}
}
