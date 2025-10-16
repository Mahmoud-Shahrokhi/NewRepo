using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace Extention30
{
    public class GasHydraulicAnalysis
    {
        public struct PipeData
        {
            public int Id;
            public int StartNode;
            public int EndNode;
            public float Length;
            public float Diameter;
            public float Roughness;
            public byte PressureCategory;
        }

        public struct NodeData
        {
            public int Id;
            public float BasePressure;
            public bool IsSource;
        }

        private PipeData[] _pipes;
        private NodeData[] _nodes;
        private Dictionary<int, List<int>> _nodeConnections;
        private float[] _nodePressures;

        private const float LowPressureCoefficient = 0.0025f;
        private const float MediumPressureCoefficient = 0.0012f;
        private const float GasCompressibilityFactor = 0.85f;
        private const int MaxIterations = 100;
        private const float Tolerance = 0.01f;

        public GasHydraulicAnalysis(string pipeDataPath, string nodeDataPath)
        {
            LoadPipeData(pipeDataPath);
            LoadNodeData(nodeDataPath);
            BuildNetworkConnections();
            InitializePressures();
        }

        private void LoadPipeData(string filePath)
        {
            try
            {
                // Check if file exists before trying to load
                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException("Pipe data file not found", filePath);
                }

                using (MemoryMappedFile mmf = MemoryMappedFile.CreateFromFile(filePath, FileMode.Open))
                using (MemoryMappedViewAccessor accessor = mmf.CreateViewAccessor())
                {
                    int count = accessor.ReadInt32(0);
                    _pipes = new PipeData[count];
                    int offset = sizeof(int);

                    for (int i = 0; i < count; i++)
                    {
                        _pipes[i] = new PipeData
                        {
                            Id = accessor.ReadInt32(offset),
                            StartNode = accessor.ReadInt32(offset + 4),
                            EndNode = accessor.ReadInt32(offset + 8),
                            Length = accessor.ReadSingle(offset + 12),
                            Diameter = accessor.ReadSingle(offset + 16),
                            Roughness = accessor.ReadSingle(offset + 20),
                            PressureCategory = accessor.ReadByte(offset + 24)
                        };
                        offset += 25;
                    }
                }
            }
            catch (Exception ex)
            {
                // Fallback to sample data with better error handling
                MessageBox.Show($"Error loading pipe data: {ex.Message}\nUsing sample data.");
                _pipes = new PipeData[]
                {
                    new PipeData { Id = 1, StartNode = 101, EndNode = 102, Length = 100, Diameter = 150, Roughness = 0.1f, PressureCategory = 1 },
                    new PipeData { Id = 2, StartNode = 102, EndNode = 103, Length = 200, Diameter = 200, Roughness = 0.15f, PressureCategory = 1 },
                    new PipeData { Id = 3, StartNode = 103, EndNode = 104, Length = 150, Diameter = 250, Roughness = 0.2f, PressureCategory = 2 }
                };
            }
        }

        private void LoadNodeData(string filePath)
        {
            try
            {
                // Check if file exists before trying to load
                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException("Node data file not found", filePath);
                }

                using (MemoryMappedFile mmf = MemoryMappedFile.CreateFromFile(filePath, FileMode.Open))
                using (MemoryMappedViewAccessor accessor = mmf.CreateViewAccessor())
                {
                    int count = accessor.ReadInt32(0);
                    _nodes = new NodeData[count];
                    int offset = sizeof(int);

                    for (int i = 0; i < count; i++)
                    {
                        _nodes[i] = new NodeData
                        {
                            Id = accessor.ReadInt32(offset),
                            BasePressure = accessor.ReadSingle(offset + 4),
                            IsSource = accessor.ReadBoolean(offset + 8)
                        };
                        offset += 9;
                    }
                }
            }
            catch (Exception ex)
            {
                // Fallback to sample data with better error handling
                MessageBox.Show($"Error loading node data: {ex.Message}\nUsing sample data.");
                _nodes = new NodeData[]
                {
                    new NodeData { Id = 101, BasePressure = 25.0f, IsSource = true },
                    new NodeData { Id = 102, BasePressure = 0, IsSource = false },
                    new NodeData { Id = 103, BasePressure = 0, IsSource = false },
                    new NodeData { Id = 104, BasePressure = 0, IsSource = false }
                };
            }
        }

        public void BuildNetworkConnections()
        {
            _nodeConnections = new Dictionary<int, List<int>>();

            for (int i = 0; i < _pipes.Length; i++)
            {
                AddConnection(_pipes[i].StartNode, i);
                AddConnection(_pipes[i].EndNode, i);
            }
        }

        private void AddConnection(int nodeId, int pipeIndex)
        {
            if (!_nodeConnections.ContainsKey(nodeId))
                _nodeConnections[nodeId] = new List<int>();

            _nodeConnections[nodeId].Add(pipeIndex);
        }

        public void CalculateNetworkPressures()
        {
            for (int iter = 0; iter < MaxIterations; iter++)
            {
                float[] newPressures = new float[_nodes.Length];
                ConcurrentBag<float> residuals = new ConcurrentBag<float>();

                Parallel.For(0, _nodes.Length, i => {
                    if (_nodes[i].IsSource)
                    {
                        newPressures[i] = _nodes[i].BasePressure;
                        return;
                    }

                    float sum = 0f;
                    int count = 0;

                    if (_nodeConnections.TryGetValue(_nodes[i].Id, out List<int> connections))
                    {
                        foreach (int pipeIndex in connections)
                        {
                            PipeData pipe = _pipes[pipeIndex];
                            int neighborNodeId = (pipe.StartNode == _nodes[i].Id) ? pipe.EndNode : pipe.StartNode;
                            int neighborIndex = Array.FindIndex(_nodes, n => n.Id == neighborNodeId);
                            if (neighborIndex >= 0)
                            {
                                float flow = EstimateFlow(pipe, _nodePressures[neighborIndex], _nodePressures[i]);
                                float pressureDrop = CalculatePressureDrop(pipe, flow);
                                sum += _nodePressures[neighborIndex] - pressureDrop;
                                count++;
                            }
                        }
                    }

                    if (count > 0)
                    {
                        newPressures[i] = sum / count;
                        residuals.Add(Math.Abs(newPressures[i] - _nodePressures[i]));
                    }
                    else
                    {
                        newPressures[i] = _nodePressures[i];
                    }
                });

                Buffer.BlockCopy(newPressures, 0, _nodePressures, 0, newPressures.Length * sizeof(float));

                if (residuals.Count > 0 && residuals.Max() < Tolerance)
                    break;
            }
        }

        private float EstimateFlow(PipeData pipe, float upstreamPressure, float downstreamPressure)
        {
            float kFactor = (pipe.PressureCategory == 1)
                ? LowPressureCoefficient : MediumPressureCoefficient;

            float deltaP = Math.Abs(upstreamPressure - downstreamPressure);
            // Fixed parentheses error here
            return (float)Math.Sqrt(deltaP * Math.Pow(pipe.Diameter, 4.87)) / (kFactor * pipe.Length);
        }

        private float CalculatePressureDrop(PipeData pipe, float flow)
        {
            float kFactor = (pipe.PressureCategory == 1)
                ? LowPressureCoefficient : MediumPressureCoefficient;

            return kFactor * pipe.Length * (float)Math.Pow(flow, 1.85f)
                / (float)Math.Pow(pipe.Diameter, 4.87f);
        }

        public Dictionary<int, float> CalculateLinepack()
        {
            ConcurrentDictionary<int, float> results = new ConcurrentDictionary<int, float>();

            Parallel.ForEach(_pipes, pipe => {
                int startIndex = Array.FindIndex(_nodes, n => n.Id == pipe.StartNode);
                int endIndex = Array.FindIndex(_nodes, n => n.Id == pipe.EndNode);

                if (startIndex >= 0 && endIndex >= 0)
                {
                    float avgPressure = (_nodePressures[startIndex] + _nodePressures[endIndex]) / 2;
                    float volume = MathF.PI * MathF.Pow(pipe.Diameter / 1000, 2) / 4 * pipe.Length;
                    results[pipe.Id] = volume * avgPressure * GasCompressibilityFactor;
                }
            });

            return results.ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        }

        private void InitializePressures()
        {
            _nodePressures = new float[_nodes.Length];
            for (int i = 0; i < _nodes.Length; i++)
            {
                _nodePressures[i] = _nodes[i].IsSource
                    ? _nodes[i].BasePressure
                    : 10.0f;
            }
        }

        // Added getter methods to access private fields
        public Dictionary<int, List<int>> GetNodeConnections() => _nodeConnections;
        public PipeData[] GetPipes() => _pipes;
        public NodeData[] GetNodes() => _nodes;
        public float[] GetPressures() => _nodePressures;
    }

    public static class CsvExporter
    {
        private static readonly CultureInfo InvariantCulture = CultureInfo.InvariantCulture;

        public static void ExportConnectionsToCsv(
            Dictionary<int, List<int>> nodeConnections,
            GasHydraulicAnalysis.PipeData[] pipes,
            string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8, 65536))
            {
                writer.Write('\uFEFF'); // UTF-8 BOM
                writer.WriteLine("NodeID,ConnectionCount,ConnectedPipeIDs");

                foreach (KeyValuePair<int, List<int>> entry in nodeConnections)
                {
                    string pipeIds = string.Join(";",
                        entry.Value.Select(index => pipes[index].Id.ToString(InvariantCulture)));

                    writer.WriteLine($"{entry.Key},{entry.Value.Count},{pipeIds}");
                }
            }
        }

        public static void ExportPressuresToCsv(
            GasHydraulicAnalysis.NodeData[] nodes,
            float[] pressures,
            string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8, 65536))
            {
                writer.Write('\uFEFF');
                writer.WriteLine("NodeID,Pressure(bar),NodeType");

                for (int i = 0; i < nodes.Length; i++)
                {
                    string nodeType = nodes[i].IsSource ? "Source" : "Connection";
                    string pressure = pressures[i].ToString("0.00", InvariantCulture);

                    writer.WriteLine($"{nodes[i].Id},{pressure},{nodeType}");
                }
            }
        }

        public static void ExportLinepackToCsv(
            GasHydraulicAnalysis.PipeData[] pipes,
            Dictionary<int, float> linepackResults,
            string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8, 65536))
            {
                writer.Write('\uFEFF');
                writer.WriteLine("PipeID,GasVolume(m³),Length(m),Diameter(mm),PressureCategory");

                foreach (GasHydraulicAnalysis.PipeData pipe in pipes)
                {
                    if (linepackResults.TryGetValue(pipe.Id, out float volume))
                    {
                        string volStr = volume.ToString("0.00", InvariantCulture);
                        string lenStr = pipe.Length.ToString("0.00", InvariantCulture);
                        string diamStr = pipe.Diameter.ToString("0.00", InvariantCulture);
                        string category = pipe.PressureCategory == 1 ? "Low" : "Medium";

                        writer.WriteLine($"{pipe.Id},{volStr},{lenStr},{diamStr},{category}");
                    }
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            string outputDir = @"D:\KurdistanGas\Extention30\Output";
            Directory.CreateDirectory(outputDir);

            string pipeDataPath = @"D:\KurdistanGas\Extention30\Data\pipes.dat";
            string nodeDataPath = @"D:\KurdistanGas\Extention30\Data\nodes.dat";

            try
            {
                // Initialize analyzer
                GasHydraulicAnalysis analyzer = new GasHydraulicAnalysis(pipeDataPath, nodeDataPath);

                // Build network connections
                analyzer.BuildNetworkConnections();

                // Export connections
                string connPath = Path.Combine(outputDir, "network_connections.csv");
                CsvExporter.ExportConnectionsToCsv(
                    analyzer.GetNodeConnections(),
                    analyzer.GetPipes(),
                    connPath);

                Console.WriteLine($"Connections exported: {connPath}");

                // Calculate pressures
                analyzer.CalculateNetworkPressures();

                // Export pressures
                string pressurePath = Path.Combine(outputDir, "node_pressures.csv");
                CsvExporter.ExportPressuresToCsv(
                    analyzer.GetNodes(),
                    analyzer.GetPressures(),
                    pressurePath);

                Console.WriteLine($"Pressures exported: {pressurePath}");

                // Calculate and export linepack
                string linepackPath = Path.Combine(outputDir, "pipeline_linepack.csv");
                Dictionary<int, float> linepack = analyzer.CalculateLinepack();
                CsvExporter.ExportLinepackToCsv(
                    analyzer.GetPipes(),
                    linepack,
                    linepackPath);

                Console.WriteLine($"Linepack exported: {linepackPath}");

                Console.WriteLine("All operations completed successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            }
        }
    }
}