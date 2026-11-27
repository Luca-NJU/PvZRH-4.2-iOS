using System;

namespace GameLevel.EventNodes
{
    public class OnMouseClickNode : EventNodeBase
    {
        public OnMouseClickNode() { }

        public string trigger_PortName;
        public string row_PortName;
        public string column_PortName;
        public string item_PortName;
        public string isLeftButton_PortName;

        private MouseClickData clickData;

        private string TriggerPort => string.IsNullOrEmpty(trigger_PortName) ? "完成" : trigger_PortName;
        private string RowPort => string.IsNullOrEmpty(row_PortName) ? "row" : row_PortName;
        private string ColumnPort => string.IsNullOrEmpty(column_PortName) ? "column" : column_PortName;
        private string ItemPort => string.IsNullOrEmpty(item_PortName) ? "item" : item_PortName;
        private string IsLeftPort => string.IsNullOrEmpty(isLeftButton_PortName) ? "isLeftButton" : isLeftButton_PortName;

        public override PortDefinition[] GetInputPorts() => Array.Empty<PortDefinition>();

        public override PortDefinition[] GetOutputPorts() => new[]
        {
            OutputPort(TriggerPort, PortType.Trigger),
            OutputPort(RowPort, PortType.Int),
            OutputPort(ColumnPort, PortType.Int),
            OutputPort(ItemPort, PortType.GameObject),
            OutputPort(IsLeftPort, PortType.Bool)
        };

        public override void Execute()
        {
            if (clickData != null) TriggerConnectedNodes(TriggerPort);
        }

        public override T GetPortValue<T>(string portName, T defaultValue)
        {
            if (clickData == null) return defaultValue;
            if (portName == RowPort || portName == "行") return ConvertValue(clickData.row, defaultValue);
            if (portName == ColumnPort || portName == "列") return ConvertValue(clickData.column, defaultValue);
            if (portName == ItemPort || portName == "物品") return ConvertValue(clickData.itemOnMouse, defaultValue);
            if (portName == IsLeftPort || portName == "是否左键") return ConvertValue(clickData.isLeftButton, defaultValue);
            return defaultValue;
        }

        public void SetClickData(MouseClickData data) => clickData = data;
    }
}
