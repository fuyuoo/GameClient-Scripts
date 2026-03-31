using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.IO;
using System;
using GameFramework.Core;

namespace GameFramework.Logic
{
    /// <summary>
    /// HTTP下载处理器，支持断点续传功能的自定义下载处理器
    /// </summary>
    public class HTTPDownloadHandler : DownloadHandlerScript
    {
        /// <summary>
        /// 临时文件路径
        /// </summary>
        public string tempFilePath;

        /// <summary>
        /// 最终文件保存路径
        /// </summary>
        public string finalPath;

        /// <summary>
        /// 已下载的文件长度（用于断点续传）
        /// </summary>
        private ulong beforDownLoadLen = 0;

        /// <summary>
        /// 当前下载内容的总长度
        /// </summary>
        private ulong contentLength = 0;

        /// <summary>
        /// 当前已下载的长度
        /// </summary>
        private ulong downedLength = 0;

        /// <summary>
        /// 临时下载长度，用于计算下载速度
        /// </summary>
        private ulong tempDwonload;

        /// <summary>
        /// 累计时间，用于控制更新频率
        /// </summary>
        private float totalDeltTime;

        /// <summary>
        /// 文件流，用于写入下载的数据
        /// </summary>
        FileStream fs;

        /// <summary>
        /// 下载进度回调函数
        /// </summary>
        private Action<ulong, ulong> OnReceveData;

        /// <summary>
        /// 更新回调的唯一标识
        /// </summary>
        private long updateGUID;

        /// <summary>
        /// 当前的Web请求对象
        /// </summary>
        private UnityWebRequest request;

