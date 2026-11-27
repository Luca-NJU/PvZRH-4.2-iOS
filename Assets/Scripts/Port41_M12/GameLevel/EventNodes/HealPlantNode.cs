using System;
using UnityEngine;

namespace GameLevel.EventNodes
{
    public class HealPlantNode : EventNodeBase
    {
        public HealPlantNode() { }

        public string trigger_PortName;
        public string plant_PortName;
        public string healAmount_PortName;
        public string onHealed_PortName;

        private string TriggerPort => string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName;
        private string PlantPort => string.IsNullOrEmpty(plant_PortName) ? "plant" : plant_PortName;
        private string AmountPort => string.IsNullOrEmpty(healAmount_PortName) ? "healAmount" : healAmount_PortName;
        private string HealedPort => string.IsNullOrEmpty(onHealed_PortName) ? "onHealed" : onHealed_PortName;

        public override PortDefinition[] GetInputPorts() => new[]
        {
            InputPort(TriggerPort, PortType.Trigger),
            InputPort(PlantPort, PortType.Plant),
            InputPort(AmountPort, PortType.Float)
        };

        public override PortDefinition[] GetOutputPorts() => new[]
        {
            OutputPort(HealedPort, PortType.Trigger)
        };

        public override void Execute()
        {
            Plant plant = ReadInput<Plant>(PlantPort, null);
            if (plant == null)
            {
                EventNodeDebug.LogWarning($"[HealPlantNode] 植物对象为空，无法回血，节点ID: {nodeId}");
                return;
            }

            float amount = ReadInput(AmountPort, 0f);
            if (float.IsNaN(amount) || float.IsInfinity(amount)) return;
            plant.Recover(Mathf.RoundToInt(amount));
            TriggerConnectedNodes(HealedPort);
        }

        public override void InitializeConnections(EventNodeGraph graph) => base.InitializeConnections(graph);
    }
}
