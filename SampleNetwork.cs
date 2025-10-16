using Extention30;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public enum DataType
{
    String,
    Int32,
    Double,
    DateTimeOffset,
    Boolean
}

public class SampleNetwork
{
    private static Random rnd = new Random();

    private static List<Fitting> GenerateFittings(int count)
    {
        List<Fitting> list = new List<Fitting>();
        var statuses = Enum.GetValues(typeof(ComponentStatus)).Cast<ComponentStatus>().ToList();
        for (int i = 1; i <= count; i++)
        {
            var fitting = new Fitting
            {
                Id = $"F{i:D6}",
                InstallationDate = RandomDate(),
                Status = statuses[rnd.Next(statuses.Count)].ToString(),
                CreatedDate = RandomDate(),
                ModifiedDate = RandomDate()
            };
            list.Add(fitting);
        }
        return list;
    }

    private static List<NonPipeComponent> GenerateNonPipeComponents(int count)
    {
        List<NonPipeComponent> list = new List<NonPipeComponent>();
        var statuses = Enum.GetValues(typeof(ComponentStatus)).Cast<ComponentStatus>().ToList();
        var nonPipeTypes = Enum.GetValues(typeof(NonPipeType)).Cast<NonPipeType>().ToList();
        for (int i = 1; i <= count; i++)
        {
            var component = new NonPipeComponent
            {
                Id = $"NP{i:D6}",
                InstallationDate = RandomDate(),
                Status = statuses[rnd.Next(statuses.Count)].ToString(),
                CreatedDate = RandomDate(),
                ModifiedDate = RandomDate(),
                NonPipeType = nonPipeTypes[rnd.Next(nonPipeTypes.Count)]
            };
            list.Add(component);
        }
        return list;
    }

    private static List<AggregatedConsumptionPoint> GenerateAggregatedConsumptionPoints(int count)
    {
        List<AggregatedConsumptionPoint> list = new List<AggregatedConsumptionPoint>();
        var consumerTypes = Enum.GetValues(typeof(ConsumerType)).Cast<ConsumerType>().ToList();
        var statuses = Enum.GetValues(typeof(ComponentStatus)).Cast<ComponentStatus>().ToList();
        for (int i = 1; i <= count; i++)
        {
            var point = new AggregatedConsumptionPoint
            {
                Id = $"CP{i:D6}",
                Name = $"ConsumerPoint_{i}",
                InstallationDate = RandomDate(),
                Status = statuses[rnd.Next(statuses.Count)].ToString(),
                CreatedDate = RandomDate(),
                ModifiedDate = RandomDate(),
                ConsumerType = consumerTypes[rnd.Next(consumerTypes.Count)],
                ConsumerSubType = new[] { "Single", "Multi" }[rnd.Next(2)],
                ConsumerCount = rnd.Next(1, 50),
                TotalDemand = Math.Round(rnd.NextDouble() * 500 + 100, 2),
                PeakDemand = Math.Round(rnd.NextDouble() * 700 + 150, 2),
                AvgDailyConsumption = Math.Round(rnd.NextDouble() * 300 + 50, 2),
                DiversityFactor = Math.Round(rnd.NextDouble() * 0.5 + 0.5, 2),
                SimultaneityFactor = Math.Round(rnd.NextDouble() * 0.8 + 0.2, 2),
                EffectiveDemand = Math.Round(rnd.NextDouble() * 400 + 80, 2),
                Priority = rnd.Next(1, 5),
                RepresentativeX = Math.Round(rnd.NextDouble() * 0.1 + 34.9, 4),
                RepresentativeY = Math.Round(rnd.NextDouble() * 0.1 + 46.8, 4),
                CentroidX = Math.Round(rnd.NextDouble() * 0.1 + 34.9, 4),
                CentroidY = Math.Round(rnd.NextDouble() * 0.1 + 46.8, 4),
                Radius = Math.Round(rnd.NextDouble() * 5 + 1, 2),
                Connected_Customer_ID = $"C{rnd.Next(1, 60000):D6}",
                Geometry = $"POINT({Math.Round(rnd.NextDouble() * 0.1 + 34.9, 4)} {Math.Round(rnd.NextDouble() * 0.1 + 46.8, 4)})",
                Consumption_Rate = Math.Round(rnd.NextDouble() * 200 + 50, 2),
                Consumption_Pressure = Math.Round(rnd.NextDouble() * 5 + 1, 2),
                ConsumptionPoint_Status = statuses[rnd.Next(statuses.Count)].ToString()
            };
            list.Add(point);
        }
        return list;
    }

