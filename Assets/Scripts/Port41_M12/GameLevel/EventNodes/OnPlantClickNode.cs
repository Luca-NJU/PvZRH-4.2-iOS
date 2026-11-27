using System;

namespace GameLevel.EventNodes
{
    public class OnPlantClickNode : EventNodeBase
    {
        public OnPlantClickNode() { }

        public string trigger_PortName;
        public string plant_PortName;

        private Plant clickedPlant;

        private string TriggerPort => string.IsNullOrEmpty(trigger_PortName) ? "完成" : trigger_PortName;
        private string EntityPort => string.IsNullOrEmpty(plant_PortName) ? "plant" : plant_PortName;

        public override PortDefinition[] GetInputPorts() => Array.Empty<PortDefinition>();

        public override PortDefinition[] GetOutputPorts() => new[]
        {
            OutputPort(TriggerPort, PortType.Trigger),
            OutputPort(EntityPort, PortType.Plant)
        };

        public override void Execute()
        {
            if (clickedPlant != null) TriggerConnectedNodes(TriggerPort);
        }

        public override T GetPortValue<T>(string portName, T defaultValue)
        {
            return (portName == EntityPort || portName == "植物") && clickedPlant != null
                ? ConvertValue(clickedPlant, defaultValue)
                : defaultValue;
        }

        public void SetPlant(Plant plant) => clickedPlant = plant;
    }
}
