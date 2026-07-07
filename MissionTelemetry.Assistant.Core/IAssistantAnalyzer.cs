using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MissionTelemetry.Assistant.Core.Models;
using MissionTelemetry.Core.Models;

namespace MissionTelemetry.Assistant.Core;

public interface IAssistantAnalyzer
{
    AssistantAnalysisResult Analyze(MissionSnapshot snapshot);
}
