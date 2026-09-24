using Microsoft.SemanticKernel;
using System.ComponentModel;

namespace IncidentIQ.Infrastructure.AI.Plugins
{
    public class SearchReportsPlugin
    {
        [KernelFunction]
        [Description("Searches all reports with the given keyword.")]

        public string SearchReports(string keyword)
        {
            return """
                    Report: Fort Hood Aviation Mishap - 2023

                    Contributing Factor:
                    Crew fatigue due to extended duty hours.

                    Corrective Actions:
                    - Mandatory crew rest periods
                    - Review of duty schedules
                    - Fatigue awareness training

                    Report: Fort Bragg Maintenance Mishap - 2022

                    Contributing Factor:
                    Maintenance personnel fatigue.

                    Corrective Actions:
                    - Shift rotation review
                    - Mandatory rest periods
                    - Supervisor fatigue assessment
                    """;
        }
    }
}
