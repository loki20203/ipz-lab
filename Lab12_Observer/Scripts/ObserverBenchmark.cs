using System;
using System.Diagnostics;
using UnityEngine;

public class ObserverBenchmark : MonoBehaviour
{
    private event Action<int> Changed;
    private int sum;
    private void A(int v) { sum += v; }
    private void B(int v) { sum += v; }
    private void C(int v) { sum += v; }
    private void Start()
    {
        const int n = 100000;
        Changed += A; Changed += B; Changed += C;
        for (int i = 0; i < 1000; i++)
        {
            A(1); B(1); C(1); Changed?.Invoke(1);
        }
        sum = 0;
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < n; i++) { A(1); B(1); C(1); }
        sw.Stop();
        double direct = sw.Elapsed.TotalMilliseconds;
        int directSum = sum;
        sum = 0;
        sw.Restart();
        for (int i = 0; i < n; i++) Changed?.Invoke(1);
        sw.Stop();
        double events = sw.Elapsed.TotalMilliseconds;
        UnityEngine.Debug.Log($"Direct: {direct:F3} ms; sum={directSum}");
        UnityEngine.Debug.Log($"Events: {events:F3} ms; sum={sum}");
        UnityEngine.Debug.Log($"Difference: {events-direct:F3} ms");
        Changed -= A; Changed -= B; Changed -= C;
    }
}
