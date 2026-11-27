using System;
using UnityEngine;

namespace GameLevel.EventNodes
{
    [Serializable]
    public class CompareIntNode : EventNodeBase
    {
        public string trigger_PortName = "trigger";
        public string valueA_PortName = "a";
        public string valueB_PortName = "b";
        public string greater_PortName = "greater";
        public string less_PortName = "less";
        public string equal_PortName = "equal";

        private int Compare()
        {
            int a = ReadInput(valueA_PortName, 0);
            int b = ReadInput(valueB_PortName, 0);
            return a.CompareTo(b);
        }
        public override void Execute()
        {
            int result = Compare();
            TriggerConnectedNodes(result > 0 ? greater_PortName : result < 0 ? less_PortName : equal_PortName);
        }
        public override PortDefinition[] GetInputPorts() => new[]
        {
            InputPort(trigger_PortName), InputPort(valueA_PortName, PortType.Int), InputPort(valueB_PortName, PortType.Int)
        };
        public override PortDefinition[] GetOutputPorts() => new[]
        {
            OutputPort(greater_PortName, PortType.Bool), OutputPort(less_PortName, PortType.Bool), OutputPort(equal_PortName, PortType.Bool),
            OutputPort("isGreater", PortType.Bool), OutputPort("isLess", PortType.Bool), OutputPort("isEqual", PortType.Bool)
        };
        public override T GetPortValue<T>(string portName, T fallback)
        {
            if (portName == greater_PortName || portName == "isGreater") return ConvertValue(Compare() > 0, fallback);
            if (portName == less_PortName || portName == "isLess") return ConvertValue(Compare() < 0, fallback);
            if (portName == equal_PortName || portName == "isEqual") return ConvertValue(Compare() == 0, fallback);
            return fallback;
        }
    }
}
