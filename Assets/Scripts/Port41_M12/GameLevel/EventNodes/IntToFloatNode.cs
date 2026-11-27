using System;

namespace GameLevel.EventNodes
{
    public class IntToFloatNode : EventNodeBase
    {
        public IntToFloatNode() { }

        public string int_PortName;
        public string float_PortName;

        private string ValuePort => string.IsNullOrEmpty(int_PortName) ? "int" : int_PortName;
        private string ResultPort => string.IsNullOrEmpty(float_PortName) ? "float" : float_PortName;

        public override PortDefinition[] GetInputPorts() => new[]
        {
            InputPort(ValuePort, PortType.Int)
        };

        public override PortDefinition[] GetOutputPorts() => new[]
        {
            OutputPort(ResultPort, PortType.Float)
        };

        public override T GetPortValue<T>(string portName, T defaultValue) =>
            portName == ResultPort ? ConvertValue((float)ReadInput(ValuePort, 0), defaultValue) : defaultValue;

        public override void InitializeConnections(EventNodeGraph graph) => base.InitializeConnections(graph);
    }
}
