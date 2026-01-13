using System;
using System.Threading;
#if UNITASK_2_5_10
using Cysharp.Threading.Tasks;
using CysharpDelayType = Cysharp.Threading.Tasks.DelayType;
#endif
using UnityEngine;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

namespace Yomov.DI
{
    #if UNITASK_2_5_10
    /// <summary>
    /// UniTask异步任务包装器（泛型版本）
    /// </summary>
    public class UniTaskWrapper<T> : IAsyncTask<T>
    {
        private readonly UniTask<T> _uniTask;
        private readonly CancellationToken _cancellationToken;
        private bool _isCanceled = false;

        /// <summary>
        /// 获取内部UniTask（仅供内部类访问）
        /// </summary>
        internal UniTask<T> InternalUniTask => _uniTask;

        public UniTaskWrapper(UniTask<T> uniTask, CancellationToken cancellationToken = default)
        {
            _uniTask = uniTask;
            _cancellationToken = cancellationToken;
        }

        /// <summary>
        /// 标记任务为已取消（由完成源调用）
        /// </summary>
        internal void MarkAsCanceled()
        {
            _isCanceled = true;
        }

        /// <summary>
        /// 获取等待器（支持await）
        /// </summary>
        public TaskAwaiter<T> GetAwaiter()
        {
            // 将UniTask转换为System.Threading.Tasks.Task，然后获取其等待器
            async Task<T> ConvertToTask()
            {
                return await _uniTask;
            }

            var task = ConvertToTask();
            return task.GetAwaiter();
        }

        public T GetResult()
        {
            // 对于泛型的异步任务，GetResult() 返回结果
            return _uniTask.GetAwaiter().GetResult();
        }

        public void Forget()
        {
            // 在后台运行任务，但要确保异常能够被记录
            _ = ForgetAsync();

            async UniTask ForgetAsync()
            {
                try
                {
                    await _uniTask;
                }
                catch (System.OperationCanceledException)
                {
                    // 取消操作是正常的，不记录日志
                }
                catch (System.Exception ex)
                {
                    UnityEngine.Debug.LogError($"忘记的任务执行失败: {ex.Message}");
                }
            }
        }

        public AsyncTaskStatus Status
        {
            get
            {
                var uniTaskStatus = _uniTask.Status;
                switch (uniTaskStatus)
                {
                    case UniTaskStatus.Succeeded:
                        return AsyncTaskStatus.Completed;
                    case UniTaskStatus.Faulted:
                        return AsyncTaskStatus.Completed; // Faulted is still completed
                    case UniTaskStatus.Canceled:
                        return AsyncTaskStatus.Completed; // Canceled is still completed
                    case UniTaskStatus.Pending:
                        return AsyncTaskStatus.Running;
                    default:
                        return AsyncTaskStatus.Running;
                }
            }
        }

        public bool IsCompleted => _uniTask.Status != UniTaskStatus.Pending;
        public bool IsCanceled => _uniTask.Status == UniTaskStatus.Canceled;
        public bool IsFaulted => _uniTask.Status == UniTaskStatus.Faulted;
        public Exception Exception => null; // UniTask doesn't expose exception directly
        public ICancellationToken CancellationToken => new UniTaskCancellationToken(_cancellationToken);

        public T Result
        {
            get
            {
                // 对于 UniTask<T>，我们需要通过 awaiter 来获取结果
                var awaiter = _uniTask.GetAwaiter();
                if (!awaiter.IsCompleted)
                {
                    // 如果任务还没有完成，我们需要等待它完成
                    // 但在同步上下文中，这可能会导致死锁
                    // 这里我们抛出一个异常来指示不应该在任务完成前访问 Result
                    throw new InvalidOperationException("The task has not completed yet. Use await to wait for completion.");
                }
                return awaiter.GetResult();
            }
        }

        /// <summary>
        /// 转换为协程（用于Unity测试）
        /// </summary>
        public IEnumerator ToCoroutine()
        {
            return _uniTask.ToCoroutine();
        }
    }

    /// <summary>
    /// UniTask异步任务包装器
    /// </summary>
    public class UniTaskWrapper : IAsyncTask
    {
        private readonly UniTask _uniTask;
        private readonly CancellationToken _cancellationToken;
        private bool _isCanceled = false;

        /// <summary>
        /// 获取内部UniTask（仅供内部类访问）
        /// </summary>
        internal UniTask InternalUniTask => _uniTask;

