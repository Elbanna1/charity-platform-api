using Hangfire;
using Service.Abstraction;
using System;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Services
{
    public class BackgroundJobService : IBackgroundJobService
    {
        private readonly IBackgroundJobClient _backgroundJobClient;
        private readonly IRecurringJobManager _recurringJobManager;

        public BackgroundJobService(IBackgroundJobClient backgroundJobClient, IRecurringJobManager recurringJobManager)
        {
            _backgroundJobClient = backgroundJobClient;
            _recurringJobManager = recurringJobManager;
        }

        public string Enqueue(Expression<Action> methodCall) => _backgroundJobClient.Enqueue(methodCall);

        public string Enqueue<T>(Expression<Action<T>> methodCall) => _backgroundJobClient.Enqueue<T>(methodCall);

        public string Enqueue(Expression<Func<Task>> methodCall) => _backgroundJobClient.Enqueue(methodCall);

        public string Enqueue<T>(Expression<Func<T, Task>> methodCall) => _backgroundJobClient.Enqueue<T>(methodCall);

        public string Schedule(Expression<Action> methodCall, TimeSpan delay) => _backgroundJobClient.Schedule(methodCall, delay);

        public string Schedule<T>(Expression<Action<T>> methodCall, TimeSpan delay) => _backgroundJobClient.Schedule<T>(methodCall, delay);

        public string Schedule(Expression<Func<Task>> methodCall, TimeSpan delay) => _backgroundJobClient.Schedule(methodCall, delay);

        public string Schedule<T>(Expression<Func<T, Task>> methodCall, TimeSpan delay) => _backgroundJobClient.Schedule<T>(methodCall, delay);

        public void AddOrUpdateRecurringJob(string jobId, Expression<Action> methodCall, string cronExpression) 
            => _recurringJobManager.AddOrUpdate(jobId, methodCall, cronExpression);

        public void AddOrUpdateRecurringJob<T>(string jobId, Expression<Action<T>> methodCall, string cronExpression) 
            => _recurringJobManager.AddOrUpdate<T>(jobId, methodCall, cronExpression);

        public void AddOrUpdateRecurringJob(string jobId, Expression<Func<Task>> methodCall, string cronExpression) 
            => _recurringJobManager.AddOrUpdate(jobId, methodCall, cronExpression);

        public void AddOrUpdateRecurringJob<T>(string jobId, Expression<Func<T, Task>> methodCall, string cronExpression) 
            => _recurringJobManager.AddOrUpdate<T>(jobId, methodCall, cronExpression);
    }
}
