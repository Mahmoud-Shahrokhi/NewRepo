using System.Collections.Generic;
using System.Windows;

using System;
using System.IO;
using System.Text.Json;
using System.Linq;

namespace Extention30
{
    public abstract class BaseModel
    {
        public string Id { get; set; }
        public DateTime InstallationDate { get; set; }
        public string Status { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
    }

    public enum ComponentStatus
    {
        Active,
        Inactive,
        UnderRepair
    }

    public enum ConsumerType
    {
        Residential,
        Commercial,
        Industrial,
        Agricultural,
        Service
    }

    public enum NodeType
    {
        Junction,
        Consumer,
        Source,
        NonPipe
    }

    public enum NonPipeType
    {
        RegulationStation,
        Filter,
        Meter,
        PressureGauge,
        Flowmeter,
        SafetyValve,
        ReductionStation
    }

    public enum ValveStatus
    {
        Open,
        Closed,
        PartiallyOpen,
        Faulty
    }

    public enum ValveType
    {
        ShutOff,
        Safety,
        Regulation,
        Check,
        Relief,
        Ball,
        Gate
    }

    public class AggregatedConsumptionManager : BaseModel
    {
        public string Name { get; set; }
        public ConsumerType ConsumerType { get; set; }
        public string ConsumerSubType { get; set; }
        public int ConsumerCount { get; set; }
        public double TotalDemand { get; set; }
        public double PeakDemand { get; set; }
        public double AvgDailyConsumption { get; set; }
        public double DiversityFactor { get; set; }
        public double SimultaneityFactor { get; set; }
        public double EffectiveDemand { get; set; }
        public int Priority { get; set; }
        public double RepresentativeX { get; set; }
        public double RepresentativeY { get; set; }
        public double CentroidX { get; set; }
        public double CentroidY { get; set; }
        public double Radius { get; set; }
        public DateTime CalculationDate { get; set; }
        public string CalculationMethod { get; set; }
        public string NodeId { get; set; } // Added NodeId field
    }

    public class AggregatedConsumptionPoint : BaseModel
    {
        public string Name { get; set; }
        public ConsumerType ConsumerType { get; set; }
        public string ConsumerSubType { get; set; }
        public int ConsumerCount { get; set; }
        public double TotalDemand { get; set; }
        public double PeakDemand { get; set; }
        public double AvgDailyConsumption { get; set; }
        public double DiversityFactor { get; set; }
        public double SimultaneityFactor { get; set; }
        public double EffectiveDemand { get; set; }
        public int Priority { get; set; }
        public double RepresentativeX { get; set; }
        public double RepresentativeY { get; set; }
        public double CentroidX { get; set; }
        public double CentroidY { get; set; }
        public double Radius { get; set; }
        public string Connected_Customer_ID { get; set; }
        public string Geometry { get; set; }
        public double Consumption_Rate { get; set; }
        public double Consumption_Pressure { get; set; }
        public string ConsumptionPoint_Status { get; set; }
        public string NodeId { get; set; } // Added NodeId field
    }

    public class FeedingPoint : BaseModel
    {
        public string Code { get; set; }
        public string Description { get; set; }
        public double Capacity { get; set; }
        public double Pressure { get; set; }
        public string SourceType { get; set; }
        public double LocationX { get; set; }
        public double LocationY { get; set; }
        public string Operator { get; set; }
        public string NodeId { get; set; } // Added NodeId field
    }

    public class Fitting : BaseModel
    {
        public string NodeId { get; set; } // Added NodeId field
    }

    public class Pipe : BaseModel
    {
        public string StartNodeId { get; set; }
        public string EndNodeId { get; set; }
        public double Diameter { get; set; }
        public double Length { get; set; }
        public double Roughness { get; set; }
        public string Material { get; set; }
        public double DesignPressure { get; set; }
        public double MaxPressure { get; set; }
        public double Capacity { get; set; }
        public double Temperature { get; set; }
    }

    public class NonPipeComponent : BaseModel
    {
        public NonPipeType NonPipeType { get; set; }
        public string NodeId { get; set; } // Added NodeId field to fix the error
    }

    public class Node : BaseModel
    {
        public NodeType NodeType { get; set; }
        public NonPipeType NonPipeType { get; set; }
        public double Elevation { get; set; }
        public int Priority { get; set; }
        public string Location { get; set; }
    }

