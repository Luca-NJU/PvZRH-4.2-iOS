using System;
using System.Collections.Generic;
using PlantType = MixData.PlantType;

namespace GameLevel.EventNodes
{
    public class MergePlantTypeListsNode : EventNodeBase
    {
        public MergePlantTypeListsNode() { }

        public string listA_PortName;
        public string listB_PortName;
        public string mergedList_PortName;
        public string count_PortName;

        private string FirstPort => string.IsNullOrEmpty(listA_PortName) ? "listA" : listA_PortName;
        private string SecondPort => string.IsNullOrEmpty(listB_PortName) ? "listB" : listB_PortName;
        private string MergedPort => string.IsNullOrEmpty(mergedList_PortName) ? "mergedList" : mergedList_PortName;
        private string CountPort => string.IsNullOrEmpty(count_PortName) ? "count" : count_PortName;

        public override PortDefinition[] GetInputPorts() => new[]
        {
            InputPort(FirstPort, PortType.PlantTypeList),
            InputPort(SecondPort, PortType.PlantTypeList)
        };

        public override PortDefinition[] GetOutputPorts() => new[]
        {
            OutputPort(MergedPort, PortType.PlantTypeList),
            OutputPort(CountPort, PortType.Int)
        };

        public override T GetPortValue<T>(string portName, T defaultValue)
        {
            bool count = portName == CountPort || portName == "数量";
            if (!count && portName != MergedPort) return defaultValue;
            var first = ReadInput<List<PlantType>>(FirstPort, null);
            var second = ReadInput<List<PlantType>>(SecondPort, null);
            if (count) return ConvertValue((first?.Count ?? 0) + (second?.Count ?? 0), defaultValue);
            var merged = new List<PlantType>();
            if (first != null) merged.AddRange(first);
            if (second != null) merged.AddRange(second);
            return ConvertValue(merged, defaultValue);
        }

        public override void InitializeConnections(EventNodeGraph graph) => base.InitializeConnections(graph);
    }
}
