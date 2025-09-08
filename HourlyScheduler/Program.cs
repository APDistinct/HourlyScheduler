// See https://aka.ms/new-console-template for more information
using HourlyScheduler;
using Microsoft.Extensions.Logging;
using System.Threading;

Console.WriteLine("Hello, World!");
HourlySchedulerTest hourlySchedulerTest = new HourlySchedulerTest();

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (sender, args) =>
{
	// Не прерывать процесс немедленно, даём завершиться корректно
	args.Cancel = true;
	cts.Cancel();
};

await hourlySchedulerTest.StartAsync(cts.Token);


