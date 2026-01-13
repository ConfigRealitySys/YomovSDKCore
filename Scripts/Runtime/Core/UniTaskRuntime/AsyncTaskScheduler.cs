using System;
using System.Collections.Generic;
using System.Threading;
#if UNITASK_2_5_10
using Cysharp.Threading.Tasks;
#endif
using UnityEngine;

namespace Yomov.DI
{
    /// <summary>
    /// 异步任务调度器 - 基于UniTask的任务管理
    /// </summary>
    public class AsyncTaskScheduler
    {
        
        #if UNITASK_2_5_10
        private readonly CancellationTokenSource _globalCts = new();
        private readonly Dictionary<string, CancellationTokenSource> _taskTokens = new();
        

        /// <summary>
        /// 运行异步任务
        /// </summary>
        public async UniTask RunTask(string taskId, Func<CancellationToken, UniTask> taskFunc)
        {
            var cts = CancellationTokenSource.CreateLinkedTokenSource(_globalCts.Token);
            _taskTokens[taskId] = cts;

            try
            {
                await taskFunc(cts.Token);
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


        /// <summary>
        /// 取消特定任务
        /// </summary>
        public void CancelTask(string taskId)
        {
            if (_taskTokens.TryGetValue(taskId, out var cts))
            {
                cts.Cancel();
            }
        }

        /// <summary>
        /// 取消所有任务
        /// </summary>
        public void CancelAllTasks()
        {
            _globalCts.Cancel();

            foreach (var cts in _taskTokens.Values)
            {
                cts.Cancel();
            }

            _taskTokens.Clear();
        }

        /// <summary>
        /// 延迟执行任务
        /// </summary>
        public async UniTask Delay(int milliseconds, CancellationToken cancellationToken = default)
        {
            await UniTask.Delay(milliseconds, cancellationToken: cancellationToken);
        }

        /// <summary>
        /// 等待条件满足
        /// </summary>
        public async UniTask WaitUntil(Func<bool> condition, CancellationToken cancellationToken = default)
        {
            await UniTask.WaitUntil(condition, cancellationToken: cancellationToken);
        }

        /// <summary>
        /// 等待下一帧
        /// </summary>
        public async UniTask NextFrame(CancellationToken cancellationToken = default)
        {
            await UniTask.NextFrame(cancellationToken: cancellationToken);
        }

        /// <summary>
        /// 切换到主线程
        /// </summary>
        public async UniTask SwitchToMainThread()
        {
            await UniTask.SwitchToMainThread();
        }

        /// <summary>
        /// 切换到线程池
        /// </summary>
        public async UniTask SwitchToThreadPool()
        {
            await UniTask.SwitchToThreadPool();
        }

        /// <summary>
        /// 创建作用域任务
        /// </summary>
        public async UniTask RunScopedTask(Func<CancellationToken, UniTask> taskFunc)
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(_globalCts.Token);
            await taskFunc(cts.Token);
        }

        /// <summary>
        /// 获取全局取消令牌
        /// </summary>
        public CancellationToken GlobalCancellationToken => _globalCts.Token;

        /// <summary>
        /// 在主线程中执行委托（类似UniTask.Post）
        /// </summary>
        public void Post(Action action)
        {
            UniTask.Post(action);
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            CancelAllTasks();
            _globalCts.Dispose();
        }

        
        #endif
    }
}
