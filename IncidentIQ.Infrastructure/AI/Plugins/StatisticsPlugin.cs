using Microsoft.SemanticKernel;
using System.ComponentModel;

namespace IncidentIQ.Infrastructure.AI.Plugins
{
    public class StatisticsPlugin
    {
        [KernelFunction]
        [Description("Gets overall mishap statistics.")]
        public string GetStatistics()
        {
            return """
               Total Mishaps : 158
               Fatal Mishaps : 12
               Fatigue Related : 34
               High Risk Installations : Fort Hood, Fort Bragg
               """;
        }
    }
}
