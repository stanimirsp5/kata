using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KataCSharp.ConcurrencyInCSharp.Chapter1
{
	public class FunWithProgress
	{
		public async Task Start()
		{
			var progress = new Progress<double>(msg =>  Console.WriteLine(msg));
			progress.ProgressChanged += (s, e) => Console.WriteLine($"Progress changed: {e}%");
			//await MyMethodAsync(progress);
			await DoWork("Task 1");
			//await RunWork();

			//var taskCtor1 = new Task(async () => await DoWork("Task 1"));
			//taskCtor1.Start();
			//await taskCtor1;
			//var taskCtor2 = new Task(() => DoWorkSync("Task 2"));
			//taskCtor2.Start();
			//await taskCtor2;
			////var taskCtor3 = new Task(async () => await DoWork("Task 3"));
			//return;

			//var taskRun1 = Task.Run(() => DoWork("Task 1"));
			var task1 = DoWork("Task 1");
			var task2 = DoWork("Task 2");
			var task3 = DoWork("Task 3");
			
			var tasks = new List<Task> { task1, task2, task3 };
			await Task.WhenAll(tasks);

			IEnumerable<Task> tasksAfterwork = tasks.Select(DoProcessAfterTaskCompletion);
			//IEnumerable<Task> tasksAfterwork2 = tasks.Select(async t => await DoProcessAfterTaskCompletion(t));
			//IEnumerable<Task> tasksAfterwork3 = tasks.Select(t => t.ContinueWith(task => DoProcessAfterTaskCompletion(task)));
			//IEnumerable<Task> tasksAfterwork4 = from t in tasks select DoProcessAfterTaskCompletion(t);

			await Task.WhenAll(tasksAfterwork);

			Console.WriteLine("tasksAfterwork2 start");
			IEnumerable<Task> tasksAfterwork2 = tasks.Select(async t => await DoProcessAfterTaskCompletion(t));
			await Task.WhenAll(tasksAfterwork2);
			// task 1 
			// Starting -> Finished; Task Completed
			// task 2
			// Starting -> Finished; Task Completed
			// task 3
			// Starting -> Finished; Task Completed
		}
		async void RunWork()
		{
			Console.WriteLine("A");
			await DoWork("Task 1");
			Console.WriteLine("C");
		}

		async Task DoWork(string name)
		{
			Console.WriteLine($"Starting work: {name} date {DateTime.Now}");
			await Task.Delay(1000);
			Console.WriteLine($"Finished work: {name} date {DateTime.Now}");
		}
	
		async Task DoProcessAfterTaskCompletion(Task task)
		{
			//task.Start();
			await task;
			Console.WriteLine($"Task completed {task.Id} date {DateTime.Now}");
		}

		void DoWorkSync(string name)
		{
			Console.WriteLine($"Starting work: {name} date {DateTime.Now}");
			Task.Delay(1000).Wait();
			Console.WriteLine($"Finished work: {name} date {DateTime.Now}");
		}
		
		async Task MyMethodAsync(IProgress<double> progress = null)
		{
			double percentComplete = 0;
			while (percentComplete <= 100)
			{
				progress?.Report(percentComplete);
				percentComplete += 10;
				await Task.Delay(500);
			}

		}

		async Task SimpleProgress()
		{
			var percentComplete = 0;
			while (percentComplete <= 100)
			{
				Console.WriteLine($"Percent complete: {percentComplete}%");
				percentComplete += 10;
				await Task.Delay(500);
			}
		}



	}
}
