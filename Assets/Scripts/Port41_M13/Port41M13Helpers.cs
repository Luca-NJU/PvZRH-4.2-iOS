using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameLevel.RogueShooting
{
    public class ShootingModeHelper { }
    [System.Serializable]
    public class DataRecord<T>
    {
        public T element;
        public int victoryTimes;

        public DataRecord()
        {
        }

        public DataRecord(T element, int victoryTimes = 0)
        {
            this.element = element;
            this.victoryTimes = victoryTimes;
        }
    }
    }

namespace AutoChess { }
namespace Core.RightMenu { }
namespace RhythmGameEditor { }
namespace OpenBLive.Runtime { }

public static class TalentRegistry
{
    private static TalentDatas cached;
    public static TalentDatas LoadAll()
    {
        if (cached != null) return cached;
        var ta = Resources.Load<TextAsset>("talent/TalentData");
        cached = ta != null ? (JsonUtility.FromJson<TalentDatas>(ta.text) ?? new TalentDatas()) : new TalentDatas();
        cached.talentDatas ??= new List<TalentData>();
        return cached;
    }
}

// Forward-milestone MonoBehaviour/UI placeholders (replaced cleanly in M14/M15/M16 merges)
// M16_PLACEHOLDER_START
namespace RhythmGameEditor
{
    public class NoteObject : MonoBehaviour { }
}
// M16_PLACEHOLDER_END