        public UniTaskWrapper(UniTask uniTask, CancellationToken cancellationToken = default)
        {
            _uniTask = uniTask;
            _cancellationToken = cancellationToken;
        }

        /// <summary>
        /// 标记任务为已取消（由完成源调用）
        /// </summary>
        internal void MarkAsCanceled()
        {
            _isCanceled = true;
        }

        public bool IsCompleted => _uniTask.Status != UniTaskStatus.Pending;
        public bool IsCanceled => _uniTask.Status == UniTaskStatus.Canceled;
        public bool IsFaulted => _uniTask.Status == UniTaskStatus.Faulted;
        public Exception Exception => null; // UniTask doesn't expose exception directly
        public ICancellationToken CancellationToken => new UniTaskCancellationToken(_cancellationToken);

        /// <summary>
        /// 获取等待器（支持await）
        /// </summary>
        public TaskAwaiter GetAwaiter()
        {
            // 将UniTask转换为System.Threading.Tasks.Task，然后获取其等待器
            async Task ConvertToTask()
            {
                await _uniTask;
            }

            var task = ConvertToTask();
            return task.GetAwaiter();
        }

        public void GetResult()
        {
            // 对于非泛型的异步任务，GetResult() 只是等待完成
            _uniTask.GetAwaiter().GetResult();
        }

        public void Forget()
        {
            // 在后台运行任务，但要确保异常能够被记录
            _ = ForgetAsync();

            async UniTask ForgetAsync()
            {
                try
                {
                    await _uniTask;
                }
                catch (OperationCanceledException)
                {
                    // 取消操作是正常的，不记录日志
                }
                catch (Exception ex)
                {
                    UnityEngine.Debug.LogError($"忘记的任务执行失败: {ex.Message}");
                }
            }
        }

        public AsyncTaskStatus Status
        {
            get
            {
                var uniTaskStatus = _uniTask.Status;
                switch (uniTaskStatus)
                {
                    case UniTaskStatus.Succeeded:
                        return AsyncTaskStatus.Completed;
                    case UniTaskStatus.Faulted:
                        return AsyncTaskStatus.Completed; // Faulted is still completed
                    case UniTaskStatus.Canceled:
                        return AsyncTaskStatus.Completed; // Canceled is still completed
                    case UniTaskStatus.Pending:
                        return AsyncTaskStatus.Running;
                    default:
                        return AsyncTaskStatus.Running;
                }
            }
        }

        /// <summary>
        /// 在主线程中执行委托（静态方法）
        /// </summary>
        public static void Post(Action action)
        {
            UniTask.Post(action);
        }

        /// <summary>
        /// 转换为协程（用于Unity测试）
        /// </summary>
        public IEnumerator ToCoroutine()
        {
            return _uniTask.ToCoroutine();
        }
    }

    /// <summary>
    /// UniTask异步操作实现
    /// </summary>
    public class UniTaskAsyncOperations : IAsyncOperations
    {
        public IAsyncTask Delay(int milliseconds, CancellationToken cancellationToken = default)
        {
            var uniTask = UniTask.Delay(milliseconds, cancellationToken: cancellationToken);
            return new UniTaskWrapper(uniTask, cancellationToken);
        }

        public IAsyncTask Delay(TimeSpan delay, CancellationToken cancellationToken = default)
        {
            var uniTask = UniTask.Delay(delay, cancellationToken: cancellationToken);
            return new UniTaskWrapper(uniTask, cancellationToken);
        }

        public IAsyncTask Delay(int milliseconds, DelayType delayType, CancellationToken cancellationToken = default)
        {
            CysharpDelayType uniTaskDelayType = delayType switch
            {
                DelayType.UnscaledTime => CysharpDelayType.DeltaTime,
                DelayType.Realtime => CysharpDelayType.Realtime,
                _ => CysharpDelayType.DeltaTime
            };
            var uniTask = UniTask.Delay(milliseconds, uniTaskDelayType, cancellationToken: cancellationToken);
            return new UniTaskWrapper(uniTask, cancellationToken);
        }

        public IAsyncTask Delay(TimeSpan delay, DelayType delayType, CancellationToken cancellationToken = default)
        {
            CysharpDelayType uniTaskDelayType = delayType switch
            {
                DelayType.UnscaledTime => CysharpDelayType.DeltaTime,
                DelayType.Realtime => CysharpDelayType.Realtime,
                _ => CysharpDelayType.DeltaTime
            };
            var uniTask = UniTask.Delay(delay, uniTaskDelayType, cancellationToken: cancellationToken);
            return new UniTaskWrapper(uniTask, cancellationToken);
        }

