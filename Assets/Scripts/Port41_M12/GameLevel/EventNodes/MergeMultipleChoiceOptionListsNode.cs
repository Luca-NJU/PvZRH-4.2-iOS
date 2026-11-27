using System;
using System.Collections.Generic;

namespace GameLevel.EventNodes
{
    public class MergeMultipleChoiceOptionListsNode : EventNodeBase
    {
        public MergeMultipleChoiceOptionListsNode() { }

        public string list1_PortName;
        public string list2_PortName;
        public bool cancelMerge;

        private const string CancelPort = "取消合并";
        private const string MergedPort = "合并列表";

        private string FirstPort => string.IsNullOrEmpty(list1_PortName) ? "list1" : list1_PortName;
        private string SecondPort => string.IsNullOrEmpty(list2_PortName) ? "list2" : list2_PortName;

        public override PortDefinition[] GetInputPorts() => new[]
        {
            InputPort(FirstPort, PortType.GameObject),
            InputPort(SecondPort, PortType.GameObject),
            InputPort(CancelPort, PortType.Bool)
        };

        public override PortDefinition[] GetOutputPorts() => new[]
        {
            OutputPort(MergedPort, PortType.GameObject)
        };

        public override void Execute() => TriggerConnectedNodes("完成");

        public override T GetPortValue<T>(string portName, T defaultValue = default)
        {
            if (portName != MergedPort) return defaultValue;
            var merged = new List<MultipleChoiceOptionData>();
            var first = ReadInput<List<MultipleChoiceOptionData>>(FirstPort, null);
            if (first != null) merged.AddRange(first);
            if (!ReadInput(CancelPort, cancelMerge))
            {
                var second = ReadInput<List<MultipleChoiceOptionData>>(SecondPort, null);
                if (second != null) merged.AddRange(second);
            }
            return ConvertValue(merged, defaultValue);
        }

        public override void InitializeConnections(EventNodeGraph graph) => base.InitializeConnections(graph);
    }
}