    private static List<FeedingPoint> GenerateFeedingPoints(int count)
    {
        List<FeedingPoint> list = new List<FeedingPoint>();
        var statuses = Enum.GetValues(typeof(ComponentStatus)).Cast<ComponentStatus>().ToList();
        for (int i = 1; i <= count; i++)
        {
            var point = new FeedingPoint
            {
                Id = $"FP{i:D6}",
                InstallationDate = RandomDate(),
                Status = statuses[rnd.Next(statuses.Count)].ToString(),
                CreatedDate = RandomDate(),
                ModifiedDate = RandomDate(),
                Code = $"FP_CODE_{i}",
                Description = $"Feeding Point {i} for Kamyaran Gas Network",
                Capacity = Math.Round(rnd.NextDouble() * 5000 + 1000, 2),
                Pressure = Math.Round(rnd.NextDouble() * 20 + 5, 2),
                SourceType = new[] { "GasWell", "Pipeline" }[rnd.Next(2)],
                LocationX = Math.Round(rnd.NextDouble() * 0.1 + 34.9, 4),
                LocationY = Math.Round(rnd.NextDouble() * 0.1 + 46.8, 4),
                Operator = "شرکت گاز کردستان"
            };
            list.Add(point);
        }
        return list;
    }

    private static List<Node> GenerateNodes(int feedPoints, int consumptionPoints, int fittings, int nonPipeComponents)
    {
        List<Node> list = new List<Node>();
        var nonPipeTypes = Enum.GetValues(typeof(NonPipeType)).Cast<NonPipeType>().ToList();
        var statuses = Enum.GetValues(typeof(ComponentStatus)).Cast<ComponentStatus>().ToList();

        int nodeId = 1;

        for (int i = 0; i < feedPoints; i++)
        {
            var node = new Node
            {
                Id = $"N{nodeId:D6}",
                NodeType = NodeType.Source,
                NonPipeType = NonPipeType.RegulationStation,
                Elevation = Math.Round(rnd.NextDouble() * 1500, 2),
                Priority = rnd.Next(1, 5),
                Location = $"{Math.Round(rnd.NextDouble() * 0.1 + 34.9, 4)} {Math.Round(rnd.NextDouble() * 0.1 + 46.8, 4)}",
                Status = statuses[rnd.Next(statuses.Count)].ToString(),
                CreatedDate = RandomDate(),
                ModifiedDate = RandomDate(),
                InstallationDate = RandomDate()
            };
            list.Add(node);
            nodeId++;
        }

        for (int i = 0; i < consumptionPoints; i++)
        {
            var node = new Node
            {
                Id = $"N{nodeId:D6}",
                NodeType = NodeType.Consumer,
                NonPipeType = NonPipeType.Meter,
                Elevation = Math.Round(rnd.NextDouble() * 1500, 2),
                Priority = rnd.Next(1, 5),
                Location = $"{Math.Round(rnd.NextDouble() * 0.1 + 34.9, 4)} {Math.Round(rnd.NextDouble() * 0.1 + 46.8, 4)}",
                Status = statuses[rnd.Next(statuses.Count)].ToString(),
                CreatedDate = RandomDate(),
                ModifiedDate = RandomDate(),
                InstallationDate = RandomDate()
            };
            list.Add(node);
            nodeId++;
        }

        for (int i = 0; i < fittings; i++)
        {
            var node = new Node
            {
                Id = $"N{nodeId:D6}",
                NodeType = NodeType.Junction,
                NonPipeType = default(NonPipeType),
                Elevation = Math.Round(rnd.NextDouble() * 1500, 2),
                Priority = rnd.Next(1, 5),
                Location = $"{Math.Round(rnd.NextDouble() * 0.1 + 34.9, 4)} {Math.Round(rnd.NextDouble() * 0.1 + 46.8, 4)}",
                Status = statuses[rnd.Next(statuses.Count)].ToString(),
                CreatedDate = RandomDate(),
                ModifiedDate = RandomDate(),
                InstallationDate = RandomDate()
            };
            list.Add(node);
            nodeId++;
        }

        for (int i = 0; i < nonPipeComponents; i++)
        {
            var node = new Node
            {
                Id = $"N{nodeId:D6}",
                NodeType = NodeType.NonPipe,
                NonPipeType = nonPipeTypes[rnd.Next(nonPipeTypes.Count)],
                Elevation = Math.Round(rnd.NextDouble() * 1500, 2),
                Priority = rnd.Next(1, 5),
                Location = $"{Math.Round(rnd.NextDouble() * 0.1 + 34.9, 4)} {Math.Round(rnd.NextDouble() * 0.1 + 46.8, 4)}",
                Status = statuses[rnd.Next(statuses.Count)].ToString(),
                CreatedDate = RandomDate(),
                ModifiedDate = RandomDate(),
                InstallationDate = RandomDate()
            };
            list.Add(node);
            nodeId++;
        }

        return list;
    }

