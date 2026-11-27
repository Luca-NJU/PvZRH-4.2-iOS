using System.Collections.Generic;
using System;
using UnityEngine;

namespace GameLevel.EventNodes
{
    [Serializable]
    public class BranchNode : EventNodeBase
    {
    private EventNodeBase conditionSource;
    private string conditionPort;
    private List<EventNodeBase> thenTargets = new List<EventNodeBase>();
    private List<EventNodeBase> elseTargets = new List<EventNodeBase>();

        public string trigger_PortName = "trigger";
        public string condition_PortName = "condition";
        public string then_PortName = "then";
        public string else_PortName = "else";
        public override void Execute() =>
            TriggerConnectedNodes(ReadInput(condition_PortName, false) ? then_PortName : else_PortName);
        public override PortDefinition[] GetInputPorts() =>
            new[] { InputPort(trigger_PortName), InputPort(condition_PortName, PortType.Bool) };
        public override PortDefinition[] GetOutputPorts() =>
            new[] { OutputPort(then_PortName), OutputPort(else_PortName) };
    
        public override void InitializeConnections(EventNodeGraph graph)
        {
            base.InitializeConnections(graph);
            if (graph == null) return;
            var cond = graph.GetSourceNodes(nodeId, condition_PortName);
            conditionSource = cond.Count > 0 ? cond[0].sourceNode : null;
            conditionPort = cond.Count > 0 ? cond[0].sourcePortName : null;
            thenTargets = graph.GetConnectedNodes(nodeId, then_PortName);
            elseTargets = graph.GetConnectedNodes(nodeId, else_PortName);
        }
}
}
