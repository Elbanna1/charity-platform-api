using System;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Service.Abstraction
{
    public interface IBackgroundJobService
    {
        string Enqueue(Expression<Action> methodCall);
        string Enqueue<T>(Expression<Action<T>> methodCall);
        string Enqueue(Expression<Func<Task>> methodCall);
        string Enqueue<T>(Expression<Func<T, Task>> methodCall);

        string Schedule(Expression<Action> methodCall, TimeSpan delay);
        string Schedule<T>(Expression<Action<T>> methodCall, TimeSpan delay);
        string Schedule(Expression<Func<Task>> methodCall, TimeSpan delay);
        string Schedule<T>(Expression<Func<T, Task>> methodCall, TimeSpan delay);

        void AddOrUpdateRecurringJob(string jobId, Expression<Action> methodCall, string cronExpression);
        void AddOrUpdateRecurringJob<T>(string jobId, Expression<Action<T>> methodCall, string cronExpression);
        void AddOrUpdateRecurringJob(string jobId, Expression<Func<Task>> methodCall, string cronExpression);
        void AddOrUpdateRecurringJob<T>(string jobId, Expression<Func<T, Task>> methodCall, string cronExpression);
    }
}