    private static void AssignNodeIds(List<Node> nodes, List<FeedingPoint> feedingPoints, List<AggregatedConsumptionPoint> consumptionPoints, List<Fitting> fittings, List<NonPipeComponent> nonPipeComponents)
    {
        int index = 0;

        for (int i = 0; i < feedingPoints.Count; i++)
        {
            feedingPoints[i].NodeId = nodes[index].Id;
            index++;
        }

        for (int i = 0; i < consumptionPoints.Count; i++)
        {
            consumptionPoints[i].NodeId = nodes[index].Id;
            index++;
        }

        for (int i = 0; i < fittings.Count; i++)
        {
            fittings[i].NodeId = nodes[index].Id;
            index++;
        }

        for (int i = 0; i < nonPipeComponents.Count; i++)
        {
            nonPipeComponents[i].NodeId = nodes[index].Id;
            index++;
        }
    }

    private static readonly double[] standardDiameters = { 50, 63, 75, 90, 110, 125, 160, 200, 225, 250, 315, 355, 400, 450, 500 };

    private static List<Pipe> GeneratePipes(int count, List<Node> nodes, List<AggregatedConsumptionPoint> consumptionPoints)
    {
        List<Pipe> list = new List<Pipe>();
        var statuses = Enum.GetValues(typeof(ComponentStatus)).Cast<ComponentStatus>().ToList();
        var materials = new List<string> { "PVC", "فولاد", "چدن", "پلی اتیلن" };

        var nodeIds = nodes.Select(n => n.Id).ToList();
        var sourceNodes = nodes.Where(n => n.NodeType == NodeType.Source).Select(n => n.Id).ToList();
        var consumerNodes = nodes.Where(n => n.NodeType == NodeType.Consumer).Select(n => n.Id).ToList();
        var junctionNodes = nodes.Where(n => n.NodeType == NodeType.Junction || n.NodeType == NodeType.NonPipe).Select(n => n.Id).ToList();

        // Assign demands to consumer nodes
        Dictionary<string, double> demandDict = new Dictionary<string, double>();
        var consumerNodesCopy = consumerNodes.ToList();
        foreach (var cp in consumptionPoints)
        {
            if (consumerNodesCopy.Count == 0) consumerNodesCopy = consumerNodes.ToList();
            string consumerNode = consumerNodesCopy[rnd.Next(consumerNodesCopy.Count)];
            demandDict[consumerNode] = demandDict.GetValueOrDefault(consumerNode, 0) + cp.EffectiveDemand;
            consumerNodesCopy.Remove(consumerNode);
        }

        // Build tree structure (directed edges from source to consumers)
        List<(string Start, string End)> treeEdges = new List<(string, string)>();
        HashSet<string> visited = new HashSet<string>();
        Queue<string> queue = new Queue<string>();

        foreach (var source in sourceNodes)
        {
            if (visited.Contains(source)) continue;
            visited.Add(source);
            queue.Enqueue(source);

            while (queue.Count > 0)
            {
                string current = queue.Dequeue();
                int childrenCount = rnd.Next(1, 4);
                var availableNodes = junctionNodes.Concat(consumerNodes)
                    .Where(n => !visited.Contains(n))
                    .OrderBy(_ => rnd.Next())
                    .Take(childrenCount)
                    .ToList();

                foreach (var child in availableNodes)
                {
                    treeEdges.Add((current, child));
                    visited.Add(child);
                    queue.Enqueue(child);
                    if (junctionNodes.Contains(child)) junctionNodes.Remove(child);
                    if (consumerNodes.Contains(child)) consumerNodes.Remove(child);
                }
            }
        }

        // Add loops
        int treePipeCount = treeEdges.Count;
        int loopCount = (int)(treePipeCount * (rnd.NextDouble() * 0.03 + 0.02));
        for (int i = 0; i < loopCount; i++)
        {
            string node1 = nodeIds[rnd.Next(nodeIds.Count)];
            string node2 = nodeIds[rnd.Next(nodeIds.Count)];
            if (node1 != node2 && !treeEdges.Any(e => (e.Start == node1 && e.End == node2) || (e.Start == node2 && e.End == node1)))
            {
                treeEdges.Add((node1, node2));
            }
        }

        // Calculate flows using iterative approach (not recursive)
        Dictionary<(string, string), double> pipeFlows = CalculatePipeFlows(treeEdges, sourceNodes, demandDict);

        // Generate pipes
        int pipeId = 1;
        foreach (var (start, end) in treeEdges)
        {
            if (start == end) continue;

            var pipe = new Pipe
            {
                Id = $"P{pipeId:D6}",
                StartNodeId = start,
                EndNodeId = end,
                InstallationDate = RandomDate(),
                Status = statuses[rnd.Next(statuses.Count)].ToString(),
                CreatedDate = RandomDate(),
                ModifiedDate = RandomDate(),
                Length = Math.Round(rnd.NextDouble() * 500 + 50, 2),
                Roughness = Math.Round(rnd.NextDouble() * 0.15 + 0.01, 4),
                DesignPressure = Math.Round(rnd.NextDouble() * 20 + 5, 2),
                MaxPressure = Math.Round(rnd.NextDouble() * 20 + 10, 2),
                Temperature = Math.Round(rnd.NextDouble() * 10 + 10, 2)
            };

            var sortedKey = string.Compare(start, end) <= 0 ? (start, end) : (end, start);
            double flow = pipeFlows.GetValueOrDefault(sortedKey, rnd.NextDouble() * 3000 + 500);

            int diaIndex;
            string material;
            if (flow < 1000)
            {
                diaIndex = rnd.Next(0, 5);
                material = "PVC";
            }
            else if (flow < 2000)
            {
                diaIndex = rnd.Next(5, 8);
                material = materials[rnd.Next(2, materials.Count)];
            }
            else
            {
                diaIndex = rnd.Next(8, standardDiameters.Length);
                material = "فولاد";
            }
            pipe.Diameter = standardDiameters[diaIndex];
            pipe.Material = material;
            pipe.Capacity = Math.Round(flow * 1.1, 2);

            list.Add(pipe);
            pipeId++;
        }

        // Add more pipes if needed
        while (list.Count < count)
        {
            string start = nodeIds[rnd.Next(nodeIds.Count)];
            string end = nodeIds[rnd.Next(nodeIds.Count)];
            if (start != end && !list.Any(p => (p.StartNodeId == start && p.EndNodeId == end) || (p.StartNodeId == end && p.EndNodeId == start)))
            {
                var pipe = new Pipe
                {
                    Id = $"P{pipeId:D6}",
                    StartNodeId = start,
                    EndNodeId = end,
                    InstallationDate = RandomDate(),
                    Status = statuses[rnd.Next(statuses.Count)].ToString(),
                    CreatedDate = RandomDate(),
                    ModifiedDate = RandomDate(),
                    Diameter = standardDiameters[rnd.Next(standardDiameters.Length)],
                    Length = Math.Round(rnd.NextDouble() * 500 + 50, 2),
                    Roughness = Math.Round(rnd.NextDouble() * 0.15 + 0.01, 4),
                    Material = materials[rnd.Next(materials.Count)],
                    DesignPressure = Math.Round(rnd.NextDouble() * 20 + 5, 2),
                    MaxPressure = Math.Round(rnd.NextDouble() * 20 + 10, 2),
                    Capacity = Math.Round(rnd.NextDouble() * 3000 + 500, 2),
                    Temperature = Math.Round(rnd.NextDouble() * 10 + 10, 2)
                };
                list.Add(pipe);
                pipeId++;
            }
        }

        return list;
    }

