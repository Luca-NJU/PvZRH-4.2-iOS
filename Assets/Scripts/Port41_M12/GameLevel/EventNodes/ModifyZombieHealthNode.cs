using System;

namespace GameLevel.EventNodes
{
    public class ModifyZombieHealthNode : EventNodeBase
    {
        public ModifyZombieHealthNode() { }

        public string trigger_PortName;
        public string zombie_PortName;
        public string ratio_PortName;
        public string onModified_PortName;
        public string zombieOut_PortName;

        private Zombie target;

        private string TriggerPort => string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName;
        private string EntityPort => string.IsNullOrEmpty(zombie_PortName) ? "zombie" : zombie_PortName;
        private string AmountPort => string.IsNullOrEmpty(ratio_PortName) ? "ratio" : ratio_PortName;
        private string ModifiedPort => string.IsNullOrEmpty(onModified_PortName) ? "onModified" : onModified_PortName;
        private string EntityOutput => string.IsNullOrEmpty(zombieOut_PortName) ? "zombieOut" : zombieOut_PortName;

        public override PortDefinition[] GetInputPorts() => new[]
        {
            InputPort(TriggerPort, PortType.Trigger),
            InputPort(EntityPort, PortType.Zombie),
            InputPort(AmountPort, PortType.Float)
        };

        public override PortDefinition[] GetOutputPorts() => new[]
        {
            OutputPort(ModifiedPort, PortType.Trigger),
            OutputPort(EntityOutput, PortType.Zombie)
        };

        public override void Execute()
        {
            target = ReadInput<Zombie>(EntityPort, null);
            if (target == null) return;

            float value = ReadInput(AmountPort, 1f);
            if (float.IsNaN(value) || float.IsInfinity(value)) return;
            Lawnf.SetZombieHealth(target, value);
            TriggerConnectedNodes(ModifiedPort);
        }

        public override T GetPortValue<T>(string portName, T defaultValue) =>
            portName == EntityOutput && target != null ? ConvertValue(target, defaultValue) : defaultValue;

        public override void InitializeConnections(EventNodeGraph graph) => base.InitializeConnections(graph);
    }
}
