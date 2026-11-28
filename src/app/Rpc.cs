using System;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ZachFreeOrbs
{
    internal static class Rpc
    {
        private static CancellationTokenSource _cancellation;

        public static void Set(string clientId, string details)
        {
            Clear();
            if (string.IsNullOrWhiteSpace(clientId)) return;

            CancellationTokenSource source = new CancellationTokenSource();
            _cancellation = source;
            string id = clientId.Trim();
            string text = details ?? string.Empty;

            Task.Run(() => RunAsync(id, text, source.Token));
        }

        public static void Clear()
        {
            if (_cancellation == null) return;
            _cancellation.Cancel();
            _cancellation = null;
        }

        private static async Task RunAsync(string clientId, string details, CancellationToken token)
        {
            NamedPipeClientStream pipe = null;
            try
            {
                for (int index = 0; index < 10 && pipe == null; index++)
                {
                    NamedPipeClientStream candidate = new NamedPipeClientStream(".", "discord-ipc-" + index, PipeDirection.InOut, PipeOptions.Asynchronous);
                    try
                    {
                        await candidate.ConnectAsync(120).ConfigureAwait(false);
                        pipe = candidate;
                    }
                    catch
                    {
                        candidate.Dispose();
                    }
                }

                if (pipe == null) return;

                await WriteAsync(pipe, 0, "{\"v\":1,\"client_id\":\"" + clientId + "\"}", token).ConfigureAwait(false);
                await Task.Delay(120, token).ConfigureAwait(false);

                long start = (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
                string activity = "{\"cmd\":\"SET_ACTIVITY\",\"nonce\":\"zach-free-orbs\",\"args\":{\"pid\":"
                    + System.Diagnostics.Process.GetCurrentProcess().Id
                    + ",\"activity\":{\"details\":\"" + Escape(details)
                    + "\",\"state\":\"Discord quest in progress\",\"timestamps\":{\"start\":" + start + "}}}}";

                await WriteAsync(pipe, 1, activity, token).ConfigureAwait(false);

                while (!token.IsCancellationRequested) await Task.Delay(700, token).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
            }
            catch
            {
            }
            finally
            {
                if (pipe != null) pipe.Dispose();
            }
        }

        private static async Task WriteAsync(Stream stream, int op, string json, CancellationToken token)
        {
            byte[] body = Encoding.UTF8.GetBytes(json);
            byte[] header = new byte[8];
            BitConverter.GetBytes(op).CopyTo(header, 0);
            BitConverter.GetBytes(body.Length).CopyTo(header, 4);
            await stream.WriteAsync(header, 0, 8, token).ConfigureAwait(false);
            await stream.WriteAsync(body, 0, body.Length, token).ConfigureAwait(false);
            await stream.FlushAsync(token).ConfigureAwait(false);
        }

        private static string Escape(string value)
        {
            return value.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }
    }
}