        public IAsyncTask WaitUntil(Func<bool> condition, CancellationToken cancellationToken = default)
        {
            var uniTask = UniTask.WaitUntil(condition, cancellationToken: cancellationToken);
            return new UniTaskWrapper(uniTask, cancellationToken);
        }

        public IAsyncTask NextFrame(CancellationToken cancellationToken = default)
        {
            var uniTask = UniTask.NextFrame(cancellationToken: cancellationToken);
            return new UniTaskWrapper(uniTask, cancellationToken);
        }

        public IAsyncTask WaitForFixedUpdate()
        {
            async UniTask WaitForFixedUpdateAsync()
            {
                await UniTask.WaitForFixedUpdate();
            }

            var uniTask = WaitForFixedUpdateAsync();
            return new UniTaskWrapper(uniTask);
        }

        public IAsyncTask WaitForEndOfFrame()
        {
            async UniTask WaitForEndOfFrameAsync()
            {
                await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
            }

            var uniTask = WaitForEndOfFrameAsync();
            return new UniTaskWrapper(uniTask);
        }

        public IAsyncTask CompletedTask()
        {
            var uniTask = UniTask.CompletedTask;
            return new UniTaskWrapper(uniTask);
        }

        public IAsyncTask FromTask(Task task)
        {
            var uniTask = task.AsUniTask();
            return new UniTaskWrapper(uniTask);
        }

        public IAsyncTask<T> FromTask<T>(Task<T> task)
        {
            var uniTask = task.AsUniTask();
            return new UniTaskWrapper<T>(uniTask);
        }

        public void ThrowIfCancellationRequested(ICancellationToken cancellationToken)
        {
            if (cancellationToken != null && cancellationToken.IsCancellationRequested)
            {
                throw new OperationCanceledException();
            }
        }

        public IAsyncTask ContinueWith(IAsyncTask task, Action continuation)
        {
            async UniTask ContinueWithAsync()
            {
                await ((UniTaskWrapper)task).InternalUniTask;
                continuation?.Invoke();
            }

            var uniTask = ContinueWithAsync();
            // 转换ICancellationToken为CancellationToken
            var cancellationToken = task.CancellationToken as UniTaskCancellationToken;
            return new UniTaskWrapper(uniTask, cancellationToken?.Token ?? default);
        }

        public IAsyncTask<T> ContinueWith<T>(IAsyncTask<T> task, Action<T> continuation)
        {
            async UniTask<T> ContinueWithAsync()
            {
                var result = await ((UniTaskWrapper<T>)task).InternalUniTask;
                continuation?.Invoke(result);
                return result;
            }

            var uniTask = ContinueWithAsync();
            // 转换ICancellationToken为CancellationToken
            var cancellationToken = task.CancellationToken as UniTaskCancellationToken;
            return new UniTaskWrapper<T>(uniTask, cancellationToken?.Token ?? default);
        }


        /// <summary>
        /// 启动协程作为异步任务
        /// </summary>
        public IAsyncTask StartCoroutineAsAsync(IEnumerator coroutine, CancellationToken cancellationToken = default)
        {
            async UniTask CoroutineAsUniTask()
            {
                // 使用UniTask提供的协程转换功能
                await UniTask.Yield();
                // 注意：这里我们简化实现，实际项目中可能需要更复杂的协程处理
                // UniTask 提供了更好的协程转换方案，这里只是基本实现
            }

            var uniTask = CoroutineAsUniTask();
            return new UniTaskWrapper(uniTask, cancellationToken);
        }
    }

    /// <summary>
    /// UniTask异步调度器实现
    /// </summary>
    public class UniTaskAsyncScheduler : IAsyncScheduler
    {
        public IAsyncTask SwitchToMainThread()
        {
            async UniTask SwitchToMainThreadAsync()
            {
                await UniTask.SwitchToMainThread();
            }

            var uniTask = SwitchToMainThreadAsync();
            return new UniTaskWrapper(uniTask);
        }

        public IAsyncTask SwitchToThreadPool()
        {
            async UniTask SwitchToThreadPoolAsync()
            {
                await UniTask.SwitchToThreadPool();
            }

            var uniTask = SwitchToThreadPoolAsync();
            return new UniTaskWrapper(uniTask);
        }

        public IAsyncTask SwitchToThread(int threadId)
        {
            // UniTask doesn't support switching to specific thread ID
            // Use thread pool instead
            return SwitchToThreadPool();
        }

