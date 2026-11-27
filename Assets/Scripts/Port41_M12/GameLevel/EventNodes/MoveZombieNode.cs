using System;

namespace GameLevel.EventNodes
{
    public class MoveZombieNode : EventNodeBase
    {
        public MoveZombieNode() { }

        public string trigger_PortName;
        public string zombie_PortName;
        public string column_PortName;
        public string row_PortName;
        public string onMoved_PortName;
        public string movedZombie_PortName;

        private const string FractionalColumnPort = "目标列（小数）";
        private Zombie movedZombie;

        private string TriggerPort => string.IsNullOrEmpty(trigger_PortName) ? "trigger" : trigger_PortName;
        private string ZombiePort => string.IsNullOrEmpty(zombie_PortName) ? "zombie" : zombie_PortName;
        private string ColumnPort => string.IsNullOrEmpty(column_PortName) ? "column" : column_PortName;
        private string RowPort => string.IsNullOrEmpty(row_PortName) ? "row" : row_PortName;
        private string MovedPort => string.IsNullOrEmpty(onMoved_PortName) ? "onMoved" : onMoved_PortName;
        private string ZombieOutput => string.IsNullOrEmpty(movedZombie_PortName) ? "movedZombie" : movedZombie_PortName;

        public override PortDefinition[] GetInputPorts() => new[]
        {
            InputPort(TriggerPort, PortType.Trigger),
            InputPort(ZombiePort, PortType.Zombie),
            InputPort(ColumnPort, PortType.Int),
            InputPort(RowPort, PortType.Int),
            InputPort(FractionalColumnPort, PortType.Float)
        };

        public override PortDefinition[] GetOutputPorts() => new[]
        {
            OutputPort(MovedPort, PortType.Trigger),
            OutputPort(ZombieOutput, PortType.Zombie)
        };

        public override void Execute()
        {
            movedZombie = null;
            var zombie = ReadInput<Zombie>(ZombiePort, null);
            var board = Runtime?.GetEntity<Board>("board") ?? Board.Instance;
            var mouse = Mouse.Instance;
            if (zombie == null || board == null || board != Board.Instance || zombie.board != board || mouse == null) return;

            int column = ReadInput(ColumnPort, zombie.Column);
            int row = ReadInput(RowPort, zombie.theZombieRow);
            if (row < 0 || row >= board.roadNum) return;
            float fractionalColumn = ReadInput(FractionalColumnPort, (float)column);
            if (!mouse.MoveZombie(zombie, EventCombatOperations.ColumnX(fractionalColumn, column), row, true)) return;
            movedZombie = zombie;
            TriggerConnectedNodes(MovedPort);
        }

        public override T GetPortValue<T>(string portName, T defaultValue) =>
            portName == ZombieOutput && movedZombie != null ? ConvertValue(movedZombie, defaultValue) : defaultValue;

        public override void InitializeConnections(EventNodeGraph graph) => base.InitializeConnections(graph);
    }
}
