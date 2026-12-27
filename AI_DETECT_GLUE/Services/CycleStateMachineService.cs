using AI_DETECT_GLUE.Models;

namespace AI_DETECT_GLUE.Services
{
    public class CycleStateMachineService
    {
        public CycleState CurrentState { get; private set; } = CycleState.Stopped;

        public void SetRunning(bool running)
        {
            CurrentState = running ? CycleState.Idle : CycleState.Stopped;
        }

        public InspectionResultType EvaluateDecision(EvidenceStatus inMachine, EvidenceStatus uvCompleted)
        {
            if (inMachine == EvidenceStatus.Unknown)
                return InspectionResultType.UnknownNeedCheck;

            if (inMachine == EvidenceStatus.Yes && uvCompleted == EvidenceStatus.Yes)
                return InspectionResultType.Ok;

            if (inMachine == EvidenceStatus.No && uvCompleted == EvidenceStatus.No)
                return InspectionResultType.Ng1SkipMachine;

            if (inMachine == EvidenceStatus.Yes && uvCompleted == EvidenceStatus.No)
                return InspectionResultType.Ng2UvNotRun;

            if (inMachine == EvidenceStatus.No && uvCompleted == EvidenceStatus.Yes)
                return InspectionResultType.UnknownAbnormal;

            return InspectionResultType.UnknownNeedCheck;
        }
    }
}
