using System;

namespace GameLevel.EventNodes
{
    public class ModifyPlantHealthNode : EventNodeBase
    {
        public ModifyPlantHealthNode() { }

        public string trigger_PortName;
        public string plant_PortName;
        public string multiplier_PortName;
        public string onModified_PortName;
        public string plantOut_PortName;

        private Plant target;

        private string TriggerPort => string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName;
        private string EntityPort => string.IsNullOrEmpty(plant_PortName) ? "plant" : plant_PortName;
        private string AmountPort => string.IsNullOrEmpty(multiplier_PortName) ? "multiplier" : multiplier_PortName;
        private string ModifiedPort => string.IsNullOrEmpty(onModified_PortName) ? "onModified" : onModified_PortName;
        private string EntityOutput => string.IsNullOrEmpty(plantOut_PortName) ? "plantOut" : plantOut_PortName;

        public override PortDefinition[] GetInputPorts() => new[]
        {
            InputPort(TriggerPort, PortType.Trigger),
            InputPort(EntityPort, PortType.Plant),
            InputPort(AmountPort, PortType.Float)
        };

        public override PortDefinition[] GetOutputPorts() => new[]
        {
            OutputPort(ModifiedPort, PortType.Trigger),
            OutputPort(EntityOutput, PortType.Plant)
        };

        public override void Execute()
        {
            target = ReadInput<Plant>(EntityPort, null);
            if (target == null) return;

            float value = ReadInput(AmountPort, 1f);
            if (float.IsNaN(value) || float.IsInfinity(value)) return;
            target.ModifyHealth(PlantHealthAdder.EventNode, value);
            TriggerConnectedNodes(ModifiedPort);
        }

        public override T GetPortValue<T>(string portName, T defaultValue) =>
            portName == EntityOutput && target != null ? ConvertValue(target, defaultValue) : defaultValue;

        public override void InitializeConnections(EventNodeGraph graph) => base.InitializeConnections(graph);
    }
}
