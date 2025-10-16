using ArcGIS.Core.Data;
using ArcGIS.Desktop.Framework.Threading.Tasks;
using ArcGIS.Desktop.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Extention30
{
    public class LayerCounts
    {
        public int TotalCount { get; set; }
        public int TotalSelectedCount { get; set; }
    }

    public class MapLayersReader
    {
        public static async Task<string> GetActiveMapLayersInfoAsync()
        {
            return await QueuedTask.Run(async () =>
            {
                StringBuilder layersInfo = new();
                LayerCounts counts = new();

                try
                {
                    MapView mapView = MapView.Active;
                    if (mapView == null)
                        return "!هیچ نقشه‌ای فعال نیست";

                    System.Collections.ObjectModel.ReadOnlyObservableCollection<Layer> layers = mapView.Map.Layers;
                    if (!layers.Any())
                        return "!هیچ لایه‌ای در نقشه یافت نشد";

                    layersInfo.AppendLine("==================================================");
                    layersInfo.AppendLine("لایه‌های موجود در نقشه");
                    layersInfo.AppendLine("==================================================\n");

                    int layerCounter = 1;
                    foreach (Layer layer in layers)
                    {
                        string recordInfo = await GetLayerInfoString(layer, counts);
                        layersInfo.AppendLine($"{layerCounter}. {layer.Name} [{layer.GetType().Name}]{recordInfo}");

                        // نمایش فیچرهای انتخاب شده برای لایه اصلی
                        if (layer is FeatureLayer mainFeatureLayer)
                        {
                            await AppendSelectedFeaturesInfo(mainFeatureLayer, layersInfo, level: 1);
                        }

                        if (layer is ILayerContainer layerContainer)
                            await ProcessSublayersAsync(layerContainer, layersInfo, counts, level: 1);

                        layersInfo.AppendLine();
                        layerCounter++;
                    }

                    layersInfo.AppendLine("==================================================");
                    layersInfo.AppendLine($"تعداد کل فیچرها: {counts.TotalCount}");
                    layersInfo.AppendLine($"تعداد کل فیچرهای انتخاب شده: {counts.TotalSelectedCount}");

                    return layersInfo.ToString();
                }
                catch (Exception ex)
                {
                    return $"!خطا در دریافت اطلاعات لایه‌ها:\n{ex.Message}";
                }
            });
        }

        private static async Task ProcessSublayersAsync(ILayerContainer container, StringBuilder sb, LayerCounts counts, int level)
        {
            System.Collections.ObjectModel.ReadOnlyObservableCollection<Layer> sublayers = container.Layers;
            if (sublayers == null || sublayers.Count == 0)
                return;

            foreach (Layer sublayer in sublayers)
            {
                string indent = new string('\t', level);
                string recordInfo = await GetLayerInfoString(sublayer, counts);
                sb.AppendLine($"{indent}└─ {sublayer.Name} [{sublayer.GetType().Name}]{recordInfo}");

                // نمایش فیچرهای انتخاب شده برای زیرلایه
                if (sublayer is FeatureLayer subFeatureLayer)
                {
                    await AppendSelectedFeaturesInfo(subFeatureLayer, sb, level + 1);
                }

                if (sublayer is ILayerContainer subContainer)
                    await ProcessSublayersAsync(subContainer, sb, counts, level + 1);
            }
        }

        private static async Task<string> GetLayerInfoString(Layer layer, LayerCounts counts)
        {
            if (layer is FeatureLayer featureLayer)
            {
                return await QueuedTask.Run(() =>
                {
                    using (Table table = featureLayer.GetTable())
                    {
                        long count = table.GetCount();
                        long selectedCount = featureLayer.GetSelection().GetCount();

                        // Update totals
                        counts.TotalCount += (int)count;
                        counts.TotalSelectedCount += (int)selectedCount;

                        return $" (کل: {count} | انتخاب شده: {selectedCount})";
                    }
                });
            }
            return "";
        }

        private static async Task AppendSelectedFeaturesInfo(FeatureLayer featureLayer, StringBuilder sb, int level)
        {
            var selectedFeaturesInfo = await QueuedTask.Run(() =>
            {
                Selection selection = featureLayer.GetSelection();
                if (selection.GetCount() == 0)
                    return null;

                var featuresList = new List<string>();
                int counter = 1; // شماره گذاری از 1 شروع می‌شود
                int maxFeaturesToShow = 10;

                using var cursor = selection.Search();
                while (cursor.MoveNext() && counter <= maxFeaturesToShow)
                {
                    using var feature = cursor.Current;
                    long oid = feature.GetObjectID();
                    StringBuilder attributes = new();

                    foreach (Field field in feature.GetFields())
                    {
                        attributes.Append($"{field.Name}: {feature[field.Name]}, ");
                    }

                    featuresList.Add($"فیچر شماره {counter} ==> OID: {oid} - {attributes.ToString().TrimEnd(',', ' ')}");
                    counter++;
                }

                return new { Features = featuresList, TotalSelected = selection.GetCount() };
            });

            if (selectedFeaturesInfo == null || !selectedFeaturesInfo.Features.Any())
                return;

            string indent = new string('\t', level);
            sb.AppendLine($"{indent}   فهرست فیچرهای انتخاب شده:");

            foreach (string featureInfo in selectedFeaturesInfo.Features)
            {
                sb.AppendLine($"{indent}   - {featureInfo}");
            }

            if (selectedFeaturesInfo.TotalSelected > selectedFeaturesInfo.Features.Count)
            {
                sb.AppendLine($"{indent}   + {selectedFeaturesInfo.TotalSelected - selectedFeaturesInfo.Features.Count} فیچر دیگر انتخاب شده است...");
            }
        }
    }
}