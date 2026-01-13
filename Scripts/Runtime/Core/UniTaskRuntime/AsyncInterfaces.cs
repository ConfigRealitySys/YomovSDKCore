using System;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using System.Collections;
using UnityEngine.SceneManagement;

namespace Yomov.DI
{
    /// <summary>
    /// 异步任务接口 - 抽象异步操作（泛型版本）
    /// </summary>
    public interface IAsyncTask<T>
    {
        /// <summary>
        /// 任务状态
        /// </summary>
        AsyncTaskStatus Status { get; }

        /// <summary>
        /// 是否已完成
        /// </summary>
        bool IsCompleted { get; }

        /// <summary>
        /// 是否已取消
        /// </summary>
        bool IsCanceled { get; }

        /// <summary>
        /// 是否出错
        /// </summary>
        bool IsFaulted { get; }

        /// <summary>
        /// 异常信息
        /// </summary>
        Exception Exception { get; }

        /// <summary>
        /// 取消令牌
        /// </summary>
        ICancellationToken CancellationToken { get; }

        /// <summary>
        /// 获取结果
        /// </summary>
        T Result { get; }

        /// <summary>
        /// 获取等待器（支持await）
        /// </summary>
        TaskAwaiter<T> GetAwaiter();

        /// <summary>
        /// 获取结果（用于await模式）
        /// </summary>
        T GetResult();

        /// <summary>
        /// 在后台运行异步任务，不等待结果（类似UniTask.Forget()）
        /// </summary>
        void Forget();
    }

    /// <summary>
    /// 异步任务接口 - 抽象异步操作
    /// </summary>
    public interface IAsyncTask
    {
        /// <summary>
        /// 任务状态
        /// </summary>
        AsyncTaskStatus Status { get; }

        /// <summary>
        /// 是否已完成
        /// </summary>
        bool IsCompleted { get; }

        /// <summary>
        /// 是否已取消
        /// </summary>
        bool IsCanceled { get; }

        /// <summary>
        /// 是否出错
        /// </summary>
        bool IsFaulted { get; }

        /// <summary>
        /// 异常信息
        /// </summary>
        Exception Exception { get; }

        /// <summary>
        /// 取消令牌
        /// </summary>
        ICancellationToken CancellationToken { get; }

        /// <summary>
        /// 获取等待器（支持await）
        /// </summary>
        TaskAwaiter GetAwaiter();

        /// <summary>
        /// 获取结果（用于await模式）
        /// </summary>
        void GetResult();

        /// <summary>
        /// 在后台运行异步任务，不等待结果（类似UniTask.Forget()）
        /// </summary>
        void Forget();
    }

    /// <summary>
    /// 异步任务状态
    /// </summary>
    public enum AsyncTaskStatus
    {
        Created,
        Running,
        Completed,
        Canceled,
        Faulted
    }

    /// <summary>
    /// 延迟类型 - 对应UniTask的DelayType
    /// </summary>
    public enum DelayType
    {
        /// <summary>
        /// 受时间缩放影响的延迟（默认）
        /// </summary>
        UnscaledTime,

        /// <summary>
        /// 实时延迟，不受时间缩放影响
        /// </summary>
        Realtime
    }

    /// <summary>
    /// 取消令牌接口
    /// </summary>
    public interface ICancellationToken
    {
        /// <summary>
        /// 是否已请求取消
        /// </summary>
        bool IsCancellationRequested { get; }

        /// <summary>
        /// 取消请求事件
        /// </summary>
        event Action CancellationRequested;

        /// <summary>
        /// 如果已请求取消，则抛出异常
        /// </summary>
        void ThrowIfCancellationRequested();
    }

    /// <summary>
    /// 取消令牌源接口
    /// </summary>
    public interface ICancellationTokenSource : IDisposable
    {
        /// <summary>
        /// 获取取消令牌
        /// </summary>
        ICancellationToken Token { get; }

        /// <summary>
        /// 请求取消
        /// </summary>
        void Cancel();

        /// <summary>
        /// 在指定延迟后取消
        /// </summary>
        void CancelAfter(TimeSpan delay);
    }

    /// <summary>
    /// 异步操作接口
    /// </summary>
    public interface IAsyncOperations
    {
        /// <summary>
        /// 延迟执行
        /// </summary>
        IAsyncTask Delay(int milliseconds, CancellationToken cancellationToken = default);

        /// <summary>
        /// 延迟执行（TimeSpan）
        /// </summary>
        IAsyncTask Delay(TimeSpan delay, CancellationToken cancellationToken = default);

