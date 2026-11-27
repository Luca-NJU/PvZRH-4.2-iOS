using System.Collections.Generic;
using System;
using UnityEngine;

namespace GameLevel.EventNodes
{
    [Serializable]
    public class CounterNode : EventNodeBase
    {
    private EventNodeBase resetSource;
    private string resetPort;
    private List<EventNodeBase> doneTargets = new List<EventNodeBase>();

        public string trigger_PortName = "trigger";
        public string shouldReset_PortName = "reset";
        public string count_PortName = "count";
        public string onCount_PortName = "done";
        public int startValue;
        private int currentCount;
        private bool initialized;

        public override void Execute()
        {
            if (ReadInput(shouldReset_PortName, false)) Reset();
            else
            {
                if (!initialized) Reset();
                if (currentCount < int.MaxValue) currentCount++;
            }
            TriggerConnectedNodes(onCount_PortName);
        }
        public void Reset() { initialized = true; currentCount = startValue; }
        public override void OnRuntimeStopped() => initialized = false;
        public override PortDefinition[] GetInputPorts() =>
            new[] { InputPort(trigger_PortName), InputPort(shouldReset_PortName, PortType.Bool) };
        public override PortDefinition[] GetOutputPorts() =>
            new[] { OutputPort(onCount_PortName), OutputPort(count_PortName, PortType.Int) };
        public override T GetPortValue<T>(string portName, T fallback) =>
            portName == count_PortName ? ConvertValue(initialized ? currentCount : startValue, fallback) : fallback;
    
        public override void InitializeConnections(EventNodeGraph graph)
        {
            base.InitializeConnections(graph);
            if (graph == null) return;
            doneTargets = graph.GetConnectedNodes(nodeId, onCount_PortName);
            var srcs = graph.GetSourceNodes(nodeId, shouldReset_PortName);
            resetSource = srcs.Count > 0 ? srcs[0].sourceNode : null;
            resetPort = srcs.Count > 0 ? srcs[0].sourcePortName : null;
        }
}
}
