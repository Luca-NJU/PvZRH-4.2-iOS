using System;
using UnityEngine;

namespace GameLevel.EventNodes
{
    [Serializable]
    public class ChangeStageNode : EventNodeBase
    {
        public string stageName;
        public override void Execute()
        {
            Runtime?.ChangeStage(ReadInput("阶段名称", stageName));
            TriggerConnectedNodes("完成");
        }
        public override PortDefinition[] GetInputPorts() =>
            new[] { InputPort("触发"), InputPort("阶段名称", PortType.String) };
        public override PortDefinition[] GetOutputPorts() => new[] { OutputPort("完成") };
    }
}