        public void Post(Action action)
        {
            UniTask.Post(action);
        }
    }

    /// <summary>
    /// UniTask异步任务调度器实现
    /// </summary>
    public class UniTaskAsyncTaskScheduler : IAsyncTaskScheduler
    {
        private readonly CancellationTokenSource _globalCts = new();
        private readonly System.Collections.Generic.Dictionary<string, CancellationTokenSource> _taskTokens = new();

        public IAsyncTask RunTask(string taskId, Func<CancellationToken, IAsyncTask> taskFunc)
        {
            var cts = CancellationTokenSource.CreateLinkedTokenSource(_globalCts.Token);
            _taskTokens[taskId] = cts;

            async UniTask ExecuteTask()
            {
                try
                {
                    var task = taskFunc(cts.Token);
                    await ((UniTaskWrapper)task).InternalUniTask;
                }
                catch (OperationCanceledException)
                {
                    Debug.Log($"任务 {taskId} 被取消");
                }
                catch (Exception ex)
                {
                    Debug.LogError($"任务 {taskId} 执行失败: {ex.Message}");
                    throw;
                }
                finally
                {
                    _taskTokens.Remove(taskId);
                    cts.Dispose();
                }
            }

            var uniTask = ExecuteTask();
            return new UniTaskWrapper(uniTask, cts.Token);
        }

        public void CancelTask(string taskId)
        {
            if (_taskTokens.TryGetValue(taskId, out var cts))
            {
                cts.Cancel();
            }
        }

        public void CancelAllTasks()
        {
            _globalCts.Cancel();

            foreach (var cts in _taskTokens.Values)
            {
                cts.Cancel();
            }

            _taskTokens.Clear();
        }

        public IAsyncTask Delay(int milliseconds, CancellationToken cancellationToken = default)
        {
            var uniTask = UniTask.Delay(milliseconds, cancellationToken: cancellationToken);
            return new UniTaskWrapper(uniTask, cancellationToken);
        }

        public IAsyncTask WaitUntil(Func<bool> condition, CancellationToken cancellationToken = default)
        {
            var uniTask = UniTask.WaitUntil(condition, cancellationToken: cancellationToken);
            return new UniTaskWrapper(uniTask, cancellationToken);
        }

        public IAsyncTask NextFrame(CancellationToken cancellationToken = default)
        {
            var uniTask = UniTask.NextFrame(cancellationToken: cancellationToken);
            return new UniTaskWrapper(uniTask, cancellationToken);
        }

        public IAsyncTask RunScopedTask(Func<CancellationToken, IAsyncTask> taskFunc)
        {
            async UniTask ExecuteScopedTask()
            {
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(_globalCts.Token);
                var task = taskFunc(cts.Token);
                await ((UniTaskWrapper)task).InternalUniTask;
            }

            var uniTask = ExecuteScopedTask();
            return new UniTaskWrapper(uniTask);
        }

        public CancellationToken GlobalCancellationToken => _globalCts.Token;

        public void Post(Action action)
        {
            UniTask.Post(action);
        }

        public void Dispose()
        {
            CancelAllTasks();
            _globalCts.Dispose();
        }
    }

    /// <summary>
    /// UniTask Unity异步操作实现
    /// </summary>
    public class UniTaskUnityAsyncOperations : IUnityAsyncOperations
    {
        public IAsyncTask LoadSceneAsync(string sceneName, CancellationToken cancellationToken = default)
        {
            async UniTask LoadSceneAsyncInternal()
            {
                var asyncOperation = SceneManager.LoadSceneAsync(sceneName);
                if (asyncOperation == null)
                {
                    Debug.LogError($"Failed to load scene: {sceneName}");
                    return;
                }

                while (!asyncOperation.isDone)
                {
                    await UniTask.NextFrame(cancellationToken: cancellationToken);
                }
            }

            var uniTask = LoadSceneAsyncInternal();
            return new UniTaskWrapper(uniTask, cancellationToken);
        }

        public IAsyncTask LoadSceneAsync(string sceneName, LoadSceneMode loadMode, CancellationToken cancellationToken = default)
        {
            async UniTask LoadSceneAsyncInternal()
            {
                var asyncOperation = SceneManager.LoadSceneAsync(sceneName, loadMode);
                if (asyncOperation == null)
                {
                    Debug.LogError($"Failed to load scene: {sceneName}");
                    return;
                }

                while (!asyncOperation.isDone)
                {
                    await UniTask.NextFrame(cancellationToken: cancellationToken);
                }
            }

            var uniTask = LoadSceneAsyncInternal();
            return new UniTaskWrapper(uniTask, cancellationToken);
        }