    // روش تکراری (غیر بازگشتی) برای محاسبه جریان
    private static Dictionary<(string, string), double> CalculatePipeFlows(
        List<(string Start, string End)> edges,
        List<string> sourceNodes,
        Dictionary<string, double> demandDict)
    {
        Dictionary<(string, string), double> pipeFlows = new Dictionary<(string, string), double>();

        // ساخت گراف جهت‌دار
        Dictionary<string, List<string>> directedGraph = new Dictionary<string, List<string>>();
        Dictionary<string, List<string>> reverseGraph = new Dictionary<string, List<string>>();

        foreach (var (start, end) in edges)
        {
            if (!directedGraph.ContainsKey(start)) directedGraph[start] = new List<string>();
            if (!reverseGraph.ContainsKey(end)) reverseGraph[end] = new List<string>();

            directedGraph[start].Add(end);
            reverseGraph[end].Add(start);
        }

        // محاسبه جریان برای هر گره با استفاده از BFS معکوس
        Dictionary<string, double> nodeFlow = new Dictionary<string, double>();

        // ابتدا تمام گره‌ها را با تقاضای آنها مقداردهی می‌کنیم
        foreach (var node in directedGraph.Keys.Concat(reverseGraph.Keys).Distinct())
        {
            nodeFlow[node] = demandDict.GetValueOrDefault(node, 0);
        }

        // محاسبه جریان از برگ‌ها به سمت ریشه
        HashSet<string> processed = new HashSet<string>();
        Queue<string> queue = new Queue<string>();

        // شروع از گره‌های برگ (گره‌هایی که فرزند ندارند)
        foreach (var node in nodeFlow.Keys)
        {
            if (!directedGraph.ContainsKey(node) || directedGraph[node].Count == 0)
            {
                queue.Enqueue(node);
            }
        }

        while (queue.Count > 0)
        {
            string current = queue.Dequeue();
            if (processed.Contains(current)) continue;
            processed.Add(current);

            // محاسبه جریان کل این گره
            double totalFlow = nodeFlow.GetValueOrDefault(current, 0);

            // اگر این گره والد دارد، جریان را به والدین منتقل کن
            if (reverseGraph.ContainsKey(current))
            {
                foreach (var parent in reverseGraph[current])
                {
                    var sortedKey = string.Compare(current, parent) <= 0 ? (current, parent) : (parent, current);
                    pipeFlows[sortedKey] = totalFlow;

                    nodeFlow[parent] = nodeFlow.GetValueOrDefault(parent, 0) + totalFlow;

                    // بررسی کنید آیا تمام فرزندان والد پردازش شده‌اند
                    if (directedGraph.ContainsKey(parent))
                    {
                        bool allChildrenProcessed = directedGraph[parent].All(child => processed.Contains(child));
                        if (allChildrenProcessed && !processed.Contains(parent))
                        {
                            queue.Enqueue(parent);
                        }
                    }
                }
            }
        }

        return pipeFlows;
    }