    public class NetworkMatrix
    {
        public List<Pipe> Pipes { get; set; } = [];
        public List<Node> Nodes { get; set; } = [];
        public static NetworkMatrix LoadFromFile(string filePath)
        {
            string json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<NetworkMatrix>(json);
        }

    }

    public class Valve : BaseModel
    {
        public ValveType ValveType { get; set; }
        public ValveStatus ValveStatus { get; set; }
        public string PipeId { get; set; }
    }

    public class Failure
    {
        public string Id { get; set; }
        public DateTime FailureDate { get; set; }
        public string Description { get; set; }
        public string ComponentId { get; set; }
        public string Status { get; set; }
        public DateTime RepairDate { get; set; }
    }

    public class LinePack
    {
        public string Id { get; set; }
        public double Volume { get; set; }
        public DateTime MeasurementDate { get; set; }
        public string PipeId { get; set; }
    }

    public class NetReliability
    {
        public string Id { get; set; }
        public double ReliabilityIndex { get; set; }
        public DateTime AnalysisDate { get; set; }
        public string ScenarioId { get; set; }
    }

    public class Pressure
    {
        public string Id { get; set; }
        public double Value { get; set; }
        public DateTime MeasurementDate { get; set; }
        public string NodeId { get; set; }
    }

    public class Resilience
    {
        public string Id { get; set; }
        public double ResilienceScore { get; set; }
        public DateTime AnalysisDate { get; set; }
        public int SubscriberCount { get; set; }
        public int AggregatePointCount { get; set; }
        public int FeedingPointCount { get; set; }
    }

    public class TechnicalEvaluation
    {
        public string Id { get; set; }
        public string Description { get; set; }
        public DateTime EvaluationDate { get; set; }
        public string PipeId { get; set; }
        public string NodeId { get; set; }
        public string ComponentId { get; set; }
        public string Status { get; set; }
    }

    public class Scenario : BaseModel
    {
        public string Scenario_Title { get; set; }
        public string Scenario_Description { get; set; }
        public string Network_Impact { get; set; }
        public double Occurrence_Probability { get; set; }
        public DateTime Analysis_Date { get; set; }
        public double Pressure_Impact { get; set; }
        public double LinePack_Impact { get; set; }
        public double Reliability_Impact { get; set; }
    }

    public class HydraulicResults
    {
        public double LinePack { get; set; }
        public Dictionary<string, double> NodePressures { get; set; } = [];
        public Dictionary<string, double> PipeFlows { get; set; } = [];
    }

    public class HydraulicCalculator
    {
        public static HydraulicResults PerformCalculations(NetworkMatrix _matrix)
        {
            return new HydraulicResults
            {
                LinePack = _matrix.Pipes.Sum(p => Math.PI * Math.Pow(p.Diameter / 2, 2) * p.Length * 0.75),
                NodePressures = _matrix.Nodes.ToDictionary(n => n.Id, n => 5.0 + (new Random().NextDouble() * 10)),
                PipeFlows = _matrix.Pipes.ToDictionary(p => p.Id, p => 100 + (new Random().NextDouble() * 500))
            };
        }
    }

    public static class ChartWindowManager
    {
        private static ChartsWindow _chartWindow;

        public static void ShowChartWindow(HydraulicResults results)
        {
            if (_chartWindow == null || !_chartWindow.IsLoaded)
            {
                // Create a new instance if it doesn't exist or has been closed
                _chartWindow = new ChartsWindow();
                if (results != null)
                {
                    _chartWindow.InitializeWithResults(results);
                }
                _chartWindow.Closed += (s, e) => _chartWindow = null; // Set to null on close
                _chartWindow.Show();
            }
            else
            {
                // Update data and activate the existing window
                if (results != null)
                {
                    _chartWindow.InitializeWithResults(results);
                }
                _chartWindow.Activate();
            }
        }

        public static void CloseChartWindow()
        {
            if (_chartWindow != null && _chartWindow.IsLoaded)
            {
                _chartWindow.Close();
                _chartWindow = null;
            }
        }
    }

    public partial class ChartsWindow : Window
    {
        public ChartsWindow()
        {
            InitializeComponent();
        }

        public void InitializeWithResults(HydraulicResults results)
        {
            if (results != null)
            {
                UpdateResults(results);
            }
        }

        public void UpdateResults(HydraulicResults results)
        {
            // Implement logic to update the window with new HydraulicResults
            // For example, update UI elements or internal data
        }
    }
}
