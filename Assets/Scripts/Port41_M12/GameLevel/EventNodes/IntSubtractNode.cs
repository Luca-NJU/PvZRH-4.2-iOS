using System;

namespace GameLevel.EventNodes
{
    public class IntSubtractNode : EventNodeBase
    {
        public IntSubtractNode() { }

        public string a_PortName;
        public string b_PortName;
        public string result_PortName;

        private string LeftPort => string.IsNullOrEmpty(a_PortName) ? "a" : a_PortName;
        private string RightPort => string.IsNullOrEmpty(b_PortName) ? "b" : b_PortName;
        private string ResultPort => string.IsNullOrEmpty(result_PortName) ? "result" : result_PortName;

        public override PortDefinition[] GetInputPorts() => new[]
        {
            InputPort(LeftPort, PortType.Int),
            InputPort(RightPort, PortType.Int)
        };

        public override PortDefinition[] GetOutputPorts() => new[]
        {
            OutputPort(ResultPort, PortType.Int)
        };

        public override T GetPortValue<T>(string portName, T defaultValue)
        {
            return portName == ResultPort
                ? ConvertValue(ReadInput(LeftPort, 0) - ReadInput(RightPort, 0), defaultValue)
                : defaultValue;
        }

        public override void InitializeConnections(EventNodeGraph graph) => base.InitializeConnections(graph);
    }
}
