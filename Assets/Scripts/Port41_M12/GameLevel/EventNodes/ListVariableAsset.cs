using System;
using System.Collections.Generic;

namespace GameLevel.EventNodes
{
    [Serializable]
    public class ListVariableAsset : VariableAsset
    {
        public const int MaxItems = 512;
        public EventListValueType valueType;
        public List<EventListValue> values = new List<EventListValue>();

        public ListVariableAsset()
        {
        }

        public int IndexOf(object value, EventNodeRuntime runtime)
        {
            if (values == null) return -1;
            for (int i = 0; i < values.Count; i++)
            {
                EventListValue entry = values[i];
                if (entry == null)
                {
                    if (value == null) return i;
                    continue;
                }
                object v = entry.GetValue(valueType, runtime);
                if (Equals(v, value)) return i;
            }
            return -1;
        }

        public bool Mutate(int operation, int index, object value)
        {
            if (values == null) values = new List<EventListValue>();
            var op = (ListStorageOperation)operation;
            switch (op)
            {
                case ListStorageOperation.Set:
                    if (!EventListValue.TryCreate(valueType, value, out EventListValue setItem))
                        return false;
                    if (index >= 0 && index < values.Count)
                    {
                        values[index] = setItem;
                        return true;
                    }
                    return false;

                case ListStorageOperation.Add:
                    if (values.Count >= MaxItems || index < -1 || index > values.Count) return false;
                    if (!EventListValue.TryCreate(valueType, value, out EventListValue addItem))
                        return false;
                    if (index == -1) values.Add(addItem);
                    else values.Insert(index, addItem);
                    return true;

                case ListStorageOperation.Remove:
                    if (index >= 0 && index < values.Count)
                    {
                        values.RemoveAt(index);
                        return true;
                    }
                    if (value != null)
                    {
                        int found = IndexOf(value, null);
                        if (found >= 0 && found < values.Count)
                        {
                            values.RemoveAt(found);
                            return true;
                        }
                    }
                    return false;

                default:
                    return false;
            }
        }

        public bool TryRead(int index, EventNodeRuntime runtime, out object value)
        {
            value = default;
            if (values == null || index < 0 || index >= values.Count)
                return false;
            EventListValue entry = values[index];
            if (entry == null) return false;
            value = entry.GetValue(valueType, runtime);
            return true;
        }
    }
}
