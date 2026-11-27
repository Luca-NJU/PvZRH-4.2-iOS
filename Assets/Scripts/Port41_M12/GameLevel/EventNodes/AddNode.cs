using System;
using UnityEngine;

namespace GameLevel.EventNodes
{
    [Serializable]
    public class AddNode : EventNodeBase
    {
        public string a_PortName = "a";
        public string b_PortName = "b";
        public string result_PortName = "value";
        public override PortDefinition[] GetInputPorts() =>
            new[] { InputPort(a_PortName, PortType.Float), InputPort(b_PortName, PortType.Float) };
        public override PortDefinition[] GetOutputPorts() => new[] { OutputPort(result_PortName, PortType.Float) };
        public override T GetPortValue<T>(string portName, T fallback) =>
            portName == result_PortName ? ConvertValue(ReadInput(a_PortName, 0f) + ReadInput(b_PortName, 0f), fallback) : fallback;
    }
}