        /// <summary>
        /// 延迟执行（支持DelayType）
        /// </summary>
        IAsyncTask Delay(int milliseconds, DelayType delayType, CancellationToken cancellationToken = default);

        /// <summary>
        /// 延迟执行（TimeSpan，支持DelayType）
        /// </summary>
        IAsyncTask Delay(TimeSpan delay, DelayType delayType, CancellationToken cancellationToken = default);

        /// <summary>
        /// 等待条件满足
        /// </summary>
        IAsyncTask WaitUntil(Func<bool> condition, CancellationToken cancellationToken = default);

        /// <summary>
        /// 等待下一帧
        /// </summary>
        IAsyncTask NextFrame(CancellationToken cancellationToken = default);

        /// <summary>
        /// 等待固定更新
        /// </summary>
        IAsyncTask WaitForFixedUpdate();

        /// <summary>
        /// 等待结束帧
        /// </summary>
        IAsyncTask WaitForEndOfFrame();

        /// <summary>
        /// 获取已完成的异步任务
        /// </summary>
        IAsyncTask CompletedTask();

        /// <summary>
        /// 将现有的Task包装为IAsyncTask
        /// </summary>
        IAsyncTask FromTask(Task task);

        /// <summary>
        /// 将现有的Task<T>包装为IAsyncTask<T>
        /// </summary>
        IAsyncTask<T> FromTask<T>(Task<T> task);

        /// <summary>
        /// 检查取消令牌是否已请求取消，如果是则抛出异常
        /// </summary>
        void ThrowIfCancellationRequested(ICancellationToken cancellationToken);

        /// <summary>
        /// 创建任务延续 - 当任务完成后执行指定的操作
        /// </summary>
        IAsyncTask ContinueWith(IAsyncTask task, Action continuation);

        /// <summary>
        /// 创建任务延续（泛型版本）- 当任务完成后执行指定的操作
        /// </summary>
        IAsyncTask<T> ContinueWith<T>(IAsyncTask<T> task, Action<T> continuation);

