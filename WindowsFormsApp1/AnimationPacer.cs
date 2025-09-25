using System;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    // Paces animation to target a total duration regardless of step count.
    // Strategy:
    // - If delay per step >= 1ms, wait approximately that many ms each step.
    // - If delay per step < 1ms, wait 1ms every N steps (sampling) to hit the target duration.
    public sealed class AnimationPacer
    {
        private readonly long _totalSteps;
        private readonly int _totalDurationMs;

        private readonly bool _useSampling;
        private readonly int _perStepDelayMs;     // used when >= 1ms per step
        private readonly int _sampleEverySteps;   // used when < 1ms per step
        private long _stepCounter;

        public AnimationPacer(long totalSteps, int totalDurationMs)
        {
            _totalSteps = Math.Max(1, totalSteps);
            _totalDurationMs = Math.Max(0, totalDurationMs);

            double delayPerStep = (double)_totalDurationMs / _totalSteps;

            if (delayPerStep >= 1.0)
            {
                _useSampling = false;
                _perStepDelayMs = (int)Math.Round(delayPerStep); // simple, robust
                _sampleEverySteps = 0;
            }
            else
            {
                _useSampling = true;
                _perStepDelayMs = 1; // minimal practical delay
                _sampleEverySteps = (int)Math.Ceiling(1.0 / Math.Max(1e-9, delayPerStep)); // steps per 1ms delay
            }
        }

        public async Task StepAsync()
        {
            _stepCounter++;

            if (_totalDurationMs <= 0) return; // skip animation

            if (_useSampling)
            {
                if (_stepCounter % _sampleEverySteps == 0)
                    await Task.Delay(_perStepDelayMs);
            }
            else
            {
                await Task.Delay(_perStepDelayMs);
            }
        }
    }
}