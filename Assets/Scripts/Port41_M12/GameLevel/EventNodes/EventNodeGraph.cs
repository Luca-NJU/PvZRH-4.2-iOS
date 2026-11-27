using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace GameLevel.EventNodes
{
    [Serializable]
    public class EventNodeGraph
    {
        [SerializeReference] public List<EventNodeBase> nodes = new List<EventNodeBase>();
        public List<NodeConnection> connections = new List<NodeConnection>();
        [SerializeReference] public List<VariableAsset> variables = new List<VariableAsset>();
        [SerializeReference] public List<NodeGroup> groups = new List<NodeGroup>();
        public int executionVersion;
        public string graphId = Guid.NewGuid().ToString("N");
        internal EventNodeRuntime runtime;

        private Dictionary<string, EventNodeBase> byId;
        private readonly Dictionary<(string, string), List<EventNodeBase>> outgoing =
            new Dictionary<(string, string), List<EventNodeBase>>();
        private readonly Dictionary<(string, string), List<SourcePortInfo>> incoming =
            new Dictionary<(string, string), List<SourcePortInfo>>();

        public EventNodeRuntime Runtime => runtime;

        public T AddNode<T>(Vector2 position)
        {
            if (!typeof(EventNodeBase).IsAssignableFrom(typeof(T)))
                throw new ArgumentException("The graph accepts EventNodeBase nodes.");
            var node = Activator.CreateInstance<T>();
            var entry = (EventNodeBase)(object)node;
            entry.position = position;
            entry.InitializeConnections(this);
            nodes.Add(entry);
            InvalidateConnections();
            return node;
        }

        public void Connect(string sourceNodeId, string sourcePort, string targetNodeId, string targetPort)
        {
            if (GetNodeById(sourceNodeId) == null || GetNodeById(targetNodeId) == null
                || string.IsNullOrWhiteSpace(sourcePort) || string.IsNullOrWhiteSpace(targetPort))
                throw new ArgumentException("Connection endpoints must exist and have a port.");
            if (connections.Any(edge => Matches(edge, sourceNodeId, sourcePort, targetNodeId, targetPort))) return;
            connections.Add(new NodeConnection(sourceNodeId, sourcePort, targetNodeId, targetPort));
            InvalidateConnections();
        }

        public void Disconnect(string sourceNodeId, string sourcePort, string targetNodeId, string targetPort)
        {
            if (connections.RemoveAll(edge => Matches(edge, sourceNodeId, sourcePort, targetNodeId, targetPort)) > 0)
                InvalidateConnections();
        }

        private static bool Matches(NodeConnection edge, string source, string from, string target, string to) =>
            edge != null && edge.sourceNodeId == source && edge.sourcePortName == from
            && edge.targetNodeId == target && edge.targetPortName == to;

        public void BuildCache()
        {
            ClearCache();
            byId = new Dictionary<string, EventNodeBase>(StringComparer.Ordinal);
            foreach (var node in nodes)
            {
                if (node == null) continue;
                if (string.IsNullOrEmpty(node.nodeId)) node.nodeId = Guid.NewGuid().ToString("N");
                if (byId.ContainsKey(node.nodeId))
                    throw new InvalidOperationException("Duplicate event node identifier: " + node.nodeId);
                byId.Add(node.nodeId, node);
            }
            foreach (var edge in connections)
            {
                if (edge == null || string.IsNullOrEmpty(edge.sourceNodeId) || string.IsNullOrEmpty(edge.targetNodeId)
                    || !byId.TryGetValue(edge.sourceNodeId, out var source) || !byId.TryGetValue(edge.targetNodeId, out var target)) continue;
                var outKey = (edge.sourceNodeId, edge.sourcePortName);
                var inKey = (edge.targetNodeId, edge.targetPortName);
                if (!outgoing.TryGetValue(outKey, out var targets)) outgoing.Add(outKey, targets = new List<EventNodeBase>());
                if (!incoming.TryGetValue(inKey, out var sources)) incoming.Add(inKey, sources = new List<SourcePortInfo>());
                targets.Add(target);
                sources.Add(new SourcePortInfo(source, edge.sourcePortName));
            }
        }

        public void ClearCache()
        {
            byId = null;
            outgoing.Clear();
            incoming.Clear();
        }

        public void InvalidateConnections()
        {
            executionVersion++;
            ClearCache();
        }

        public void PrepareConnections()
        {
            BuildCache();
            foreach (var node in nodes)
            {
                if (node == null) continue;
                node.InitializeConnections(this);
            }
            RebuildVariableReferences();
        }

        public EventNodeBase GetNodeById(string nodeId)
        {
            if (nodeId == null) return null;
            if (byId == null) BuildCache();
            return byId.TryGetValue(nodeId, out var node) ? node : null;
        }

        public List<EventNodeBase> GetConnectedNodes(string sourceNodeId, string portName)
        {
            if (byId == null) BuildCache();
            if (string.IsNullOrEmpty(sourceNodeId)) return new List<EventNodeBase>();
            if (outgoing.TryGetValue((sourceNodeId, portName ?? string.Empty), out var list))
                return list;
            return new List<EventNodeBase>();
        }

        public List<SourcePortInfo> GetSourceNodes(string targetNodeId, string targetPortName)
        {
            if (byId == null) BuildCache();
            if (string.IsNullOrEmpty(targetNodeId)) return new List<SourcePortInfo>();
            if (incoming.TryGetValue((targetNodeId, targetPortName ?? string.Empty), out var list))
                return list;
            return AddInputDefault(new List<SourcePortInfo>(), targetNodeId, targetPortName);
        }

        public static EventNodeGraph CreateCurrent() => new EventNodeGraph();
        public EventNodeGraph Copy() => JsonUtility.FromJson<EventNodeGraph>(JsonUtility.ToJson(this));
        public NodeGroup GetNodeGroup(string nodeId) => groups.Find(group => group != null && group.nodeIds.Contains(nodeId));

        public NodeGroup CreateGroup(List<string> nodeIds, string title = "新分组")
        {
            var group = new NodeGroup { groupId = Guid.NewGuid().ToString("N"), title = title };
            groups.Add(group);
            if (nodeIds != null)
                foreach (string id in nodeIds) AddNodeToGroup(id, group.groupId);
            return group;
        }

        public void AddNodeToGroup(string nodeId, string groupId)
        {
            var group = groups.Find(item => item != null && item.groupId == groupId);
            if (group == null || GetNodeById(nodeId) == null) return;
            RemoveNodeFromGroup(nodeId);
            group.nodeIds.Add(nodeId);
        }

        public void RemoveNodeFromGroup(string nodeId) => GetNodeGroup(nodeId)?.nodeIds.Remove(nodeId);
        public void RemoveGroup(string groupId) => groups.RemoveAll(group => group != null && group.groupId == groupId);
        public void RemoveNode(string nodeId)
        {
            RemoveNodeFromGroup(nodeId);
            nodes.RemoveAll(node => node != null && node.nodeId == nodeId);
            connections.RemoveAll(edge => edge != null && (edge.sourceNodeId == nodeId || edge.targetNodeId == nodeId));
            InvalidateConnections();
        }

        public void RebuildVariableReferences()
        {
            foreach (var node in nodes)
            {
                if (node != null && string.IsNullOrEmpty(node.nodeId))
                    node.nodeId = Guid.NewGuid().ToString("N");
            }
            foreach (var v in variables)
            {
                if (v != null && string.IsNullOrEmpty(v.variableId))
                    v.variableId = Guid.NewGuid().ToString("N");
            }
        }
    
        private List<SourcePortInfo> AddInputDefault(List<SourcePortInfo> sources, string nodeId, string portName)
        {
            sources ??= new List<SourcePortInfo>();
            var n = GetNodeById(nodeId);
            if (n != null && n.inputDefaults != null)
            {
                var def = n.inputDefaults.Find(x => x != null && x.portName == portName);
                if (def != null) sources.Add(new SourcePortInfo(new NodeInputDefault.InputSource { input = def }, portName));
            }
            return sources;
        }
}
}
