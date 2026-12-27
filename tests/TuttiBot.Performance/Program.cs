// Run on demand with `npm run test:performance`: shared computers give unstable times, so it is not part of
// `npm test`. It measures the exact vector search of ADR 0019 over synthetic vectors. The other targets of
// ADR 0011 are measured when the features behind them exist.
using System.Diagnostics;
using System.Numerics.Tensors;

const int Memories = 10_000;
const int Dimensions = 384;
const int Runs = 1_000;
var random = new Random(1);
float[] Vector()
{
    var vector = Enumerable.Range(0, Dimensions).Select(_ => random.NextSingle() - 0.5f).ToArray();
    TensorPrimitives.Divide(vector, TensorPrimitives.Norm<float>(vector), vector);
    return vector;
}

var stored = Enumerable.Range(0, Memories).Select(_ => Vector()).ToArray();
var times = new double[Runs];
for (var run = 0; run < Runs; run++)
{
    var query = Vector();
    var started = Stopwatch.GetTimestamp();
    var best = new PriorityQueue<int, float>();
    for (var index = 0; index < stored.Length; index++)
    {
        best.Enqueue(index, TensorPrimitives.Dot<float>(query, stored[index]));
        if (best.Count > 8)
        {
            best.Dequeue();
        }
    }

    times[run] = Stopwatch.GetElapsedTime(started).TotalMilliseconds;
}

Array.Sort(times);
var percentile = times[(int)(Runs * 0.95)];
Console.WriteLine($"Best 8 of {Memories:N0} vectors in memory: median {times[Runs / 2]:F2} ms, 95th percentile {percentile:F2} ms.");
return percentile <= 200 ? 0 : 1;