        public IAsyncTask UnloadSceneAsync(string sceneName, CancellationToken cancellationToken = default)
        {
            async UniTask UnloadSceneAsyncInternal()
            {
                var asyncOperation = SceneManager.UnloadSceneAsync(sceneName);
                if (asyncOperation == null)
                {
                    Debug.LogError($"Failed to unload scene: {sceneName}");
                    return;
                }

                while (!asyncOperation.isDone)
                {
                    await UniTask.NextFrame(cancellationToken: cancellationToken);
                }
            }

            var uniTask = UnloadSceneAsyncInternal();
            return new UniTaskWrapper(uniTask, cancellationToken);
        }

        public IAsyncTask LoadAssetAsync<T>(string assetPath, CancellationToken cancellationToken = default) where T : UnityEngine.Object
        {
            async UniTask LoadAssetAsyncInternal()
            {
                var request = Resources.LoadAsync<T>(assetPath);
                if (request == null)
                {
                    Debug.LogError($"Failed to load asset: {assetPath}");
                    return;
                }

                while (!request.isDone)
                {
                    await UniTask.NextFrame(cancellationToken: cancellationToken);
                }

                if (request.asset == null)
                {
                    Debug.LogError($"Asset not found: {assetPath}");
                }
            }

            var uniTask = LoadAssetAsyncInternal();
            return new UniTaskWrapper(uniTask, cancellationToken);
        }

        public ICancellationToken CreateCancellationTokenOnDestroy(GameObject gameObject)
        {
            // 使用UniTask的GameObject生命周期取消令牌
            var cts = new CancellationTokenSource();
            // 注意：UniTask没有直接的OnDestroy取消令牌，需要手动管理
            // 这里返回一个包装的取消令牌，在GameObject销毁时应该手动取消
            return new UniTaskCancellationToken(cts.Token);
        }

        public IAsyncTask StartRepeatingTask(Func<IAsyncTask> taskFunc, float intervalSeconds, CancellationToken cancellationToken = default)
        {
            async UniTask StartRepeatingTaskInternal()
            {
                while (true)
                {
                    try
                    {
                        // 检查取消令牌是否仍然有效
                        if (cancellationToken.IsCancellationRequested)
                        {
                            break;
                        }

                        var task = taskFunc();
                        await ((UniTaskWrapper)task).InternalUniTask;
                    }
                    catch (ObjectDisposedException)
                    {
                        // CancellationTokenSource 已被释放，停止循环
                        break;
                    }
                    catch (OperationCanceledException)
                    {
                        // 取消操作是正常的，停止循环
                        break;
                    }
                    catch (Exception ex)
                    {
                        // 记录其他异常，但继续执行
                        Debug.LogError($"重复任务执行失败: {ex.Message}");
                    }

                    // 等待指定的间隔时间
                    try
                    {
                        await UniTask.Delay(TimeSpan.FromSeconds(intervalSeconds), cancellationToken: cancellationToken);
                    }
                    catch (ObjectDisposedException)
                    {
                        // 在等待期间CancellationTokenSource被释放，停止循环
                        break;
                    }
                }
            }

            var uniTask = StartRepeatingTaskInternal();
            return new UniTaskWrapper(uniTask, cancellationToken);
        }

        public IAsyncTask InvokeAsync(Action action, float delaySeconds, CancellationToken cancellationToken = default)
        {
            async UniTask InvokeAsyncInternal()
            {
                await UniTask.Delay(TimeSpan.FromSeconds(delaySeconds), cancellationToken: cancellationToken);
                if (!cancellationToken.IsCancellationRequested)
                {
                    action();
                }
            }

            var uniTask = InvokeAsyncInternal();
            return new UniTaskWrapper(uniTask, cancellationToken);
        }

        /// <summary>
        /// 获取GameObject销毁的取消令牌
        /// </summary>
        public ICancellationToken GetCancellationTokenOnDestroy(GameObject gameObject)
        {
            return new UniTaskCancellationToken(gameObject.GetCancellationTokenOnDestroy());
        }
    }

    /// <summary>
    /// UniTask完成源包装器（非泛型）
    /// </summary>
    public class UniTaskCompletionSourceWrapper : IUniTaskCompletionSource
    {
        private readonly UniTaskCompletionSource _source;

