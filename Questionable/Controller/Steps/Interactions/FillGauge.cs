using ECommons.ExcelServices;
using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.Game.Gauge;
using FFXIVClientStructs.FFXIV.Client.Game.UI;
namespace Questionable.Controller.Steps.Interactions;

internal static class FillGauge
{
    internal sealed class Factory : SimpleTaskFactory
    {
        public override ITask? CreateTask(Quest quest, QuestSequence sequence, QuestStep step)
        {
            if (step.InteractionType != EInteractionType.FillGauge)
                return null;
            if (!step.DataId.HasValue)
                throw new ArgumentException($"{nameof(step.DataId)} is missing", nameof(step));

            return new Task(step.DataId.Value);
        }
    }

    internal sealed record Task(uint DataId) : ITask
    {
        public bool ShouldRedoOnInterrupt() => true;

        public override string ToString() => $"FillGauge({DataId})";
    }

    internal sealed class Executor(GameFunctions gameFunctions, ICondition condition, ILogger<Executor> logger)
        : TaskExecutor<Task>
    {
        private const byte Full = 100;
        private DateTime _nextTry = DateTime.MinValue;

        protected override unsafe bool Start()
        {
            if ((Job)PlayerState.Instance()->CurrentClassJobId != Job.BST)
                throw new TaskException(_LE("Switch to Beastmaster first."));
            return true;
        }

        public override unsafe ETaskResult Update()
        {
            // porting-note(api13): no Beastmaster in this game version; Start() already throws.
            return ETaskResult.StillRunning;
        }

        internal static bool IsFull(byte gauge, byte petGauge) => gauge >= Full && petGauge >= Full;

        public override bool ShouldInterruptOnDamage() => false;
    }
}
