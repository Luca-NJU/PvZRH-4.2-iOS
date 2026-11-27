using System;

namespace GameLevel.EventNodes
{
    public class OrNode : EventNodeBase
    {
        public OrNode() { }

        public string a_PortName;
        public string b_PortName;
        public string output_PortName;

        private string LeftPort => string.IsNullOrEmpty(a_PortName) ? "a" : a_PortName;
        private string RightPort => string.IsNullOrEmpty(b_PortName) ? "b" : b_PortName;
        private string ResultPort => string.IsNullOrEmpty(output_PortName) ? "output" : output_PortName;

        public override PortDefinition[] GetInputPorts() => new[]
        {
            InputPort(LeftPort, PortType.Bool),
            InputPort(RightPort, PortType.Bool)
        };

        public override PortDefinition[] GetOutputPorts() => new[]
        {
            OutputPort(ResultPort, PortType.Bool)
        };

        public override T GetPortValue<T>(string portName, T defaultValue)
        {
            return portName == ResultPort
                ? ConvertValue(ReadInput(LeftPort, false) || ReadInput(RightPort, false), defaultValue)
                : defaultValue;
        }

        public override void InitializeConnections(EventNodeGraph graph) => base.InitializeConnections(graph);
    }
}