    private static DateTime RandomDate()
    {
        DateTime start = new DateTime(2000, 1, 1);
        int range = (DateTime.Today - start).Days;
        return start.AddDays(rnd.Next(range));
    }

    public static Dictionary<string, List<object>> GenerateSampleNetworkTables(int fittings, int pipes, int nonPipeComponents, int consumptionPoints, int feedPoints)
    {
        var feedingPoints = GenerateFeedingPoints(feedPoints);
        var consumptionPointsList = GenerateAggregatedConsumptionPoints(consumptionPoints);
        var fittingsList = GenerateFittings(fittings);
        var nonPipeList = GenerateNonPipeComponents(nonPipeComponents);

        int totalNodes = feedPoints + consumptionPoints + fittings + nonPipeComponents;
        var nodes = GenerateNodes(feedPoints, consumptionPoints, fittings, nonPipeComponents);

        AssignNodeIds(nodes, feedingPoints, consumptionPointsList, fittingsList, nonPipeList);

        var pipesList = GeneratePipes(pipes, nodes, consumptionPointsList);

        var tables = new Dictionary<string, List<object>>
        {
            { "فیتینگ‌ها", fittingsList.Cast<object>().ToList() },
            { "پایپ‌ها", pipesList.Cast<object>().ToList() },
            { "اجزای غیر لوله‌ای", nonPipeList.Cast<object>().ToList() },
            { "نقاط مصرف", consumptionPointsList.Cast<object>().ToList() },
            { "نقاط تغذیه", feedingPoints.Cast<object>().ToList() }
        };
        return tables;
    }
}