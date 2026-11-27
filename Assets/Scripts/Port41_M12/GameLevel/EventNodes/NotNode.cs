using System;

namespace GameLevel.EventNodes
{
    public class NotNode : EventNodeBase
    {
        public NotNode() { }

        public string input_PortName;
        public string output_PortName;

        private string ValuePort => string.IsNullOrEmpty(input_PortName) ? "input" : input_PortName;
        private string ResultPort => string.IsNullOrEmpty(output_PortName) ? "output" : output_PortName;

        public override PortDefinition[] GetInputPorts() => new[]
        {
            InputPort(ValuePort, PortType.Bool)
        };

        public override PortDefinition[] GetOutputPorts() => new[]
        {
            OutputPort(ResultPort, PortType.Bool)
        };

        public override T GetPortValue<T>(string portName, T defaultValue) =>
            portName == ResultPort ? ConvertValue(!ReadInput(ValuePort, false), defaultValue) : defaultValue;

        public override void InitializeConnections(EventNodeGraph graph) => base.InitializeConnections(graph);
    }
}
