using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MissionTelemetry.Core.Models;

namespace MissionTelemetry.Assistant.Core.Models
{
    public sealed class AssistantAnalysisResult
    {
        public string Summary { get; set; } = "";
        public string RecommandedAction { get; set; } = "";

        public MissionAlarmSnapshot? MostCriticalAlarm {  get; set; }
        public MissionProximitySnapshot? HighestRiskContact { get; set; }

        public bool HasCriticalAlarm => MostCriticalAlarm is not null;
        public bool HasHighestRiskContact => HighestRiskContact is not null;
    }
}