        public UniTaskCompletionSourceWrapper()
        {
            _source = new UniTaskCompletionSource();
        }

        public IAsyncTask Task => new UniTaskWrapper(_source.Task);

        public bool TrySetResult()
        {
            return _source.TrySetResult();
        }

        public bool TrySetException(Exception exception)
        {
            return _source.TrySetException(exception);
        }

        public bool TrySetCanceled(CancellationToken cancellationToken = default)
        {
            var result = _source.TrySetCanceled(cancellationToken);
            if (result)
            {
                ((UniTaskWrapper)Task).MarkAsCanceled();
            }
            return result;
        }
    }

    /// <summary>
    /// UniTask完成源包装器（泛型）
    /// </summary>
    public class UniTaskCompletionSourceWrapper<T> : IUniTaskCompletionSource<T>
    {
        private readonly UniTaskCompletionSource<T> _source;

        public UniTaskCompletionSourceWrapper()
        {
            _source = new UniTaskCompletionSource<T>();
        }

        public IAsyncTask<T> Task => new UniTaskWrapper<T>(_source.Task);

        public bool TrySetResult(T value)
        {
            return _source.TrySetResult(value);
        }

        public bool TrySetException(Exception exception)
        {
            return _source.TrySetException(exception);
        }

        public bool TrySetCanceled(CancellationToken cancellationToken = default)
        {
            var result = _source.TrySetCanceled(cancellationToken);
            if (result)
            {
                ((UniTaskWrapper<T>)Task).MarkAsCanceled();
            }
            return result;
        }
    }

    #endif
    #region 不影响

        /// <summary>
    /// UniTask工厂实现
    /// </summary>
    public class UniTaskFactory : IAsyncTaskFactory
    {
        public string ProviderName => "UniTask";

        public bool IsAvailable => true; // UniTask is always available in this implementation

        public IAsyncOperations CreateAsyncOperations()
        {
            #if UNITASK_2_5_10
            return new UniTaskAsyncOperations();
            #else
            return null;
            #endif
        }

        public IAsyncScheduler CreateAsyncScheduler()
        {
            #if UNITASK_2_5_10
            return new UniTaskAsyncScheduler();
            #else
            return null;
            #endif
        }

        public IUnityAsyncOperations CreateUnityAsyncOperations()
        {
            #if UNITASK_2_5_10
            return new UniTaskUnityAsyncOperations();
            #else
            return null;
            #endif
        }

        public ICancellationTokenSource CreateCancellationTokenSource()
        {
            return new UniTaskCancellationTokenSource();
        }

        public IUniTaskCompletionSource CreateUniTaskCompletionSource()
        {
            #if UNITASK_2_5_10
            return new UniTaskCompletionSourceWrapper();
            #else
            return null;
            #endif
        }

        public IUniTaskCompletionSource<T> CreateUniTaskCompletionSource<T>()
        {
            #if UNITASK_2_5_10
            return new UniTaskCompletionSourceWrapper<T>();
            #else
            return null;
            #endif
        }
    }

    /// <summary>
    /// UniTask取消令牌包装器
    /// </summary>
    public class UniTaskCancellationToken : ICancellationToken
    {
        private readonly CancellationToken _token;

        public UniTaskCancellationToken(CancellationToken token)
        {
            _token = token;
        }

        /// <summary>
        /// 获取内部的CancellationToken
        /// </summary>
        public CancellationToken Token => _token;

        public bool IsCancellationRequested => _token.IsCancellationRequested;

        public event Action CancellationRequested
        {
            add => _token.Register(value);
            remove => throw new NotSupportedException("UniTask cancellation token doesn't support removing handlers");
        }

        /// <summary>
        /// 如果已请求取消，则抛出异常
        /// </summary>
        public void ThrowIfCancellationRequested()
        {
            _token.ThrowIfCancellationRequested();
        }
    }

     /// <summary>
    /// UniTask取消令牌源包装器
    /// </summary>
    public class UniTaskCancellationTokenSource : ICancellationTokenSource
    {
        private readonly CancellationTokenSource _cts;

        public UniTaskCancellationTokenSource()
        {
            _cts = new CancellationTokenSource();
        }

        public ICancellationToken Token => new UniTaskCancellationToken(_cts.Token);

        public void Cancel()
        {
            _cts.Cancel();
        }

        public void CancelAfter(TimeSpan delay)
        {
            _cts.CancelAfter(delay);
        }

        public void Dispose()
        {
            _cts.Dispose();
        }
    }

    #endregion
}