        /// <summary>
        /// 构造函数，初始化下载处理器
        /// </summary>
        /// <param name="request">Web请求对象</param>
        /// <param name="tempPath">临时文件路径</param>
        /// <param name="finalPath">最终文件路径</param>
        /// <param name="_onReceveData">下载进度回调</param>
        public HTTPDownloadHandler(UnityWebRequest request, string tempPath, string finalPath, Action<ulong, ulong> _onReceveData) : base(new byte[1024 * 200])
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request), "Web请求对象不能为空");
            }

            if (string.IsNullOrEmpty(tempPath))
            {
                throw new ArgumentNullException(nameof(tempPath), "临时文件路径不能为空");
            }

            if (string.IsNullOrEmpty(finalPath))
            {
                throw new ArgumentNullException(nameof(finalPath), "最终文件路径不能为空");
            }

            tempFilePath = tempPath;
            this.finalPath = finalPath;
            fs = new FileStream(tempPath, FileMode.OpenOrCreate);
            long filesize = fs.Length;
            this.request = request;
            request.chunkedTransfer = true;
            request.disposeDownloadHandlerOnDispose = true;
            request.SetRequestHeader("Range", $"bytes={filesize}-"); //断点续传设置读取文件数据流开始索引，成功会返回206
            beforDownLoadLen = (ulong)filesize;
            GameLog.Info("已经下载的文件大小：" + beforDownLoadLen);
            fs.Seek(filesize, SeekOrigin.Current);
            OnReceveData = _onReceveData;
            updateGUID = GameTimer.AddFrameUpdateListenerGlobal(1, -1, UpdateSelf);
        }

        /// <summary>
        /// 定时更新方法，每帧调用
        /// </summary>
        /// <param name="e">帧回调事件参数</param>
        private void UpdateSelf(FrameCallbackEvent e)
        {
            totalDeltTime += Time.deltaTime;
            if (totalDeltTime > 1)
            {
                UpdateDownInfoText(); // 更新子进度条的进度；
                totalDeltTime = totalDeltTime - 1;
                tempDwonload = 0;
            }
        }

        /// <summary>
        /// 更新下载信息显示
        /// </summary>
        private void UpdateDownInfoText()
        {
            if (request == null || string.IsNullOrEmpty(request.url))
            {
                GameLog.LogError("Web请求对象或URL为空");
                return;
            }

            if (contentLength <= 0)
            {
                GameLog.Info("当前文件头尺寸无效，尝试重新获取文件头：" + request.url);
                // 这里的操作是为了在文件尺寸获取失败的时候进行的补救操作，正常情况下ReceiveContentLength回调方法就能够正确获取到目标文件的ContentLength了。
                using (var request = UnityWebRequest.Get(this.request.url))
                {
                    request.method = UnityWebRequest.kHttpVerbHEAD;
                    request.timeout = GameUtil.WebRequestTimeOutSecond;
                    request.SendWebRequest();
                    while (!request.isDone)
                    {
                    }

                    ;
                    if (string.IsNullOrEmpty(request.error))
                    {
                        ulong.TryParse(request.GetResponseHeader("Content-Length"), out ulong totalContentLength);
                        GameLog.Info("totalContentLength = " + totalContentLength);
                        contentLength = totalContentLength - beforDownLoadLen;
                        GameLog.Info("获取的文件大小：" + contentLength);
                    }
                    else
                    {
                        GameLog.Info($"Error : 获取文件大小失败: {request.error}");
                        bool isApk = this.request.url.Contains(".apk");
                        if (isApk) contentLength = (ulong)CheckServerState.needDownloadAppMB * 1024 * 1024;
                    }
                }
            }

            ResUpdateController.Inst.SetDownInfoText(tempDwonload / 1000, downedLength + beforDownLoadLen,
                    contentLength + beforDownLoadLen); // 更新子进度条的进度；
        }

        /// <summary>
        /// 接收数据时的回调方法，每当从网络接收到数据时调用
        /// </summary>
        /// <param name="data">接收到的数据缓冲区</param>
        /// <param name="dataLength">数据长度</param>
        /// <returns>如果成功处理数据返回true，否则返回false</returns>
        protected override bool ReceiveData(byte[] data, int dataLength)
        {
            if (request == null)
            {
                GameLog.LogError("Web请求对象为空");
                return false;
            }

            if (Application.isEditor && !Application.isPlaying)
            {
                GameLog.Info("编辑器下停止request");
                request.Dispose();
                CloseFileStream();
                Dispose();
                return false;
            }

            //GameLog.Info("GetLength:" + ((float)(dataLength / 1024)).ToString("0.0") + "KB/" + ((float)(data.Length / 1024)).ToString("0.0") + "KB");
            if (fs == null) return false;
            if (data == null || data.Length < 1)
            {
                GameLog.Info("LoggingDownloadHandler :: ReceiveData - received a null/empty buffer");
                return false;
            }

            if (downedLength <= 0)
                UpdateDownInfoText(); // 更新子进度条的进度；

            fs.Write(data, 0, dataLength);
            downedLength += (ulong)dataLength;
            tempDwonload += (ulong)dataLength;
            //GameLog.Info(string.Format("LoggingDownloadHandler :: ReceiveData - received {0} bytes", dataLength));
            OnReceveData?.Invoke(downedLength + beforDownLoadLen, contentLength + beforDownLoadLen);
            return true;
        }

        /// <summary>
        /// 下载完成时的回调方法，所有数据接收完毕后调用
        /// </summary>
        protected override void CompleteContent()
        {
            CloseFileStream();
            UpdateDownInfoText(); // 更新子进度条的进度；
            //GameLog.Info("LoggingDownloadHandler :: CompleteContent - DOWNLOAD COMPLETE!");
            if (File.Exists(tempFilePath))
            {
                if (File.Exists(finalPath)) File.Delete(finalPath);
                File.Move(tempFilePath, finalPath);
                File.Delete(tempFilePath);
            }
        }

        /// <summary>
        /// 接收到Content-Length头信息时的回调方法
        /// </summary>
        /// <param name="contentLength">内容长度</param>
        protected sealed override void ReceiveContentLength(int contentLength)
        {
            this.contentLength = (ulong)contentLength;
            GameLog.Info("剩余需要下载的数量：" + contentLength);
            //GameLog.Info(string.Format("LoggingDownloadHandler :: ReceiveContentLength - length {0}", contentLength));
        }

        /// <summary>
        /// 关闭文件流并清理资源
        /// </summary>
        public void CloseFileStream()
        {
            //GameLog.Info("CloseFileStream");
            if (fs != null)
            {
                fs.Close();
                fs.Dispose();
                fs = null;
                //GameLog.Info("fs Close : " + TempFilePath);
            }

            OnReceveData = null;
            GameTimer.RemoveUpdateListener(updateGUID);
            updateGUID = -1;
            request = null;
        }
    }
}