        /// <summary>
        /// 启动协程作为异步任务（替代 StartCoroutine）
        /// </summary>
        IAsyncTask StartCoroutineAsAsync(IEnumerator coroutine, CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// Unity异步操作接口 - 处理Unity特定的异步操作
    /// </summary>
    public interface IUnityAsyncOperations
    {
        /// <summary>
        /// 加载场景
        /// </summary>
        IAsyncTask LoadSceneAsync(string sceneName, CancellationToken cancellationToken = default);

        /// <summary>
        /// 加载场景（附加模式）
        /// </summary>
        IAsyncTask LoadSceneAsync(string sceneName, LoadSceneMode loadMode, CancellationToken cancellationToken = default);

        /// <summary>
        /// 卸载场景
        /// </summary>
        IAsyncTask UnloadSceneAsync(string sceneName, CancellationToken cancellationToken = default);

        /// <summary>
        /// 等待资源加载完成
        /// </summary>
        IAsyncTask LoadAssetAsync<T>(string assetPath, CancellationToken cancellationToken = default) where T : UnityEngine.Object;

        /// <summary>
        /// 创建GameObject生命周期的取消令牌
        /// </summary>
        ICancellationToken CreateCancellationTokenOnDestroy(UnityEngine.GameObject gameObject);

        /// <summary>
        /// 启动重复调用的异步任务（替代InvokeRepeating）
        /// </summary>
        IAsyncTask StartRepeatingTask(Func<IAsyncTask> taskFunc, float intervalSeconds, CancellationToken cancellationToken = default);

        /// <summary>
        /// 延迟执行任务（替代Invoke）
        /// </summary>
        IAsyncTask InvokeAsync(Action action, float delaySeconds, CancellationToken cancellationToken = default);

        /// <summary>
        /// 获取GameObject销毁的取消令牌（扩展方法）
        /// </summary>
        ICancellationToken GetCancellationTokenOnDestroy(UnityEngine.GameObject gameObject);
    }

    /// <summary>
    /// 异步调度接口
    /// </summary>
    public interface IAsyncScheduler
    {
        /// <summary>
        /// 切换到主线程
        /// </summary>
        IAsyncTask SwitchToMainThread();

        /// <summary>
        /// 切换到线程池
        /// </summary>
        IAsyncTask SwitchToThreadPool();

        /// <summary>
        /// 切换到指定线程
        /// </summary>
        IAsyncTask SwitchToThread(int threadId);

        /// <summary>
        /// 在主线程中执行委托
        /// </summary>
        void Post(Action action);
    }

    /// <summary>
    /// 异步任务调度器接口
    /// </summary>
    public interface IAsyncTaskScheduler : IDisposable
    {
        /// <summary>
        /// 运行异步任务
        /// </summary>
        IAsyncTask RunTask(string taskId, Func<CancellationToken, IAsyncTask> taskFunc);

        /// <summary>
        /// 取消特定任务
        /// </summary>
        void CancelTask(string taskId);

        /// <summary>
        /// 取消所有任务
        /// </summary>
        void CancelAllTasks();

        /// <summary>
        /// 延迟执行任务
        /// </summary>
        IAsyncTask Delay(int milliseconds, CancellationToken cancellationToken = default);

        /// <summary>
        /// 等待条件满足
        /// </summary>
        IAsyncTask WaitUntil(Func<bool> condition, CancellationToken cancellationToken = default);

        /// <summary>
        /// 等待下一帧
        /// </summary>
        IAsyncTask NextFrame(CancellationToken cancellationToken = default);

        /// <summary>
        /// 创建作用域任务
        /// </summary>
        IAsyncTask RunScopedTask(Func<CancellationToken, IAsyncTask> taskFunc);

        /// <summary>
        /// 在主线程中执行委托
        /// </summary>
        void Post(Action action);

        /// <summary>
        /// 获取全局取消令牌
        /// </summary>
        CancellationToken GlobalCancellationToken { get; }
    }

    /// <summary>
    /// 异步调度器扩展方法
    /// </summary>
    public static class AsyncSchedulerExtensions
    {
        /// <summary>
        /// 在主线程中执行带参数的委托（扩展方法）
        /// </summary>
        public static void Post<T>(this IAsyncTaskScheduler scheduler, Action<T> action, T parameter)
        {
            scheduler.Post(() => action(parameter));
        }

        /// <summary>
        /// 在主线程中执行带两个参数的委托（扩展方法）
        /// </summary>
        public static void Post<T1, T2>(this IAsyncTaskScheduler scheduler, Action<T1, T2> action, T1 param1, T2 param2)
        {
            scheduler.Post(() => action(param1, param2));
        }

        /// <summary>
        /// 在主线程中执行带参数的委托（IAsyncScheduler扩展方法）
        /// </summary>
        public static void Post<T>(this IAsyncScheduler scheduler, Action<T> action, T parameter)
        {
            scheduler.Post(() => action(parameter));
        }

        /// <summary>
        /// 在主线程中执行带两个参数的委托（IAsyncScheduler扩展方法）
        /// </summary>
        public static void Post<T1, T2>(this IAsyncScheduler scheduler, Action<T1, T2> action, T1 param1, T2 param2)
        {
            scheduler.Post(() => action(param1, param2));
        }
    }

    /// <summary>
    /// 异步任务创建器 - 简化异步任务创建
    /// </summary>
    public static class AsyncTask
    {
        /// <summary>
        /// 创建一个异步任务
        /// </summary>
        public static IAsyncTask Create(Func<Task> asyncFunction, string taskName = null)
        {
            return new SimpleAsyncTask(asyncFunction, taskName);
        }

        /// <summary>
        /// 创建一个异步任务（带参数）
        /// </summary>
        public static IAsyncTask Create<T>(Func<T, Task> asyncFunction, T parameter, string taskName = null)
        {
            return new SimpleAsyncTask(() => asyncFunction(parameter), taskName);
        }

        /// <summary>
        /// 创建一个异步任务（带两个参数）
        /// </summary>
        public static IAsyncTask Create<T1, T2>(Func<T1, T2,Task> asyncFunction, T1 param1, T2 param2, string taskName = null)
        {
            return new SimpleAsyncTask(() => asyncFunction(param1, param2), taskName);
        }

        /// <summary>
        /// 创建延迟任务（支持DelayType）
        /// </summary>
        public static IAsyncTask CreateDelay(int milliseconds, DelayType delayType = DelayType.UnscaledTime, CancellationToken cancellationToken = default)
        {
            // 这个方法需要在DI容器中实现，这里只是接口定义
            throw new NotImplementedException("需要通过DI容器获取IAsyncOperations实例");
        }

        /// <summary>
        /// 创建一个延迟任务（TimeSpan，支持DelayType）
        /// </summary>
        public static IAsyncTask CreateDelay(TimeSpan delay, DelayType delayType = DelayType.UnscaledTime, CancellationToken cancellationToken = default)
        {
            // 这个方法需要在DI容器中实现，这里只是接口定义
            throw new NotImplementedException("需要通过DI容器获取IAsyncOperations实例");
        }

        /// <summary>
        /// 创建异步任务包装器
        /// </summary>
        public static IAsyncTask Create(IAsyncTask asyncTask, string taskName = null)
        {
            return new SimpleAsyncTaskWrapper(asyncTask, taskName);
        }
    }

    /// <summary>
    /// 异步任务创建器扩展 - 基于DI容器的实现
    /// </summary>
    public static class AsyncTaskExtensions
    {
        /// <summary>
        /// 创建延迟任务（通过DI容器）
        /// </summary>
        public static IAsyncTask CreateDelay(IAsyncOperations asyncOperations, int milliseconds, DelayType delayType = DelayType.UnscaledTime, CancellationToken cancellationToken = default)
        {
            return asyncOperations.Delay(milliseconds, delayType, cancellationToken);
        }

        /// <summary>
        /// 创建延迟任务（TimeSpan，通过DI容器）
        /// </summary>
        public static IAsyncTask CreateDelay(IAsyncOperations asyncOperations, TimeSpan delay, DelayType delayType = DelayType.UnscaledTime, CancellationToken cancellationToken = default)
        {
            return asyncOperations.Delay(delay, delayType, cancellationToken);
        }

    }

    /// <summary>
    /// 简单的异步任务包装器
    /// </summary>
    internal class SimpleAsyncTaskWrapper : IAsyncTask
    {
        private readonly IAsyncTask _innerTask;
        private readonly string _taskName;

        public SimpleAsyncTaskWrapper(IAsyncTask innerTask, string taskName = null)
        {
            _innerTask = innerTask ?? throw new ArgumentNullException(nameof(innerTask));
            _taskName = taskName ?? "SimpleAsyncTaskWrapper";
        }

        public AsyncTaskStatus Status => _innerTask.Status;
        public bool IsCompleted => _innerTask.IsCompleted;
        public bool IsCanceled => _innerTask.IsCanceled;
        public bool IsFaulted => _innerTask.IsFaulted;
        public Exception Exception => _innerTask.Exception;
        public ICancellationToken CancellationToken => _innerTask.CancellationToken;

        public TaskAwaiter GetAwaiter()
        {
            return _innerTask.GetAwaiter();
        }

        public void GetResult()
        {
            _innerTask.GetResult();
        }

        public void Forget()
        {
            // 后台运行任务，不等待结果
            _ = Task.Run(async () =>
            {
                try
                {
                    await _innerTask;
                }
                catch (Exception ex)
                {
                    UnityEngine.Debug.LogError($"忘记的任务执行失败: {ex.Message}");
                }
            });
        }
    }

    /// <summary>
    /// 简单的异步任务实现
    /// </summary>
    internal class SimpleAsyncTask : IAsyncTask
    {
        private readonly TaskCompletionSource<object> _tcs;
        private readonly string _taskName;
        private AsyncTaskStatus _status = AsyncTaskStatus.Created;

        public SimpleAsyncTask(Func<Task> asyncFunction, string taskName = null)
        {
            _tcs = new TaskCompletionSource<object>();
            _taskName = taskName ?? "SimpleAsyncTask";

            // 立即开始执行
            ExecuteAsync(asyncFunction);
        }

        private async void ExecuteAsync(Func<Task> asyncFunction)
        {
            _status = AsyncTaskStatus.Running;

            try
            {
                await asyncFunction();
                _status = AsyncTaskStatus.Completed;
                _tcs.SetResult(null);
            }
            catch (Exception ex)
            {
                _status = AsyncTaskStatus.Faulted;
                _tcs.SetException(ex);
            }
        }

        public TaskAwaiter GetAwaiter()
        {
            return ((Task)_tcs.Task).GetAwaiter();
        }

        public void GetResult()
        {
            _tcs.Task.GetAwaiter().GetResult();
        }

        public void Forget()
        {
            // 后台运行任务，不等待结果
            _ = Task.Run(async () =>
            {
                try
                {
                    await _tcs.Task;
                }
                catch (Exception ex)
                {
                    UnityEngine.Debug.LogError($"忘记的任务执行失败: {ex.Message}");
                }
            });
        }

        public AsyncTaskStatus Status => _status;
        public bool IsCompleted => _tcs.Task.IsCompleted;
        public bool IsCanceled => _tcs.Task.IsCanceled;
        public bool IsFaulted => _tcs.Task.IsFaulted;
        public Exception Exception => _tcs.Task.Exception;
        public ICancellationToken CancellationToken => null;
    }

    /// <summary>
    /// Promise接口 - 非泛型版本
    /// </summary>
    public interface IPromise
    {
        /// <summary>
        /// 尝试设置结果
        /// </summary>
        bool TrySetResult();

        /// <summary>
        /// 尝试设置异常
        /// </summary>
        bool TrySetException(Exception exception);

        /// <summary>
        /// 尝试设置取消
        /// </summary>
        bool TrySetCanceled(CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// Promise接口 - 泛型版本
    /// </summary>
    public interface IPromise<T>
    {
        /// <summary>
        /// 尝试设置结果
        /// </summary>
        bool TrySetResult(T value);

        /// <summary>
        /// 尝试设置异常
        /// </summary>
        bool TrySetException(Exception exception);

        /// <summary>
        /// 尝试设置取消
        /// </summary>
        bool TrySetCanceled(CancellationToken cancellationToken = default);
    }

    /// <summary>
    /// UniTask完成源接口 - 非泛型版本
    /// </summary>
    public interface IUniTaskCompletionSource : IPromise
    {
        /// <summary>
        /// 获取UniTask实例
        /// </summary>
        IAsyncTask Task { get; }
    }

    /// <summary>
    /// UniTask完成源接口 - 泛型版本
    /// </summary>
    public interface IUniTaskCompletionSource<T> : IPromise<T>
    {
        /// <summary>
        /// 获取UniTask实例
        /// </summary>
        IAsyncTask<T> Task { get; }
    }

    /// <summary>
    /// 异步任务工厂接口
    /// </summary>
    public interface IAsyncTaskFactory
    {
        /// <summary>
        /// 创建异步操作实现
        /// </summary>
        IAsyncOperations CreateAsyncOperations();

        /// <summary>
        /// 创建异步调度器
        /// </summary>
        IAsyncScheduler CreateAsyncScheduler();

        /// <summary>
        /// 创建Unity异步操作实现
        /// </summary>
        IUnityAsyncOperations CreateUnityAsyncOperations();

        /// <summary>
        /// 创建取消令牌源
        /// </summary>
        ICancellationTokenSource CreateCancellationTokenSource();

        /// <summary>
        /// 创建UniTask完成源（非泛型）
        /// </summary>
        IUniTaskCompletionSource CreateUniTaskCompletionSource();

        /// <summary>
        /// 创建UniTask完成源（泛型）
        /// </summary>
        IUniTaskCompletionSource<T> CreateUniTaskCompletionSource<T>();

        /// <summary>
        /// 获取任务提供商名称
        /// </summary>
        string ProviderName { get; }

        /// <summary>
        /// 检查提供商是否可用
        /// </summary>
        bool IsAvailable { get; }
    }

    /// <summary>
    /// 依赖注入异步任务包装器
    /// </summary>
    public class DIAsyncTask : Task
    {
        private readonly IAsyncTask _task;

        private DIAsyncTask(IAsyncTask task) : base(() => { })
        {
            _task = task ?? throw new ArgumentNullException(nameof(task));
        }

        /// <summary>
        /// 从 IAsyncTask 创建 DIAsyncTask
        /// </summary>
        public static DIAsyncTask FromIAsyncTask(IAsyncTask task)
        {
            return new DIAsyncTask(task);
        }

        public new TaskAwaiter GetAwaiter()
        {
            return _task.GetAwaiter();
        }

        public void GetResult()
        {
            _task.GetResult();
        }
    }

    /// <summary>
    /// 依赖注入异步任务包装器（泛型版本）
    /// </summary>
    public class DIAsyncTask<T> : Task<T>
    {
        private readonly IAsyncTask<T> _task;

        private DIAsyncTask(IAsyncTask<T> task) : base(() => task.Result)
        {
            _task = task ?? throw new ArgumentNullException(nameof(task));
        }

        /// <summary>
        /// 从 IAsyncTask<T> 创建 DIAsyncTask<T>
        /// </summary>
        public static DIAsyncTask<T> FromIAsyncTask(IAsyncTask<T> task)
        {
            return new DIAsyncTask<T>(task);
        }

        public new TaskAwaiter<T> GetAwaiter()
        {
            return _task.GetAwaiter();
        }

        public T GetResult()
        {
            return _task.GetResult();
        }
    }

    /// <summary>
    /// 依赖注入异步任务扩展方法
    /// </summary>
    public static class DIAsyncTaskExtensions
    {
        /// <summary>
        /// 将 IAsyncTask 转换为 DIAsyncTask
        /// </summary>
        public static DIAsyncTask ToDIAsyncTask(this IAsyncTask task)
        {
            return DIAsyncTask.FromIAsyncTask(task);
        }

        /// <summary>
        /// 将 IAsyncTask<T> 转换为 DIAsyncTask<T>
        /// </summary>
        public static DIAsyncTask<T> ToDIAsyncTask<T>(this IAsyncTask<T> task)
        {
            return DIAsyncTask<T>.FromIAsyncTask(task);
        }

        /// <summary>
        /// 将 IAsyncTask 转换为 Task
        /// </summary>
        public static Task ToTask(this IAsyncTask asyncTask)
        {
            if (asyncTask == null)
                throw new ArgumentNullException(nameof(asyncTask));

            // 创建一个Task来包装IAsyncTask
            return Task.Run(async () =>
            {
                await asyncTask;
            });
        }

        /// <summary>
        /// 将 IAsyncTask<T> 转换为 Task<T>
        /// </summary>
        public static Task<T> ToTask<T>(this IAsyncTask<T> asyncTask)
        {
            if (asyncTask == null)
                throw new ArgumentNullException(nameof(asyncTask));

            // 创建一个Task<T>来包装IAsyncTask<T>
            return Task.Run(async () =>
            {
                return await asyncTask;
            });
        }

        /// <summary>
        /// 从异步操作创建 DIAsyncTask
        /// </summary>
        public static DIAsyncTask CreateDIAsyncTask(this IAsyncOperations operations)
        {
            return DIAsyncTask.FromIAsyncTask(operations.CompletedTask());
        }

        /// <summary>
        /// 从延迟操作创建 DIAsyncTask
        /// </summary>
        public static DIAsyncTask CreateDelayDIAsyncTask(this IAsyncOperations operations, int milliseconds, DelayType delayType = DelayType.UnscaledTime, CancellationToken cancellationToken = default)
        {
            return DIAsyncTask.FromIAsyncTask(operations.Delay(milliseconds, delayType, cancellationToken));
        }

        /// <summary>
        /// 从延迟操作创建 DIAsyncTask
        /// </summary>
        public static DIAsyncTask CreateDelayDIAsyncTask(this IAsyncOperations operations,TimeSpan delay, DelayType delayType = DelayType.UnscaledTime, CancellationToken cancellationToken = default)
        {
            return DIAsyncTask.FromIAsyncTask(operations.Delay(delay, delayType, cancellationToken));
        }

        /// <summary>
        /// 从线程切换操作创建 DIAsyncTask
        /// </summary>
        public static DIAsyncTask SwitchToMainThreadDIAsyncTask(this IAsyncScheduler scheduler)
        {
            return DIAsyncTask.FromIAsyncTask(scheduler.SwitchToMainThread());
        }

        /// <summary>
        /// 从线程切换操作创建 DIAsyncTask
        /// </summary>
        public static DIAsyncTask SwitchToThreadPoolDIAsyncTask(this IAsyncScheduler scheduler)
        {
            return DIAsyncTask.FromIAsyncTask(scheduler.SwitchToThreadPool());
        }
    }

    /// <summary>
    /// 异步任务工具类 - 提供类似Task的静态方法
    /// </summary>
    public static class AsyncTaskUtility
    {
        /// <summary>
        /// 等待任意一个IAsyncTask完成（类似Task.WhenAny）
        /// </summary>
        public static async Task<IAsyncTask> WhenAny(params IAsyncTask[] tasks)
        {
            if (tasks == null || tasks.Length == 0)
                throw new ArgumentException("At least one task is required", nameof(tasks));

            var taskCompletionSource = new TaskCompletionSource<IAsyncTask>();

            foreach (var task in tasks)
            {
                _ = Task.Run(async () =>
                {
                    try
                    {
                        await task;
                        taskCompletionSource.TrySetResult(task);
                    }
                    catch (Exception ex)
                    {
                        taskCompletionSource.TrySetException(ex);
                    }
                });
            }

            return await taskCompletionSource.Task;
        }

        /// <summary>
        /// 等待任意一个IAsyncTask完成（接受IAsyncTask和Task混合）
        /// </summary>
        public static async Task<Task> WhenAny(IAsyncTask asyncTask, Task task)
        {
            var task1 = asyncTask.ToTask();
            return await Task.WhenAny(task1, task);
        }
    }
}
