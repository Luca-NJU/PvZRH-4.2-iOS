using System;

namespace GameLevel.EventNodes
{
    public class IntDivideNode : EventNodeBase
    {
        public IntDivideNode() { }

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
            if (portName != ResultPort) return defaultValue;
            int left = ReadInput(LeftPort, 0);
            int right = ReadInput(RightPort, 0);
            if (right == 0)
            {
                EventNodeDebug.LogWarning($"[IntDivideNode] 除数为零！返回0，节点ID: {nodeId}");
                return ConvertValue(0, defaultValue);
            }
            return ConvertValue(unchecked((int)((long)left / right)), defaultValue);
        }

        public override void InitializeConnections(EventNodeGraph graph) => base.InitializeConnections(graph);
    }
}
